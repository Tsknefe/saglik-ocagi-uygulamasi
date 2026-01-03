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
    public partial class HastaAramaForm : Form
    {

        private readonly string _cs = ConfigurationManager.ConnectionStrings["Db"].ConnectionString;

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string? SelectedDosyaNo { get; private set; }

        public HastaAramaForm()
        {
            InitializeComponent();
        }
        private void HastaAramaForm_Load_1(object sender, EventArgs e)
        {
            LoadHastalar(); 
        }

        private void btnSorgula_Click_1(object sender, EventArgs e)
        {
            LoadHastalar();
        }

        private void LoadHastalar()
        {
            string ad = txtAd.Text.Trim();
            string soyad = txtSoyad.Text.Trim();
            string kurum = txtKurum.Text.Trim();

            using var con = new SqlConnection(_cs);
            using var cmd = new SqlCommand(@"
                SELECT DosyaNo, Ad, Soyad, KurumAdi
                FROM Hasta
                WHERE (@ad = '' OR Ad LIKE @adLike)
                  AND (@soyad = '' OR Soyad LIKE @soyadLike)
                  AND (@kurum = '' OR ISNULL(KurumAdi,'') LIKE @kurumLike)
                ORDER BY Ad, Soyad", con);

            cmd.Parameters.AddWithValue("@ad", ad);
            cmd.Parameters.AddWithValue("@soyad", soyad);
            cmd.Parameters.AddWithValue("@kurum", kurum);

            cmd.Parameters.AddWithValue("@adLike", $"%{ad}%");
            cmd.Parameters.AddWithValue("@soyadLike", $"%{soyad}%");
            cmd.Parameters.AddWithValue("@kurumLike", $"%{kurum}%");

            using var da = new SqlDataAdapter(cmd);
            var dt = new DataTable();
            da.Fill(dt);

            dgvHastalar.DataSource = dt;
            dgvHastalar.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private void btnSec_Click_1(object sender, EventArgs e)
        {
            SelectCurrentRowAndClose();
        }

        private void dgvHastalar_CellDoubleClick_1(object sender, DataGridViewCellEventArgs e)
        {
            SelectCurrentRowAndClose();
        }

        private void SelectCurrentRowAndClose()
        {
            if (dgvHastalar.CurrentRow == null)
            {
                MessageBox.Show("Lütfen bir hasta seçin.");
                return;
            }

            var dosyaNoObj = dgvHastalar.CurrentRow.Cells["DosyaNo"].Value;
            if (dosyaNoObj == null)
            {
                MessageBox.Show("DosyaNo alınamadı.");
                return;
            }

            SelectedDosyaNo = dosyaNoObj.ToString();
            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void btnKapat_Click_1(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

       
    }
}
    

