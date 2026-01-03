using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SaglikOcagiHastaTakip
{
    public partial class PoliklinikTanitmaForm : Form
    {
        private readonly string _cs = ConfigurationManager.ConnectionStrings["Db"].ConnectionString;
        private int? _poliklinikId = null;
        public PoliklinikTanitmaForm()
        {
            InitializeComponent();
        }
        private void PoliklinikTanitmaForm_Load_1(object sender, EventArgs e)
        {
            RefreshGrid();
            ResetForm();
        }

        private void txtPoliklinikAdi_KeyPress_1(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Enter)
            {
                e.Handled = true;
                var ad = txtPoliklinikAdi.Text.Trim();
                if (ad.Length == 0) return;

                LoadByNameOrAskCreate(ad);
            }
        }

        private void LoadByNameOrAskCreate(string ad)
        {
            using var con = new SqlConnection(_cs);
            using var cmd = new SqlCommand(@"
                SELECT PoliklinikId, PoliklinikAdi, GecerliMi
                FROM Poliklinik
                WHERE PoliklinikAdi=@ad", con);

            cmd.Parameters.AddWithValue("@ad", ad);

            con.Open();
            using var rd = cmd.ExecuteReader();

            if (!rd.Read())
            {
                var res = MessageBox.Show("Böyle bir kayıt bulunamadı. Açayım mı?", "Kayıt Yok", MessageBoxButtons.YesNo);
                if (res == DialogResult.Yes)
                {
                    _poliklinikId = null;
                    chkGecerliMi.Checked = true;
                    chkGecerliMi.Focus();
                }
                else
                {
                    ResetForm();
                }
                return;
            }

            _poliklinikId = Convert.ToInt32(rd["PoliklinikId"]);
            txtPoliklinikAdi.Text = rd["PoliklinikAdi"].ToString();
            chkGecerliMi.Checked = Convert.ToBoolean(rd["GecerliMi"]);
        }

        private void btnKaydet_Click_1(object sender, EventArgs e)
        {
            var ad = txtPoliklinikAdi.Text.Trim();
            if (ad.Length == 0)
            {
                MessageBox.Show("Poliklinik adı zorunludur.");
                return;
            }

            using var con = new SqlConnection(_cs);
            con.Open();

            if (_poliklinikId == null)
            {
                using (var chk = new SqlCommand("SELECT COUNT(*) FROM Poliklinik WHERE PoliklinikAdi=@ad", con))
                {
                    chk.Parameters.AddWithValue("@ad", ad);
                    if (Convert.ToInt32(chk.ExecuteScalar()) > 0)
                    {
                        MessageBox.Show("Bu poliklinik adı zaten kayıtlı.");
                        return;
                    }
                }

                using var ins = new SqlCommand(@"
                    INSERT INTO Poliklinik (PoliklinikAdi, GecerliMi)
                    VALUES (@ad, @g)", con);

                ins.Parameters.AddWithValue("@ad", ad);
                ins.Parameters.AddWithValue("@g", chkGecerliMi.Checked ? 1 : 0);
                ins.ExecuteNonQuery();

                MessageBox.Show("Poliklinik eklendi.");
            }
            else
            {
                using var upd = new SqlCommand(@"
                    UPDATE Poliklinik
                    SET PoliklinikAdi=@ad, GecerliMi=@g
                    WHERE PoliklinikId=@id", con);

                upd.Parameters.AddWithValue("@ad", ad);
                upd.Parameters.AddWithValue("@g", chkGecerliMi.Checked ? 1 : 0);
                upd.Parameters.AddWithValue("@id", _poliklinikId.Value);
                upd.ExecuteNonQuery();

                MessageBox.Show("Poliklinik güncellendi.");
            }

            RefreshGrid();
            ResetForm();
        }

        private void btnSil_Click_1(object sender, EventArgs e)
        {
            if (_poliklinikId == null)
            {
                MessageBox.Show("Silmek için önce bir kayıt getirin (Enter ile) veya grid’den seçin.");
                return;
            }

            var res = MessageBox.Show("Bu polikliniği silmek istiyor musunuz?", "Sil", MessageBoxButtons.YesNo);
            if (res != DialogResult.Yes) return;

            using var con = new SqlConnection(_cs);
            using var cmd = new SqlCommand("DELETE FROM Poliklinik WHERE PoliklinikId=@id", con);
            cmd.Parameters.AddWithValue("@id", _poliklinikId.Value);

            con.Open();
            try
            {
                cmd.ExecuteNonQuery();
                MessageBox.Show("Silindi.");
            }
            catch
            {
                MessageBox.Show("Bu poliklinik sevklerde kullanıldığı için silinemez. (İstersen GeçerliMi=0 yap.)");
            }

            RefreshGrid();
            ResetForm();
        }

        private void btnYeni_Click_1(object sender, EventArgs e)
        {
            ResetForm();
        }

        private void btnKapat_Click_1(object sender, EventArgs e)
        {
            this.Close();
        }

        private void dgvPoliklinik_CellClick_1(object sender, DataGridViewCellEventArgs e)
        {
            if (dgvPoliklinik.CurrentRow == null) return;

            _poliklinikId = Convert.ToInt32(dgvPoliklinik.CurrentRow.Cells["PoliklinikId"].Value);
            txtPoliklinikAdi.Text = dgvPoliklinik.CurrentRow.Cells["PoliklinikAdi"].Value?.ToString();
            chkGecerliMi.Checked = Convert.ToBoolean(dgvPoliklinik.CurrentRow.Cells["GecerliMi"].Value);
        }

        private void RefreshGrid()
        {
            using var con = new SqlConnection(_cs);
            using var da = new SqlDataAdapter("SELECT PoliklinikId, PoliklinikAdi, GecerliMi FROM Poliklinik ORDER BY PoliklinikAdi", con);
            var dt = new DataTable();
            da.Fill(dt);

            dgvPoliklinik.DataSource = dt;
            dgvPoliklinik.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            if (dgvPoliklinik.Columns["PoliklinikId"] != null)
                dgvPoliklinik.Columns["PoliklinikId"].Visible = false;
        }

        private void ResetForm()
        {
            _poliklinikId = null;
            txtPoliklinikAdi.Clear();
            chkGecerliMi.Checked = true;
            txtPoliklinikAdi.Focus();
        }

    }
}


