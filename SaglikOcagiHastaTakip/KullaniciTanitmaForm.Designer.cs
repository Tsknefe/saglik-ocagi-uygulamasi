namespace SaglikOcagiHastaTakip
{
    partial class KullaniciTanitmaForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            txtSifre = new TextBox();
            txtKullaniciAdi = new TextBox();
            cbYetki = new ComboBox();
            btnKapat = new Button();
            btnKaydet = new Button();
            btnYeni = new Button();
            btnSil = new Button();
            dgvKullanici = new DataGridView();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvKullanici).BeginInit();
            SuspendLayout();
            // 
            // txtSifre
            // 
            txtSifre.Location = new Point(904, 65);
            txtSifre.Name = "txtSifre";
            txtSifre.Size = new Size(331, 27);
            txtSifre.TabIndex = 0;
            // 
            // txtKullaniciAdi
            // 
            txtKullaniciAdi.Location = new Point(437, 65);
            txtKullaniciAdi.Name = "txtKullaniciAdi";
            txtKullaniciAdi.Size = new Size(346, 27);
            txtKullaniciAdi.TabIndex = 1;
            txtKullaniciAdi.KeyPress += txtKullaniciAdi_KeyPress_1;
            // 
            // cbYetki
            // 
            cbYetki.FormattingEnabled = true;
            cbYetki.Location = new Point(12, 64);
            cbYetki.Name = "cbYetki";
            cbYetki.Size = new Size(282, 28);
            cbYetki.TabIndex = 2;
            // 
            // btnKapat
            // 
            btnKapat.Location = new Point(845, 153);
            btnKapat.Name = "btnKapat";
            btnKapat.Size = new Size(117, 49);
            btnKapat.TabIndex = 3;
            btnKapat.Text = "Kapat";
            btnKapat.UseVisualStyleBackColor = true;
            btnKapat.Click += btnKapat_Click_1;
            // 
            // btnKaydet
            // 
            btnKaydet.Location = new Point(230, 153);
            btnKaydet.Name = "btnKaydet";
            btnKaydet.Size = new Size(115, 49);
            btnKaydet.TabIndex = 4;
            btnKaydet.Text = "Kaydet";
            btnKaydet.UseVisualStyleBackColor = true;
            btnKaydet.Click += btnKaydet_Click_1;
            // 
            // btnYeni
            // 
            btnYeni.Location = new Point(659, 153);
            btnYeni.Name = "btnYeni";
            btnYeni.Size = new Size(103, 49);
            btnYeni.TabIndex = 5;
            btnYeni.Text = "Yeni";
            btnYeni.UseVisualStyleBackColor = true;
            btnYeni.Click += btnYeni_Click_1;
            // 
            // btnSil
            // 
            btnSil.Location = new Point(444, 153);
            btnSil.Name = "btnSil";
            btnSil.Size = new Size(109, 49);
            btnSil.TabIndex = 6;
            btnSil.Text = "Sil";
            btnSil.UseVisualStyleBackColor = true;
            btnSil.Click += btnSil_Click_1;
            // 
            // dgvKullanici
            // 
            dgvKullanici.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvKullanici.Location = new Point(12, 250);
            dgvKullanici.Name = "dgvKullanici";
            dgvKullanici.RowHeadersWidth = 51;
            dgvKullanici.Size = new Size(1240, 188);
            dgvKullanici.TabIndex = 7;
            dgvKullanici.CellClick += dgvKullanici_CellClick_1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(12, 41);
            label1.Name = "label1";
            label1.Size = new Size(40, 20);
            label1.TabIndex = 8;
            label1.Text = "Yetki";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(904, 42);
            label2.Name = "label2";
            label2.Size = new Size(39, 20);
            label2.TabIndex = 9;
            label2.Text = "Şifre";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(437, 42);
            label3.Name = "label3";
            label3.Size = new Size(92, 20);
            label3.TabIndex = 10;
            label3.Text = "Kullanıcı Adı";
            // 
            // KullaniciTanitmaForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1264, 450);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(dgvKullanici);
            Controls.Add(btnSil);
            Controls.Add(btnYeni);
            Controls.Add(btnKaydet);
            Controls.Add(btnKapat);
            Controls.Add(cbYetki);
            Controls.Add(txtKullaniciAdi);
            Controls.Add(txtSifre);
            Name = "KullaniciTanitmaForm";
            Text = "KullaniciTanitmaForm";
            Load += KullaniciTanitmaForm_Load_1;
            ((System.ComponentModel.ISupportInitialize)dgvKullanici).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtSifre;
        private TextBox txtKullaniciAdi;
        private ComboBox cbYetki;
        private Button btnKapat;
        private Button btnKaydet;
        private Button btnYeni;
        private Button btnSil;
        private DataGridView dgvKullanici;
        private Label label1;
        private Label label2;
        private Label label3;
    }
}