namespace SaglikOcagiHastaTakip
{
    partial class HastaIslemleriForm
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
            txtHastaSoyadi = new TextBox();
            txtDosyaNo = new TextBox();
            txtHastaAdi = new TextBox();
            txtIslemAdi = new TextBox();
            txtKayitSaati = new TextBox();
            txtKurumAdi = new TextBox();
            txtSiraNo = new TextBox();
            txtDoktorKodu = new TextBox();
            btnBul = new Button();
            btnKaydetSevk = new Button();
            btnEkle = new Button();
            btnYeni = new Button();
            btnSecSil = new Button();
            btnTaburcu = new Button();
            btnYazdir = new Button();
            btnCikis = new Button();
            dtSevkTarihi = new DateTimePicker();
            cbPoliklinik = new ComboBox();
            numMiktar = new NumericUpDown();
            numBirimFiyat = new NumericUpDown();
            lblToplamTutar = new Label();
            dgvIslemler = new DataGridView();
            groupBox1 = new GroupBox();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            groupBox2 = new GroupBox();
            label8 = new Label();
            label7 = new Label();
            label6 = new Label();
            label5 = new Label();
            groupBox3 = new GroupBox();
            label12 = new Label();
            label11 = new Label();
            label10 = new Label();
            label9 = new Label();
            ((System.ComponentModel.ISupportInitialize)numMiktar).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numBirimFiyat).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvIslemler).BeginInit();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            groupBox3.SuspendLayout();
            SuspendLayout();
            // 
            // txtHastaSoyadi
            // 
            txtHastaSoyadi.Location = new Point(36, 250);
            txtHastaSoyadi.Name = "txtHastaSoyadi";
            txtHastaSoyadi.ReadOnly = true;
            txtHastaSoyadi.Size = new Size(238, 27);
            txtHastaSoyadi.TabIndex = 0;
            // 
            // txtDosyaNo
            // 
            txtDosyaNo.Location = new Point(36, 81);
            txtDosyaNo.Name = "txtDosyaNo";
            txtDosyaNo.Size = new Size(238, 27);
            txtDosyaNo.TabIndex = 1;
            txtDosyaNo.KeyPress += txtDosyaNo_KeyPress_1;
            // 
            // txtHastaAdi
            // 
            txtHastaAdi.Location = new Point(36, 162);
            txtHastaAdi.Name = "txtHastaAdi";
            txtHastaAdi.ReadOnly = true;
            txtHastaAdi.Size = new Size(238, 27);
            txtHastaAdi.TabIndex = 2;
            // 
            // txtIslemAdi
            // 
            txtIslemAdi.Location = new Point(24, 162);
            txtIslemAdi.Name = "txtIslemAdi";
            txtIslemAdi.Size = new Size(265, 27);
            txtIslemAdi.TabIndex = 3;
            // 
            // txtKayitSaati
            // 
            txtKayitSaati.Location = new Point(33, 350);
            txtKayitSaati.Name = "txtKayitSaati";
            txtKayitSaati.ReadOnly = true;
            txtKayitSaati.Size = new Size(221, 27);
            txtKayitSaati.TabIndex = 4;
            // 
            // txtKurumAdi
            // 
            txtKurumAdi.Location = new Point(36, 333);
            txtKurumAdi.Name = "txtKurumAdi";
            txtKurumAdi.ReadOnly = true;
            txtKurumAdi.Size = new Size(238, 27);
            txtKurumAdi.TabIndex = 5;
            // 
            // txtSiraNo
            // 
            txtSiraNo.Location = new Point(33, 250);
            txtSiraNo.Name = "txtSiraNo";
            txtSiraNo.ReadOnly = true;
            txtSiraNo.Size = new Size(221, 27);
            txtSiraNo.TabIndex = 6;
            // 
            // txtDoktorKodu
            // 
            txtDoktorKodu.Location = new Point(24, 228);
            txtDoktorKodu.Name = "txtDoktorKodu";
            txtDoktorKodu.Size = new Size(265, 27);
            txtDoktorKodu.TabIndex = 7;
            txtDoktorKodu.KeyPress += txtDoktorKodu_KeyPress_1;
            // 
            // btnBul
            // 
            btnBul.Location = new Point(329, 186);
            btnBul.Name = "btnBul";
            btnBul.Size = new Size(94, 59);
            btnBul.TabIndex = 8;
            btnBul.Text = "Bul";
            btnBul.UseVisualStyleBackColor = true;
            btnBul.Click += btnBul_Click_1;
            // 
            // btnKaydetSevk
            // 
            btnKaydetSevk.Location = new Point(174, 428);
            btnKaydetSevk.Name = "btnKaydetSevk";
            btnKaydetSevk.Size = new Size(110, 79);
            btnKaydetSevk.TabIndex = 9;
            btnKaydetSevk.Text = "Sevk işleminin kaydedilmesi";
            btnKaydetSevk.UseVisualStyleBackColor = true;
            btnKaydetSevk.Click += btnKaydetSevk_Click_1;
            // 
            // btnEkle
            // 
            btnEkle.Location = new Point(63, 428);
            btnEkle.Name = "btnEkle";
            btnEkle.Size = new Size(94, 55);
            btnEkle.TabIndex = 10;
            btnEkle.Text = "Ekle";
            btnEkle.UseVisualStyleBackColor = true;
            btnEkle.Click += btnEkle_Click_1;
            // 
            // btnYeni
            // 
            btnYeni.Location = new Point(306, 250);
            btnYeni.Name = "btnYeni";
            btnYeni.Size = new Size(110, 66);
            btnYeni.TabIndex = 11;
            btnYeni.Text = "Yeni";
            btnYeni.UseVisualStyleBackColor = true;
            btnYeni.Click += btnYeni_Click_1;
            // 
            // btnSecSil
            // 
            btnSecSil.Location = new Point(299, 428);
            btnSecSil.Name = "btnSecSil";
            btnSecSil.Size = new Size(94, 55);
            btnSecSil.TabIndex = 12;
            btnSecSil.Text = "Seç Ve Sil";
            btnSecSil.UseVisualStyleBackColor = true;
            btnSecSil.Click += btnSecSil_Click_1;
            // 
            // btnTaburcu
            // 
            btnTaburcu.Location = new Point(306, 141);
            btnTaburcu.Name = "btnTaburcu";
            btnTaburcu.Size = new Size(110, 68);
            btnTaburcu.TabIndex = 13;
            btnTaburcu.Text = "Taburcu Et";
            btnTaburcu.UseVisualStyleBackColor = true;
            btnTaburcu.Click += btnTaburcu_Click_1;
            // 
            // btnYazdir
            // 
            btnYazdir.Location = new Point(195, 441);
            btnYazdir.Name = "btnYazdir";
            btnYazdir.Size = new Size(94, 29);
            btnYazdir.TabIndex = 14;
            btnYazdir.Text = "Yazdır";
            btnYazdir.UseVisualStyleBackColor = true;
            btnYazdir.Click += btnYazdir_Click;
            // 
            // btnCikis
            // 
            btnCikis.Location = new Point(306, 360);
            btnCikis.Name = "btnCikis";
            btnCikis.Size = new Size(110, 54);
            btnCikis.TabIndex = 15;
            btnCikis.Text = "Çıkış";
            btnCikis.UseVisualStyleBackColor = true;
            btnCikis.Click += btnCikis_Click_1;
            // 
            // dtSevkTarihi
            // 
            dtSevkTarihi.Location = new Point(33, 77);
            dtSevkTarihi.Name = "dtSevkTarihi";
            dtSevkTarihi.Size = new Size(367, 27);
            dtSevkTarihi.TabIndex = 16;
            // 
            // cbPoliklinik
            // 
            cbPoliklinik.FormattingEnabled = true;
            cbPoliklinik.Location = new Point(33, 160);
            cbPoliklinik.Name = "cbPoliklinik";
            cbPoliklinik.Size = new Size(221, 28);
            cbPoliklinik.TabIndex = 17;
            cbPoliklinik.SelectedIndexChanged += cbPoliklinik_SelectedIndexChanged_1;
            // 
            // numMiktar
            // 
            numMiktar.Location = new Point(24, 304);
            numMiktar.Name = "numMiktar";
            numMiktar.Size = new Size(150, 27);
            numMiktar.TabIndex = 18;
            // 
            // numBirimFiyat
            // 
            numBirimFiyat.Location = new Point(24, 374);
            numBirimFiyat.Name = "numBirimFiyat";
            numBirimFiyat.Size = new Size(150, 27);
            numBirimFiyat.TabIndex = 19;
            // 
            // lblToplamTutar
            // 
            lblToplamTutar.AutoSize = true;
            lblToplamTutar.Location = new Point(24, 67);
            lblToplamTutar.Name = "lblToplamTutar";
            lblToplamTutar.Size = new Size(62, 20);
            lblToplamTutar.TabIndex = 20;
            lblToplamTutar.Text = "Toplam:";
            // 
            // dgvIslemler
            // 
            dgvIslemler.AllowUserToAddRows = false;
            dgvIslemler.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvIslemler.Location = new Point(12, 570);
            dgvIslemler.MultiSelect = false;
            dgvIslemler.Name = "dgvIslemler";
            dgvIslemler.ReadOnly = true;
            dgvIslemler.RowHeadersWidth = 51;
            dgvIslemler.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvIslemler.Size = new Size(1430, 473);
            dgvIslemler.TabIndex = 21;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(label1);
            groupBox1.Controls.Add(btnYazdir);
            groupBox1.Controls.Add(txtDosyaNo);
            groupBox1.Controls.Add(btnBul);
            groupBox1.Controls.Add(txtHastaAdi);
            groupBox1.Controls.Add(txtHastaSoyadi);
            groupBox1.Controls.Add(txtKurumAdi);
            groupBox1.Location = new Point(12, 12);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(492, 552);
            groupBox1.TabIndex = 22;
            groupBox1.TabStop = false;
            groupBox1.Text = "Hasta Bilgisi";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(36, 310);
            label4.Name = "label4";
            label4.Size = new Size(79, 20);
            label4.TabIndex = 13;
            label4.Text = "Kurum Adı";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(36, 227);
            label3.Name = "label3";
            label3.Size = new Size(96, 20);
            label3.TabIndex = 12;
            label3.Text = "Hasta Soyadı";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(36, 139);
            label2.Name = "label2";
            label2.Size = new Size(74, 20);
            label2.TabIndex = 11;
            label2.Text = "Hasta Adı";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(36, 58);
            label1.Name = "label1";
            label1.Size = new Size(74, 20);
            label1.TabIndex = 10;
            label1.Text = "Dosya No";
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(label8);
            groupBox2.Controls.Add(label7);
            groupBox2.Controls.Add(label6);
            groupBox2.Controls.Add(label5);
            groupBox2.Controls.Add(dtSevkTarihi);
            groupBox2.Controls.Add(cbPoliklinik);
            groupBox2.Controls.Add(txtSiraNo);
            groupBox2.Controls.Add(txtKayitSaati);
            groupBox2.Controls.Add(btnKaydetSevk);
            groupBox2.Controls.Add(btnCikis);
            groupBox2.Controls.Add(btnTaburcu);
            groupBox2.Controls.Add(btnYeni);
            groupBox2.Location = new Point(534, 12);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(444, 552);
            groupBox2.TabIndex = 23;
            groupBox2.TabStop = false;
            groupBox2.Text = "Sevk";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(33, 137);
            label8.Name = "label8";
            label8.Size = new Size(84, 20);
            label8.TabIndex = 20;
            label8.Text = "Poliklinikler";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(33, 328);
            label7.Name = "label7";
            label7.RightToLeft = RightToLeft.Yes;
            label7.Size = new Size(79, 20);
            label7.TabIndex = 19;
            label7.Text = "Kayıt Saati";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(33, 225);
            label6.Name = "label6";
            label6.RightToLeft = RightToLeft.Yes;
            label6.Size = new Size(58, 20);
            label6.TabIndex = 18;
            label6.Text = "Sıra No";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(33, 49);
            label5.Name = "label5";
            label5.Size = new Size(78, 20);
            label5.TabIndex = 17;
            label5.Text = "Sevk Tarihi";
            // 
            // groupBox3
            // 
            groupBox3.Controls.Add(label12);
            groupBox3.Controls.Add(label11);
            groupBox3.Controls.Add(label10);
            groupBox3.Controls.Add(label9);
            groupBox3.Controls.Add(btnSecSil);
            groupBox3.Controls.Add(lblToplamTutar);
            groupBox3.Controls.Add(numBirimFiyat);
            groupBox3.Controls.Add(btnEkle);
            groupBox3.Controls.Add(numMiktar);
            groupBox3.Controls.Add(txtIslemAdi);
            groupBox3.Controls.Add(txtDoktorKodu);
            groupBox3.Location = new Point(1007, 12);
            groupBox3.Name = "groupBox3";
            groupBox3.Size = new Size(435, 552);
            groupBox3.TabIndex = 14;
            groupBox3.TabStop = false;
            groupBox3.Text = "İşlemler";
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Location = new Point(24, 351);
            label12.Name = "label12";
            label12.Size = new Size(79, 20);
            label12.TabIndex = 24;
            label12.Text = "Birim Fiyat";
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Location = new Point(24, 279);
            label11.Name = "label11";
            label11.Size = new Size(51, 20);
            label11.TabIndex = 23;
            label11.Text = "Miktar";
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Location = new Point(24, 205);
            label10.Name = "label10";
            label10.Size = new Size(94, 20);
            label10.TabIndex = 22;
            label10.Text = "Doktor Kodu";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(24, 139);
            label9.Name = "label9";
            label9.Size = new Size(71, 20);
            label9.TabIndex = 21;
            label9.Text = "İşlem Adı";
            // 
            // HastaIslemleriForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1503, 1055);
            Controls.Add(groupBox3);
            Controls.Add(dgvIslemler);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Name = "HastaIslemleriForm";
            Text = "HastaIslemleriForm";
            Load += HastaIslemleriForm_Load_1;
            ((System.ComponentModel.ISupportInitialize)numMiktar).EndInit();
            ((System.ComponentModel.ISupportInitialize)numBirimFiyat).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvIslemler).EndInit();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            groupBox3.ResumeLayout(false);
            groupBox3.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private TextBox txtHastaSoyadi;
        private TextBox txtDosyaNo;
        private TextBox txtHastaAdi;
        private TextBox txtIslemAdi;
        private TextBox txtKayitSaati;
        private TextBox txtKurumAdi;
        private TextBox txtSiraNo;
        private TextBox txtDoktorKodu;
        private Button btnBul;
        private Button btnKaydetSevk;
        private Button btnEkle;
        private Button btnYeni;
        private Button btnSecSil;
        private Button btnTaburcu;
        private Button btnYazdir;
        private Button btnCikis;
        private DateTimePicker dtSevkTarihi;
        private ComboBox cbPoliklinik;
        private NumericUpDown numMiktar;
        private NumericUpDown numBirimFiyat;
        private Label lblToplamTutar;
        private DataGridView dgvIslemler;
        private GroupBox groupBox1;
        private Label label4;
        private Label label3;
        private Label label2;
        private Label label1;
        private GroupBox groupBox2;
        private Label label5;
        private Label label7;
        private Label label6;
        private Label label8;
        private GroupBox groupBox3;
        private Label label9;
        private Label label12;
        private Label label11;
        private Label label10;
    }
}