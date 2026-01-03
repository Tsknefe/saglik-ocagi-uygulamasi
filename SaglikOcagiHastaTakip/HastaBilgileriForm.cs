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
    public partial class HastaBilgileriForm : Form
    {
        private readonly string _cs = ConfigurationManager.ConnectionStrings["Db"].ConnectionString;

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string? CurrentDosyaNo { get; private set; } 

        public HastaBilgileriForm()
        {
            InitializeComponent();
            cbCinsiyet.Items.AddRange(new object[] { "Erkek", "Kadın", "Diğer" });
        }
        public HastaBilgileriForm(string? dosyaNo) : this()
        {
            if (!string.IsNullOrWhiteSpace(dosyaNo))
            {
                txtDosyaNo.Text = dosyaNo;
                LoadHasta(dosyaNo);
            }
        }
        private void txtDosyaNo_KeyPress_1(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Enter)
            {
                e.Handled = true;
                var dn = txtDosyaNo.Text.Trim();
                if (dn.Length == 0) return;

                LoadHasta(dn);
            }
        }

        private void LoadHasta(string dosyaNo)
        {
            using var con = new SqlConnection(_cs);
            using var cmd = new SqlCommand(@"
                SELECT DosyaNo, Ad, Soyad, KurumAdi, TCKN, DogumTarihi, Cinsiyet,
                       Telefon, Eposta, Adres, Il, Ilce
                FROM Hasta
                WHERE DosyaNo=@d", con);

            cmd.Parameters.AddWithValue("@d", dosyaNo);

            con.Open();
            using var rd = cmd.ExecuteReader();

            if (!rd.Read())
            {
                MessageBox.Show("Bu dosya numarasıyla hasta bulunamadı. Yeni kayıt olarak girip Kaydet’e basabilirsiniz.");
                ClearFieldsExceptDosyaNo();
                CurrentDosyaNo = dosyaNo;
                return;
            }

            txtDosyaNo.Text = rd["DosyaNo"].ToString();
            txtAd.Text = rd["Ad"].ToString();
            txtSoyad.Text = rd["Soyad"].ToString();
            txtKurumAdi.Text = rd["KurumAdi"]?.ToString();

            txtTCKN.Text = rd["TCKN"]?.ToString();
            txtTelefon.Text = rd["Telefon"]?.ToString();
            txtEposta.Text = rd["Eposta"]?.ToString();
            txtAdres.Text = rd["Adres"]?.ToString();
            txtIl.Text = rd["Il"]?.ToString();
            txtIlce.Text = rd["Ilce"]?.ToString();

            var cins = rd["Cinsiyet"]?.ToString();
            if (!string.IsNullOrWhiteSpace(cins)) cbCinsiyet.Text = cins;

            if (rd["DogumTarihi"] != DBNull.Value)
            {
                dtDogumTarihi.Checked = true;
                dtDogumTarihi.Value = Convert.ToDateTime(rd["DogumTarihi"]);
            }
            else
            {
                dtDogumTarihi.Checked = false;
            }

            CurrentDosyaNo = txtDosyaNo.Text.Trim();
        }

        private void btnKaydet_Click_1(object sender, EventArgs e)
        {
            var dosyaNo = txtDosyaNo.Text.Trim();
            var ad = txtAd.Text.Trim();
            var soyad = txtSoyad.Text.Trim();

            if (dosyaNo.Length == 0 || ad.Length == 0 || soyad.Length == 0)
            {
                MessageBox.Show("Dosya No, Ad, Soyad zorunludur.");
                return;
            }

            using var con = new SqlConnection(_cs);
            con.Open();

            bool exists;
            using (var chk = new SqlCommand("SELECT COUNT(*) FROM Hasta WHERE DosyaNo=@d", con))
            {
                chk.Parameters.AddWithValue("@d", dosyaNo);
                exists = Convert.ToInt32(chk.ExecuteScalar()) > 0;
            }

            DateTime? dogum = dtDogumTarihi.Checked ? dtDogumTarihi.Value.Date : (DateTime?)null;

            if (!exists)
            {
                using var ins = new SqlCommand(@"
                    INSERT INTO Hasta (DosyaNo, Ad, Soyad, KurumAdi, TCKN, DogumTarihi, Cinsiyet,
                                       Telefon, Eposta, Adres, Il, Ilce)
                    VALUES (@DosyaNo,@Ad,@Soyad,@Kurum,@TCKN,@Dogum,@Cinsiyet,
                            @Tel,@Eposta,@Adres,@Il,@Ilce)", con);

                FillHastaParams(ins, dosyaNo, ad, soyad, dogum);
                ins.ExecuteNonQuery();
            }
            else
            {
                using var upd = new SqlCommand(@"
                    UPDATE Hasta
                    SET Ad=@Ad, Soyad=@Soyad, KurumAdi=@Kurum, TCKN=@TCKN, DogumTarihi=@Dogum, Cinsiyet=@Cinsiyet,
                        Telefon=@Tel, Eposta=@Eposta, Adres=@Adres, Il=@Il, Ilce=@Ilce
                    WHERE DosyaNo=@DosyaNo", con);

                FillHastaParams(upd, dosyaNo, ad, soyad, dogum);
                upd.ExecuteNonQuery();
            }

            CurrentDosyaNo = dosyaNo;
            MessageBox.Show("Hasta bilgileri kaydedildi.");
        }

        private void FillHastaParams(SqlCommand cmd, string dosyaNo, string ad, string soyad, DateTime? dogum)
        {
            cmd.Parameters.AddWithValue("@DosyaNo", dosyaNo);
            cmd.Parameters.AddWithValue("@Ad", ad);
            cmd.Parameters.AddWithValue("@Soyad", soyad);
            cmd.Parameters.AddWithValue("@Kurum", (object?)txtKurumAdi.Text.Trim() ?? DBNull.Value);

            var tckn = txtTCKN.Text.Trim();
            cmd.Parameters.AddWithValue("@TCKN", tckn.Length == 0 ? (object)DBNull.Value : tckn);

            cmd.Parameters.AddWithValue("@Dogum", dogum.HasValue ? dogum.Value : (object)DBNull.Value);

            var cins = cbCinsiyet.Text.Trim();
            cmd.Parameters.AddWithValue("@Cinsiyet", cins.Length == 0 ? (object)DBNull.Value : cins);

            var tel = txtTelefon.Text.Trim();
            cmd.Parameters.AddWithValue("@Tel", tel.Length == 0 ? (object)DBNull.Value : tel);

            var ep = txtEposta.Text.Trim();
            cmd.Parameters.AddWithValue("@Eposta", ep.Length == 0 ? (object)DBNull.Value : ep);

            var adr = txtAdres.Text.Trim();
            cmd.Parameters.AddWithValue("@Adres", adr.Length == 0 ? (object)DBNull.Value : adr);

            var il = txtIl.Text.Trim();
            cmd.Parameters.AddWithValue("@Il", il.Length == 0 ? (object)DBNull.Value : il);

            var ilce = txtIlce.Text.Trim();
            cmd.Parameters.AddWithValue("@Ilce", ilce.Length == 0 ? (object)DBNull.Value : ilce);
        }

        private void btnYeni_Click_1(object sender, EventArgs e)
        {
            txtDosyaNo.Clear();
            ClearFieldsExceptDosyaNo();
            CurrentDosyaNo = null;
            txtDosyaNo.Focus();
        }

        private void btnKapat_Click_1(object sender, EventArgs e)
        {
            this.Close();
        }

        private void ClearFieldsExceptDosyaNo()
        {
            txtAd.Clear();
            txtSoyad.Clear();
            txtKurumAdi.Clear();

            txtTCKN.Clear();
            dtDogumTarihi.Checked = false;
            cbCinsiyet.SelectedIndex = -1;

            txtTelefon.Clear();
            txtEposta.Clear();
            txtAdres.Clear();
            txtIl.Clear();
            txtIlce.Clear();
        }

        
    }
}



