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
    public partial class SaglikPersoneliTanitmaForm : Form
    {
        private readonly string _cs = ConfigurationManager.ConnectionStrings["Db"].ConnectionString;

        public SaglikPersoneliTanitmaForm()
        {
            InitializeComponent();
        }
        private void SaglikPersoneliTanitmaForm_Load_1(object sender, EventArgs e)
        {
            RefreshGrid();
            ResetForm();
        }

        private void txtPersonelKodu_KeyPress_1(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Enter)
            {
                e.Handled = true;
                var kod = txtPersonelKodu.Text.Trim();
                if (kod.Length == 0) return;

                LoadByCodeOrAskCreate(kod);
            }
        }

        private void LoadByCodeOrAskCreate(string kod)
        {
            using var con = new SqlConnection(_cs);
            using var cmd = new SqlCommand(@"
                SELECT PersonelKodu, Ad, Soyad, Gorev, Telefon
                FROM SaglikPersoneli
                WHERE PersonelKodu=@k", con);

            cmd.Parameters.AddWithValue("@k", kod);

            con.Open();
            using var rd = cmd.ExecuteReader();

            if (!rd.Read())
            {
                var res = MessageBox.Show("Böyle bir personel bulunamadı. Açayım mı?", "Kayıt Yok", MessageBoxButtons.YesNo);
                if (res == DialogResult.Yes)
                {
                    txtPersonelKodu.Text = kod;
                    txtAd.Clear();
                    txtSoyad.Clear();
                    txtGorev.Clear();
                    txtTelefon.Clear();
                    txtAd.Focus();
                }
                else
                {
                    ResetForm();
                }
                return;
            }

            txtPersonelKodu.Text = rd["PersonelKodu"].ToString();
            txtAd.Text = rd["Ad"].ToString();
            txtSoyad.Text = rd["Soyad"].ToString();
            txtGorev.Text = rd["Gorev"]?.ToString();
            txtTelefon.Text = rd["Telefon"]?.ToString();
        }

        private void btnKaydet_Click_1(object sender, EventArgs e)
        {
            var kod = txtPersonelKodu.Text.Trim();
            var ad = txtAd.Text.Trim();
            var soy = txtSoyad.Text.Trim();
            var gorev = txtGorev.Text.Trim();
            var tel = txtTelefon.Text.Trim();

            if (kod.Length == 0 || ad.Length == 0 || soy.Length == 0)
            {
                MessageBox.Show("Personel Kodu, Ad, Soyad zorunludur.");
                return;
            }

            using var con = new SqlConnection(_cs);
            con.Open();

            bool exists;
            using (var chk = new SqlCommand("SELECT COUNT(*) FROM SaglikPersoneli WHERE PersonelKodu=@k", con))
            {
                chk.Parameters.AddWithValue("@k", kod);
                exists = Convert.ToInt32(chk.ExecuteScalar()) > 0;
            }

            if (!exists)
            {
                using var ins = new SqlCommand(@"
                    INSERT INTO SaglikPersoneli (PersonelKodu, Ad, Soyad, Gorev, Telefon)
                    VALUES (@k,@a,@s,@g,@t)", con);

                ins.Parameters.AddWithValue("@k", kod);
                ins.Parameters.AddWithValue("@a", ad);
                ins.Parameters.AddWithValue("@s", soy);
                ins.Parameters.AddWithValue("@g", gorev.Length == 0 ? (object)DBNull.Value : gorev);
                ins.Parameters.AddWithValue("@t", tel.Length == 0 ? (object)DBNull.Value : tel);

                ins.ExecuteNonQuery();
                MessageBox.Show("Personel eklendi.");
            }
            else
            {
                using var upd = new SqlCommand(@"
                    UPDATE SaglikPersoneli
                    SET Ad=@a, Soyad=@s, Gorev=@g, Telefon=@t
                    WHERE PersonelKodu=@k", con);

                upd.Parameters.AddWithValue("@k", kod);
                upd.Parameters.AddWithValue("@a", ad);
                upd.Parameters.AddWithValue("@s", soy);
                upd.Parameters.AddWithValue("@g", gorev.Length == 0 ? (object)DBNull.Value : gorev);
                upd.Parameters.AddWithValue("@t", tel.Length == 0 ? (object)DBNull.Value : tel);

                upd.ExecuteNonQuery();
                MessageBox.Show("Personel güncellendi.");
            }

            RefreshGrid();
            ResetForm();
        }

        private void btnSil_Click_1(object sender, EventArgs e)
        {
            var kod = txtPersonelKodu.Text.Trim();
            if (kod.Length == 0)
            {
                MessageBox.Show("Silmek için Personel Kodu girin (Enter ile getir) veya grid’den seçin.");
                return;
            }

            var res = MessageBox.Show("Bu personeli silmek istiyor musunuz?", "Sil", MessageBoxButtons.YesNo);
            if (res != DialogResult.Yes) return;

            using var con = new SqlConnection(_cs);
            using var cmd = new SqlCommand("DELETE FROM SaglikPersoneli WHERE PersonelKodu=@k", con);
            cmd.Parameters.AddWithValue("@k", kod);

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

        private void dgvPersonel_CellClick_1(object sender, DataGridViewCellEventArgs e)
        {
            if (dgvPersonel.CurrentRow == null) return;

            txtPersonelKodu.Text = dgvPersonel.CurrentRow.Cells["PersonelKodu"].Value?.ToString();
            txtAd.Text = dgvPersonel.CurrentRow.Cells["Ad"].Value?.ToString();
            txtSoyad.Text = dgvPersonel.CurrentRow.Cells["Soyad"].Value?.ToString();
            txtGorev.Text = dgvPersonel.CurrentRow.Cells["Gorev"].Value?.ToString();
            txtTelefon.Text = dgvPersonel.CurrentRow.Cells["Telefon"].Value?.ToString();
        }

        private void RefreshGrid()
        {
            using var con = new SqlConnection(_cs);
            using var da = new SqlDataAdapter(
                "SELECT PersonelKodu, Ad, Soyad, Gorev, Telefon FROM SaglikPersoneli ORDER BY Ad, Soyad", con);

            var dt = new DataTable();
            da.Fill(dt);

            dgvPersonel.DataSource = dt;
            dgvPersonel.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private void ResetForm()
        {
            txtPersonelKodu.Clear();
            txtAd.Clear();
            txtSoyad.Clear();
            txtGorev.Clear();
            txtTelefon.Clear();
            txtPersonelKodu.Focus();
        }

        
    }
}
    

