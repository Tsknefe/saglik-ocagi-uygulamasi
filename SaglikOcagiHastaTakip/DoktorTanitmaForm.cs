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
    public partial class DoktorTanitmaForm : Form
    {
        private readonly string _cs = ConfigurationManager.ConnectionStrings["Db"].ConnectionString;
        private bool _editingExisting = false;

        public DoktorTanitmaForm()
        {
            InitializeComponent();
        }
        private void DoktorTanitmaForm_Load(object sender, EventArgs e)
        {
            RefreshGrid();
            ResetForm();
        }

        private void txtDoktorKodu_KeyPress_1(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Enter)
            {
                e.Handled = true;
                var kod = txtDoktorKodu.Text.Trim();
                if (kod.Length == 0) return;

                LoadByCodeOrAskCreate(kod);
            }
        }

        private void LoadByCodeOrAskCreate(string kod)
        {
            using var con = new SqlConnection(_cs);
            using var cmd = new SqlCommand(@"
                SELECT DoktorKodu, Ad, Soyad
                FROM Doktor
                WHERE DoktorKodu=@k", con);

            cmd.Parameters.AddWithValue("@k", kod);

            con.Open();
            using var rd = cmd.ExecuteReader();

            if (!rd.Read())
            {
                var res = MessageBox.Show("Böyle bir doktor bulunamadı. Açayım mı?", "Kayıt Yok", MessageBoxButtons.YesNo);
                if (res == DialogResult.Yes)
                {
                    _editingExisting = false;
                    txtDoktorKodu.Text = kod;
                    txtAd.Clear();
                    txtSoyad.Clear();
                    txtAd.Focus();
                }
                else
                {
                    ResetForm();
                }
                return;
            }

            _editingExisting = true;
            txtDoktorKodu.Text = rd["DoktorKodu"].ToString();
            txtAd.Text = rd["Ad"].ToString();
            txtSoyad.Text = rd["Soyad"].ToString();
        }

        private void btnKaydet_Click_1(object sender, EventArgs e)
        {
            var kod = txtDoktorKodu.Text.Trim();
            var ad = txtAd.Text.Trim();
            var soy = txtSoyad.Text.Trim();

            if (kod.Length == 0 || ad.Length == 0 || soy.Length == 0)
            {
                MessageBox.Show("Doktor Kodu, Ad, Soyad zorunludur.");
                return;
            }

            using var con = new SqlConnection(_cs);
            con.Open();

            bool exists;
            using (var chk = new SqlCommand("SELECT COUNT(*) FROM Doktor WHERE DoktorKodu=@k", con))
            {
                chk.Parameters.AddWithValue("@k", kod);
                exists = Convert.ToInt32(chk.ExecuteScalar()) > 0;
            }

            if (!exists)
            {
                using var ins = new SqlCommand(@"
                    INSERT INTO Doktor (DoktorKodu, Ad, Soyad)
                    VALUES (@k,@a,@s)", con);

                ins.Parameters.AddWithValue("@k", kod);
                ins.Parameters.AddWithValue("@a", ad);
                ins.Parameters.AddWithValue("@s", soy);

                ins.ExecuteNonQuery();
                MessageBox.Show("Doktor eklendi.");
            }
            else
            {
                using var upd = new SqlCommand(@"
                    UPDATE Doktor
                    SET Ad=@a, Soyad=@s
                    WHERE DoktorKodu=@k", con);

                upd.Parameters.AddWithValue("@k", kod);
                upd.Parameters.AddWithValue("@a", ad);
                upd.Parameters.AddWithValue("@s", soy);

                upd.ExecuteNonQuery();
                MessageBox.Show("Doktor güncellendi.");
            }

            RefreshGrid();
            ResetForm();
        }

        private void btnSil_Click_1(object sender, EventArgs e)
        {
            var kod = txtDoktorKodu.Text.Trim();
            if (kod.Length == 0)
            {
                MessageBox.Show("Silmek için Doktor Kodu girin (Enter ile getir) veya grid’den seçin.");
                return;
            }

            var res = MessageBox.Show("Bu doktoru silmek istiyor musunuz?", "Sil", MessageBoxButtons.YesNo);
            if (res != DialogResult.Yes) return;

            using var con = new SqlConnection(_cs);
            using var cmd = new SqlCommand("DELETE FROM Doktor WHERE DoktorKodu=@k", con);
            cmd.Parameters.AddWithValue("@k", kod);

            con.Open();
            try
            {
                cmd.ExecuteNonQuery();
                MessageBox.Show("Silindi.");
            }
            catch
            {
                // Islem tablosunda FK olabilir
                MessageBox.Show("Bu doktor işlem kayıtlarında kullanıldığı için silinemez.");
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

        private void dgvDoktor_CellClick_1(object sender, DataGridViewCellEventArgs e)
        {
            if (dgvDoktor.CurrentRow == null) return;

            txtDoktorKodu.Text = dgvDoktor.CurrentRow.Cells["DoktorKodu"].Value?.ToString();
            txtAd.Text = dgvDoktor.CurrentRow.Cells["Ad"].Value?.ToString();
            txtSoyad.Text = dgvDoktor.CurrentRow.Cells["Soyad"].Value?.ToString();

            _editingExisting = true;
        }

        private void RefreshGrid()
        {
            using var con = new SqlConnection(_cs);
            using var da = new SqlDataAdapter("SELECT DoktorKodu, Ad, Soyad FROM Doktor ORDER BY Ad, Soyad", con);
            var dt = new DataTable();
            da.Fill(dt);

            dgvDoktor.DataSource = dt;
            dgvDoktor.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private void ResetForm()
        {
            _editingExisting = false;
            txtDoktorKodu.Clear();
            txtAd.Clear();
            txtSoyad.Clear();
            txtDoktorKodu.Focus();
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void txtAd_TextChanged(object sender, EventArgs e)
        {

        }

       
    }
}


