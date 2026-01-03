using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using Microsoft.Data.SqlClient;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SaglikOcagiHastaTakip
{
    public partial class HastaIslemleriForm : Form
    {
        private readonly string _cs = ConfigurationManager.ConnectionStrings["Db"].ConnectionString;
        private int? _sevkId = null;

        public HastaIslemleriForm()
        {
            InitializeComponent();
        }
        private void HastaIslemleriForm_Load_1(object sender, EventArgs e)
        {
            LoadPoliklinikler();
            ResetFormForNewPatient();
        }

        private void LoadPoliklinikler()
        {
            using var con = new SqlConnection(_cs);
            using var da = new SqlDataAdapter("SELECT PoliklinikId, PoliklinikAdi FROM Poliklinik WHERE GecerliMi=1 ORDER BY PoliklinikAdi", con);
            var dt = new DataTable();
            da.Fill(dt);

            cbPoliklinik.DisplayMember = "PoliklinikAdi";
            cbPoliklinik.ValueMember = "PoliklinikId";
            cbPoliklinik.DataSource = dt;
        }
        private void txtDosyaNo_KeyPress_1(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Enter)
            {
                e.Handled = true;
                LoadHastaByDosyaNo(txtDosyaNo.Text.Trim());
            }
        }
        private void LoadHastaByDosyaNo(string dosyaNo)
        {
            if (dosyaNo.Length == 0) return;

            using var con = new SqlConnection(_cs);
            using var cmd = new SqlCommand("SELECT DosyaNo, Ad, Soyad, KurumAdi FROM Hasta WHERE DosyaNo=@d", con);
            cmd.Parameters.AddWithValue("@d", dosyaNo);

            con.Open();
            using var rd = cmd.ExecuteReader();

            if (!rd.Read())
            {
                MessageBox.Show("Hasta bulunamadı. Dosya numarasını kontrol edin veya Bul ile arayın.");
                ClearHastaFields();
                return;
            }

            txtDosyaNo.Text = rd["DosyaNo"].ToString();
            txtHastaAdi.Text = rd["Ad"].ToString();
            txtHastaSoyadi.Text = rd["Soyad"].ToString();
            txtKurumAdi.Text = rd["KurumAdi"]?.ToString();

            GenerateSiraNo();
        }
        private void ClearHastaFields()
        {
            txtHastaAdi.Clear();
            txtHastaSoyadi.Clear();
            txtKurumAdi.Clear();
            _sevkId = null;
            dgvIslemler.DataSource = null;
            lblToplamTutar.Text = "0,00";
        }
        private void GenerateSiraNo()
        {
            if (cbPoliklinik.SelectedValue == null) return;

            int polId = Convert.ToInt32(cbPoliklinik.SelectedValue);
            DateTime sevkTarih = dtSevkTarihi.Value.Date;

            using var con = new SqlConnection(_cs);
            using var cmd = new SqlCommand(@"
        SELECT ISNULL(MAX(SiraNo),0) 
        FROM Sevk 
        WHERE PoliklinikId=@p AND SevkTarihi=@t", con);

            cmd.Parameters.AddWithValue("@p", polId);
            cmd.Parameters.AddWithValue("@t", sevkTarih);

            con.Open();
            int max = Convert.ToInt32(cmd.ExecuteScalar());
            txtSiraNo.Text = (max + 1).ToString();
        }
        private void cbPoliklinik_SelectedIndexChanged_1(object sender, EventArgs e)
        {
            GenerateSiraNo();
        }
        private void btnKaydetSevk_Click_1(object sender, EventArgs e)
        {
            if (txtDosyaNo.Text.Trim().Length == 0)
            {
                MessageBox.Show("Önce hasta seçin (Dosya No).");
                return;
            }
            if (cbPoliklinik.SelectedValue == null)
            {
                MessageBox.Show("Poliklinik seçin.");
                return;
            }

            string dosyaNo = txtDosyaNo.Text.Trim();
            DateTime sevkTarihi = dtSevkTarihi.Value.Date;
            int polId = Convert.ToInt32(cbPoliklinik.SelectedValue);
            int siraNo = int.Parse(txtSiraNo.Text);
            TimeSpan kayitSaat = TimeSpan.Parse(DateTime.Now.ToString("HH:mm:ss"));

            using var con = new SqlConnection(_cs);
            con.Open();

            using (var chk = new SqlCommand("SELECT SevkId FROM Sevk WHERE DosyaNo=@d AND SevkTarihi=@t", con))
            {
                chk.Parameters.AddWithValue("@d", dosyaNo);
                chk.Parameters.AddWithValue("@t", sevkTarihi);
                var existing = chk.ExecuteScalar();
                if (existing != null)
                {
                    _sevkId = Convert.ToInt32(existing);
                    MessageBox.Show("Bu hasta için aynı tarihte sevk zaten var. Mevcut sevk açıldı.");
                    LoadIslemlerIntoGrid();
                    return;
                }
            }

            using (var cmd = new SqlCommand(@"
        INSERT INTO Sevk (DosyaNo, SevkTarihi, PoliklinikId, SiraNo, KayitSaati)
        VALUES (@d,@t,@p,@s,@k);
        SELECT SCOPE_IDENTITY();", con))
            {
                cmd.Parameters.AddWithValue("@d", dosyaNo);
                cmd.Parameters.AddWithValue("@t", sevkTarihi);
                cmd.Parameters.AddWithValue("@p", polId);
                cmd.Parameters.AddWithValue("@s", siraNo);
                cmd.Parameters.AddWithValue("@k", kayitSaat);

                _sevkId = Convert.ToInt32(cmd.ExecuteScalar());
            }

            MessageBox.Show("Sevk kaydedildi. Artık işlem/tahlil ekleyebilirsiniz.");
            LoadIslemlerIntoGrid();
        }
        private void LoadIslemlerIntoGrid()
        {
            if (_sevkId == null) return;

            using var con = new SqlConnection(_cs);
            using var da = new SqlDataAdapter(@"
        SELECT IslemId, IslemAdi, DoktorKodu, Miktar, BirimFiyat, (Miktar*BirimFiyat) AS Tutar, TarihSaat
        FROM Islem
        WHERE SevkId=@sid
        ORDER BY TarihSaat", con);

            da.SelectCommand.Parameters.AddWithValue("@sid", _sevkId.Value);

            var dt = new DataTable();
            da.Fill(dt);
            dgvIslemler.DataSource = dt;

            RecalcToplam();
        }

        private void RecalcToplam()
        {
            decimal toplam = 0;
            foreach (DataGridViewRow row in dgvIslemler.Rows)
            {
                if (row.Cells["Tutar"].Value != null)
                    toplam += Convert.ToDecimal(row.Cells["Tutar"].Value);
            }
            lblToplamTutar.Text = toplam.ToString("0.00");
        }
        private void btnEkle_Click_1(object sender, EventArgs e)
        {
            if (_sevkId == null)
            {
                MessageBox.Show("Önce sevk kaydedin.");
                return;
            }

            string islemAdi = txtIslemAdi.Text.Trim();
            string drKodu = txtDoktorKodu.Text.Trim();
            int miktar = (int)numMiktar.Value;
            decimal birim = numBirimFiyat.Value;

            if (islemAdi.Length == 0)
            {
                MessageBox.Show("İşlem adı girin.");
                return;
            }
            if (drKodu.Length == 0)
            {
                MessageBox.Show("Doktor kodu girin.");
                return;
            }

            if (!DoctorExists(drKodu))
            {
                MessageBox.Show("Doktor kodu bulunamadı. Önce Doktor Tanıtma’dan ekleyin.");
                return;
            }

            using var con = new SqlConnection(_cs);
            using var cmd = new SqlCommand(@"
        INSERT INTO Islem (SevkId, IslemAdi, DoktorKodu, Miktar, BirimFiyat, TarihSaat)
        VALUES (@sid, @ad, @dr, @m, @b, GETDATE());", con);

            cmd.Parameters.AddWithValue("@sid", _sevkId.Value);
            cmd.Parameters.AddWithValue("@ad", islemAdi);
            cmd.Parameters.AddWithValue("@dr", drKodu);
            cmd.Parameters.AddWithValue("@m", miktar);
            cmd.Parameters.AddWithValue("@b", birim);

            con.Open();
            cmd.ExecuteNonQuery();

            txtIslemAdi.Clear();
            txtDoktorKodu.Clear();
            numMiktar.Value = 1;
            numBirimFiyat.Value = 0;

            LoadIslemlerIntoGrid(); 
        }
        private bool DoctorExists(string doktorKodu)
        {
            using var con = new SqlConnection(_cs);
            using var cmd = new SqlCommand("SELECT COUNT(*) FROM Doktor WHERE DoktorKodu=@k", con);
            cmd.Parameters.AddWithValue("@k", doktorKodu);

            con.Open();
            int c = Convert.ToInt32(cmd.ExecuteScalar());
            return c > 0;
        }
        private void btnSecSil_Click_1(object sender, EventArgs e)
        {
            if (dgvIslemler.CurrentRow == null)
            {
                MessageBox.Show("Silmek için grid’den bir satır seçin.");
                return;
            }

            var idObj = dgvIslemler.CurrentRow.Cells["IslemId"].Value;
            if (idObj == null)
            {
                MessageBox.Show("Seçilen satırın ID bilgisi alınamadı.");
                return;
            }

            int islemId = Convert.ToInt32(idObj);

            var ok = MessageBox.Show("Seçilen işlemi silmek istiyor musunuz?", "Onay", MessageBoxButtons.YesNo);
            if (ok != DialogResult.Yes) return;

            using var con = new SqlConnection(_cs);
            using var cmd = new SqlCommand("DELETE FROM Islem WHERE IslemId=@id", con);
            cmd.Parameters.AddWithValue("@id", islemId);

            con.Open();
            cmd.ExecuteNonQuery();

            LoadIslemlerIntoGrid();
            if (dgvIslemler.Columns["IslemId"] != null)
                dgvIslemler.Columns["IslemId"].Visible = false;

        }
        private void btnTaburcu_Click_1(object sender, EventArgs e)
        {
            if (_sevkId == null)
            {
                MessageBox.Show("Önce sevk seçili olmalı.");
                return;
            }

            var ok = MessageBox.Show("Hastayı taburcu etmek istiyor musunuz? (Çıkış saati yazılacak)",
                                     "Taburcu", MessageBoxButtons.YesNo);
            if (ok != DialogResult.Yes) return;

            using var con = new SqlConnection(_cs);
            using var cmd = new SqlCommand(@"
        UPDATE Sevk
        SET CikisSaati = CONVERT(time, GETDATE())
        WHERE SevkId=@sid;", con);

            cmd.Parameters.AddWithValue("@sid", _sevkId.Value);

            con.Open();
            cmd.ExecuteNonQuery();

            MessageBox.Show("Hasta taburcu edildi.");

            ResetFormForNewPatient();
        }
        private void btnYeni_Click_1(object sender, EventArgs e)
        {
            ResetFormForNewPatient();
        }

        private void btnCikis_Click_1(object sender, EventArgs e)
        {
            this.Close();
        }
        private void ResetFormForNewPatient()
        {
            txtDosyaNo.Clear();
            ClearHastaFields();

            dtSevkTarihi.Value = DateTime.Today;
            txtKayitSaati.Text = DateTime.Now.ToString("HH:mm:ss");
            if (cbPoliklinik.Items.Count > 0) cbPoliklinik.SelectedIndex = 0;
            GenerateSiraNo();

            txtDosyaNo.Focus();
        }
        private void btnBul_Click_1(object sender, EventArgs e)
        {
            using var frm = new HastaAramaForm();
            var res = frm.ShowDialog();

            if (res == DialogResult.OK && !string.IsNullOrWhiteSpace(frm.SelectedDosyaNo))
            {
                txtDosyaNo.Text = frm.SelectedDosyaNo;
                LoadHastaByDosyaNo(frm.SelectedDosyaNo); 
            }
        }
        private void btnHastaBilgileri_Click(object sender, EventArgs e)
        {
            var dosyaNo = txtDosyaNo.Text.Trim();
            using var frm = new HastaBilgileriForm(dosyaNo.Length == 0 ? null : dosyaNo);
            frm.ShowDialog();

            if (!string.IsNullOrWhiteSpace(frm.CurrentDosyaNo))
            {
                txtDosyaNo.Text = frm.CurrentDosyaNo;
                LoadHastaByDosyaNo(frm.CurrentDosyaNo); 
            }
        }
        private void txtDoktorKodu_KeyPress_1(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Enter)
            {
                e.Handled = true;
                var kod = txtDoktorKodu.Text.Trim();
                if (kod.Length == 0) return;

                if (DoctorExists(kod))
                    MessageBox.Show("Doktor bulundu.");
                else
                    MessageBox.Show("Doktor bulunamadı. Referanslar > Doktor Tanıtma’dan ekleyin.");
            }
        }

        private void btnYazdir_Click(object sender, EventArgs e)
        {

        }
    }
}
