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
    public partial class KullaniciTanitmaForm : Form
    {
        private readonly string _cs = ConfigurationManager.ConnectionStrings["Db"].ConnectionString;
        private int? _kullaniciId = null;

        public KullaniciTanitmaForm()
        {
            InitializeComponent();
        }
        private void KullaniciTanitmaForm_Load_1(object sender, EventArgs e)
        {
            cbYetki.Items.Clear();
            cbYetki.Items.Add("Admin");
            cbYetki.Items.Add("Normal");
            cbYetki.SelectedIndex = 1;

            RefreshGrid();
            ResetForm();
        }

        private void txtKullaniciAdi_KeyPress_1(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Enter)
            {
                e.Handled = true;
                var user = txtKullaniciAdi.Text.Trim();
                if (user.Length == 0) return;

                LoadByUsernameOrAskCreate(user);
            }
        }

        private void LoadByUsernameOrAskCreate(string username)
        {
            using var con = new SqlConnection(_cs);
            using var cmd = new SqlCommand(@"
                SELECT KullaniciId, KullaniciAdi, Sifre, Yetki
                FROM Kullanici
                WHERE KullaniciAdi=@u", con);

            cmd.Parameters.AddWithValue("@u", username);

            con.Open();
            using var rd = cmd.ExecuteReader();

            if (!rd.Read())
            {
                var res = MessageBox.Show("Bu kullanıcı bulunamadı. Açayım mı?", "Kayıt Yok", MessageBoxButtons.YesNo);
                if (res == DialogResult.Yes)
                {
                    _kullaniciId = null;
                    txtKullaniciAdi.Text = username;
                    txtSifre.Clear();
                    cbYetki.SelectedItem = "Normal";
                    txtSifre.Focus();
                }
                else
                {
                    ResetForm();
                }
                return;
            }

            _kullaniciId = Convert.ToInt32(rd["KullaniciId"]);
            txtKullaniciAdi.Text = rd["KullaniciAdi"].ToString();
            txtSifre.Text = rd["Sifre"].ToString();
            cbYetki.SelectedItem = rd["Yetki"].ToString();
        }

        private void btnKaydet_Click_1(object sender, EventArgs e)
        {
            var user = txtKullaniciAdi.Text.Trim();
            var pass = txtSifre.Text;
            var yetki = cbYetki.SelectedItem?.ToString() ?? "Normal";

            if (user.Length == 0 || pass.Length == 0)
            {
                MessageBox.Show("Kullanıcı adı ve şifre zorunludur.");
                return;
            }

            using var con = new SqlConnection(_cs);
            con.Open();

            bool exists;
            int? existingId = null;

            using (var chk = new SqlCommand("SELECT KullaniciId FROM Kullanici WHERE KullaniciAdi=@u", con))
            {
                chk.Parameters.AddWithValue("@u", user);
                var r = chk.ExecuteScalar();
                exists = (r != null);
                if (exists) existingId = Convert.ToInt32(r);
            }

            if (!exists)
            {
                using var ins = new SqlCommand(@"
                    INSERT INTO Kullanici (KullaniciAdi, Sifre, Yetki)
                    VALUES (@u,@p,@y)", con);

                ins.Parameters.AddWithValue("@u", user);
                ins.Parameters.AddWithValue("@p", pass);
                ins.Parameters.AddWithValue("@y", yetki);

                ins.ExecuteNonQuery();
                MessageBox.Show("Kullanıcı eklendi.");
            }
            else
            {
                using var upd = new SqlCommand(@"
                    UPDATE Kullanici
                    SET Sifre=@p, Yetki=@y
                    WHERE KullaniciId=@id", con);

                upd.Parameters.AddWithValue("@p", pass);
                upd.Parameters.AddWithValue("@y", yetki);
                upd.Parameters.AddWithValue("@id", existingId.Value);

                upd.ExecuteNonQuery();
                MessageBox.Show("Kullanıcı güncellendi.");
            }

            RefreshGrid();
            ResetForm();
        }

        private void btnSil_Click_1(object sender, EventArgs e)
        {
            var user = txtKullaniciAdi.Text.Trim();
            if (user.Length == 0)
            {
                MessageBox.Show("Silmek için kullanıcı adı girin (Enter ile getir) veya grid’den seçin.");
                return;
            }

            if (user.Equals("admin", StringComparison.OrdinalIgnoreCase))
            {
                MessageBox.Show("Admin hesabı silinemez (ödev güvenliği için).");
                return;
            }

            var res = MessageBox.Show("Bu kullanıcıyı silmek istiyor musunuz?", "Sil", MessageBoxButtons.YesNo);
            if (res != DialogResult.Yes) return;

            using var con = new SqlConnection(_cs);
            using var cmd = new SqlCommand("DELETE FROM Kullanici WHERE KullaniciAdi=@u", con);
            cmd.Parameters.AddWithValue("@u", user);

            con.Open();
            cmd.ExecuteNonQuery();

            MessageBox.Show("Silindi.");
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

        private void dgvKullanici_CellClick_1(object sender, DataGridViewCellEventArgs e)
        {
            if (dgvKullanici.CurrentRow == null) return;

            _kullaniciId = Convert.ToInt32(dgvKullanici.CurrentRow.Cells["KullaniciId"].Value);
            txtKullaniciAdi.Text = dgvKullanici.CurrentRow.Cells["KullaniciAdi"].Value?.ToString();
            txtSifre.Text = dgvKullanici.CurrentRow.Cells["Sifre"].Value?.ToString();
            cbYetki.SelectedItem = dgvKullanici.CurrentRow.Cells["Yetki"].Value?.ToString();
        }

        private void RefreshGrid()
        {
            using var con = new SqlConnection(_cs);
            using var da = new SqlDataAdapter("SELECT KullaniciId, KullaniciAdi, Sifre, Yetki FROM Kullanici ORDER BY KullaniciAdi", con);
            var dt = new DataTable();
            da.Fill(dt);

            dgvKullanici.DataSource = dt;
            dgvKullanici.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            if (dgvKullanici.Columns["KullaniciId"] != null)
                dgvKullanici.Columns["KullaniciId"].Visible = false;
        }

        private void ResetForm()
        {
            _kullaniciId = null;
            txtKullaniciAdi.Clear();
            txtSifre.Clear();
            cbYetki.SelectedItem = "Normal";
            txtKullaniciAdi.Focus();
        }

        
    }
}
    

