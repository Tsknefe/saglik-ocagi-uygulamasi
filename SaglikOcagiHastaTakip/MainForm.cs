using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SaglikOcagiHastaTakip
{
    public partial class MainForm : Form
    {
        private readonly string _yetki;

        public MainForm(string yetki)
        {
            InitializeComponent();
            _yetki = yetki;

            referanslarToolStripMenuItem.Visible = (_yetki == "Admin");

        }


        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void sağlıkPersoneliTanıtmaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            new SaglikPersoneliTanitmaForm().ShowDialog();

        }

        private void poliklinikTanıtmaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            new PoliklinikTanitmaForm().ShowDialog();

        }

        private void doktorTanıtmaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            new DoktorTanitmaForm().ShowDialog();

        }

        private void hastaKabulToolStripMenuItem_Click_1(object sender, EventArgs e)
        {
            new HastaIslemleriForm().ShowDialog();

        }

        private void kullanıcıTanıtmaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            new KullaniciTanitmaForm().ShowDialog();

        }

        private void raporlarToolStripMenuItem_Click_1(object sender, EventArgs e)
        {
            new RaporlarForm().ShowDialog();

        }
    }
}
