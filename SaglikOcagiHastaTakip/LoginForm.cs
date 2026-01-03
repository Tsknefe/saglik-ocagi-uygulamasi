using Microsoft.Data.SqlClient;
using System.Configuration;

namespace SaglikOcagiHastaTakip
{
    public partial class LoginForm : Form
    {
        private readonly string _cs = ConfigurationManager.ConnectionStrings["Db"].ConnectionString;

        public LoginForm()
        {
            InitializeComponent();
        }

        private void btnGiris_Click_1(object sender, EventArgs e)
        {
            var u = txtKullaniciAdi.Text.Trim();
            var p = txtSifre.Text;

            if (u.Length == 0 || p.Length == 0)
            {
                MessageBox.Show("Kullanıcı adı ve şifre giriniz.");
                return;
            }

            using (var con = new SqlConnection(_cs))
            using (var cmd = new SqlCommand("SELECT Yetki FROM Kullanici WHERE KullaniciAdi=@u AND Sifre=@p", con))
            {
                cmd.Parameters.AddWithValue("@u", u);
                cmd.Parameters.AddWithValue("@p", p);

                con.Open();
                var yetki = cmd.ExecuteScalar() as string;

                if (yetki == null)
                {
                    MessageBox.Show("Yanlış kullanıcı adı ve/veya şifre");
                    return;
                }

                var main = new MainForm(yetki);
                main.Show();
                this.Hide();
            }
        }

        private void btnTemizle_Click_1(object sender, EventArgs e)
        {
            txtKullaniciAdi.Clear();
            txtSifre.Clear();
            txtKullaniciAdi.Focus();
        }

        private void btnCikis_Click_1(object sender, EventArgs e)
        {
            Application.Exit();

        }
    }
}
    

