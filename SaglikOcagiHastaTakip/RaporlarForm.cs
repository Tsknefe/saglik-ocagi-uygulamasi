using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Drawing;
using System.Drawing.Printing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SaglikOcagiHastaTakip
{
    public partial class RaporlarForm : Form
    {
        private readonly string _cs = ConfigurationManager.ConnectionStrings["Db"].ConnectionString;
        private DataTable? _sevkTable;
        private DataTable? _detayTable;
        private PrintDocument _pd = new PrintDocument();
        private string _printText = "";
        private int _printPos = 0;

        public RaporlarForm()
        {
            InitializeComponent();
        }
        private void RaporlarForm_Load_1(object sender, EventArgs e)
        {
            dtBas.Value = DateTime.Today.AddDays(-7);
            dtBit.Value = DateTime.Today;

            rbHepsi.Checked = true;
            _pd.PrintPage += Pd_PrintPage;
            LoadPolikliniklerWithAll();
        }

        private void LoadPolikliniklerWithAll()
        {
            using var con = new SqlConnection(_cs);
            using var da = new SqlDataAdapter(
                "SELECT PoliklinikId, PoliklinikAdi FROM Poliklinik WHERE GecerliMi=1 ORDER BY PoliklinikAdi", con);

            var dt = new DataTable();
            da.Fill(dt);

            var allRow = dt.NewRow();
            allRow["PoliklinikId"] = 0;
            allRow["PoliklinikAdi"] = "Tümü";
            dt.Rows.InsertAt(allRow, 0);

            cbPoliklinik.DisplayMember = "PoliklinikAdi";
            cbPoliklinik.ValueMember = "PoliklinikId";
            cbPoliklinik.DataSource = dt;
            cbPoliklinik.SelectedIndex = 0;
        }
        private void btnListele_Click_1(object sender, EventArgs e)
        {
            LoadSevkRapor();
        }

        private void LoadSevkRapor()
        {
            DateTime bas = dtBas.Value.Date;
            DateTime bit = dtBit.Value.Date;

            int polId = Convert.ToInt32(cbPoliklinik.SelectedValue);
            string drKodu = txtDoktorKodu.Text.Trim();

            string taburcuFilter = "";
            if (rbTaburcu.Checked) taburcuFilter = "AND s.CikisSaati IS NOT NULL";
            else if (rbAktif.Checked) taburcuFilter = "AND s.CikisSaati IS NULL";

            string polFilter = (polId == 0) ? "" : "AND s.PoliklinikId=@polId";

            string doktorFilter = "";
            if (drKodu.Length > 0)
            {
                doktorFilter = @"
AND EXISTS (
    SELECT 1 FROM Islem i
    WHERE i.SevkId = s.SevkId AND i.DoktorKodu = @drKodu
)";
            }

            using var con = new SqlConnection(_cs);
            using var cmd = new SqlCommand($@"
SELECT
    s.SevkId,
    s.SevkTarihi,
    s.DosyaNo,
    h.Ad,
    h.Soyad,
    p.PoliklinikAdi,
    s.SiraNo,
    s.KayitSaati,
    s.CikisSaati,
    ISNULL(SUM(i.Miktar * i.BirimFiyat), 0) AS SevkToplam
FROM Sevk s
JOIN Hasta h ON h.DosyaNo = s.DosyaNo
JOIN Poliklinik p ON p.PoliklinikId = s.PoliklinikId
LEFT JOIN Islem i ON i.SevkId = s.SevkId
WHERE s.SevkTarihi >= @bas AND s.SevkTarihi <= @bit
{polFilter}
{taburcuFilter}
{doktorFilter}
GROUP BY s.SevkId, s.SevkTarihi, s.DosyaNo, h.Ad, h.Soyad, p.PoliklinikAdi, s.SiraNo, s.KayitSaati, s.CikisSaati
ORDER BY s.SevkTarihi DESC, p.PoliklinikAdi, s.SiraNo;", con);

            cmd.Parameters.AddWithValue("@bas", bas);
            cmd.Parameters.AddWithValue("@bit", bit);

            if (polId != 0) cmd.Parameters.AddWithValue("@polId", polId);
            if (drKodu.Length > 0) cmd.Parameters.AddWithValue("@drKodu", drKodu);

            using var da = new SqlDataAdapter(cmd);
            var dt = new DataTable();
            da.Fill(dt);

            _sevkTable = dt;
            dgvSevkRapor.DataSource = dt;
            dgvSevkRapor.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            if (dgvSevkRapor.Columns["SevkId"] != null)
                dgvSevkRapor.Columns["SevkId"].Visible = false;

            RecalcGenelToplam();

            dgvDetayIslemler.DataSource = null;
            lblSevkToplam.Text = "0.00";
        }

        private void RecalcGenelToplam()
        {
            decimal t = 0;
            if (_sevkTable != null)
            {
                foreach (DataRow r in _sevkTable.Rows)
                    t += Convert.ToDecimal(r["SevkToplam"]);
            }
            lblGenelToplam.Text = t.ToString("0.00");
        }
        private void dgvSevkRapor_SelectionChanged_1(object sender, EventArgs e)
        {
            if (dgvSevkRapor.CurrentRow == null) return;
            var sidObj = dgvSevkRapor.CurrentRow.Cells["SevkId"].Value;
            if (sidObj == null) return;

            int sevkId = Convert.ToInt32(sidObj);
            LoadSevkDetay(sevkId);
        }

        private void LoadSevkDetay(int sevkId)
        {
            using var con = new SqlConnection(_cs);
            using var cmd = new SqlCommand(@"
SELECT
    i.IslemId,
    i.IslemAdi,
    i.DoktorKodu,
    d.Ad + ' ' + d.Soyad AS DoktorAdi,
    i.Miktar,
    i.BirimFiyat,
    (i.Miktar * i.BirimFiyat) AS Tutar,
    i.TarihSaat
FROM Islem i
LEFT JOIN Doktor d ON d.DoktorKodu = i.DoktorKodu
WHERE i.SevkId=@sid
ORDER BY i.TarihSaat;", con);

            cmd.Parameters.AddWithValue("@sid", sevkId);

            using var da = new SqlDataAdapter(cmd);
            var dt = new DataTable();
            da.Fill(dt);

            _detayTable = dt;
            dgvDetayIslemler.DataSource = dt;
            dgvDetayIslemler.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            if (dgvDetayIslemler.Columns["IslemId"] != null)
                dgvDetayIslemler.Columns["IslemId"].Visible = false;

            decimal toplam = 0;
            foreach (DataRow r in dt.Rows)
                toplam += Convert.ToDecimal(r["Tutar"]);
            lblSevkToplam.Text = toplam.ToString("0.00");
        }
        private void btnYazdir_Click_1(object sender, EventArgs e)
        {
            if (dgvSevkRapor.CurrentRow == null)
            {
                MessageBox.Show("Yazdırmak için bir sevk seçin.");
                return;
            }

            string dosyaNo = dgvSevkRapor.CurrentRow.Cells["DosyaNo"].Value?.ToString() ?? "";
            string ad = dgvSevkRapor.CurrentRow.Cells["Ad"].Value?.ToString() ?? "";
            string soyad = dgvSevkRapor.CurrentRow.Cells["Soyad"].Value?.ToString() ?? "";
            string pol = dgvSevkRapor.CurrentRow.Cells["PoliklinikAdi"].Value?.ToString() ?? "";
            string tarih = dgvSevkRapor.CurrentRow.Cells["SevkTarihi"].Value?.ToString() ?? "";
            string sira = dgvSevkRapor.CurrentRow.Cells["SiraNo"].Value?.ToString() ?? "";
            string kayit = dgvSevkRapor.CurrentRow.Cells["KayitSaati"].Value?.ToString() ?? "";
            string cikis = dgvSevkRapor.CurrentRow.Cells["CikisSaati"].Value?.ToString() ?? "";

            var sb = new StringBuilder();
            sb.AppendLine("SAĞLIK OCAĞI HASTA TAKİP SİSTEMİ");
            sb.AppendLine("--------------------------------");
            sb.AppendLine($"Dosya No : {dosyaNo}");
            sb.AppendLine($"Hasta    : {ad} {soyad}");
            sb.AppendLine($"Poliklinik: {pol}");
            sb.AppendLine($"Sevk Tarihi: {tarih}");
            sb.AppendLine($"Sıra No  : {sira}");
            sb.AppendLine($"Kayıt Saati: {kayit}");
            sb.AppendLine($"Çıkış Saati: {(string.IsNullOrWhiteSpace(cikis) ? "TABURCU EDİLMEDİ" : cikis)}");
            sb.AppendLine();
            sb.AppendLine("İŞLEMLER");
            sb.AppendLine("--------------------------------");

            if (_detayTable != null && _detayTable.Rows.Count > 0)
            {
                foreach (DataRow r in _detayTable.Rows)
                {
                    sb.AppendLine($"{r["TarihSaat"]} | {r["IslemAdi"]} | Dr:{r["DoktorKodu"]} {r["DoktorAdi"]} | " +
                                  $"M:{r["Miktar"]} F:{Convert.ToDecimal(r["BirimFiyat"]):0.00} T:{Convert.ToDecimal(r["Tutar"]):0.00}");
                }
            }
            else
            {
                sb.AppendLine("(İşlem yok)");
            }

            sb.AppendLine();
            sb.AppendLine($"SEVK TOPLAM: {lblSevkToplam.Text}");
            sb.AppendLine("--------------------------------");

            _printText = sb.ToString();
            _printPos = 0;

            using var dlg = new PrintPreviewDialog();
            dlg.Document = _pd;
            dlg.Width = 1000;
            dlg.Height = 700;
            dlg.ShowDialog();
        }
        private void Pd_PrintPage(object sender, PrintPageEventArgs e)
        {
            var font = new Font("Consolas", 10);
            float left = e.MarginBounds.Left;
            float top = e.MarginBounds.Top;

            int charsFitted, linesFilled;
            e.Graphics.MeasureString(_printText.Substring(_printPos), font, e.MarginBounds.Size,
                StringFormat.GenericDefault, out charsFitted, out linesFilled);

            e.Graphics.DrawString(_printText.Substring(_printPos, charsFitted), font, Brushes.Black, left, top);

            _printPos += charsFitted;
            e.HasMorePages = _printPos < _printText.Length;
        }

    }
}
