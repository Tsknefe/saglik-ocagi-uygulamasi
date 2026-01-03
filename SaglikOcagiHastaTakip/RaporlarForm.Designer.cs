namespace SaglikOcagiHastaTakip
{
    partial class RaporlarForm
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
            dtBas = new DateTimePicker();
            dtBit = new DateTimePicker();
            rbHepsi = new RadioButton();
            rbAktif = new RadioButton();
            rbTaburcu = new RadioButton();
            cbPoliklinik = new ComboBox();
            txtDoktorKodu = new TextBox();
            btnListele = new Button();
            dgvSevkRapor = new DataGridView();
            lblGenelToplam = new Label();
            dgvDetayIslemler = new DataGridView();
            btnYazdir = new Button();
            btnKapat = new Button();
            lblSevkToplam = new Label();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvSevkRapor).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvDetayIslemler).BeginInit();
            SuspendLayout();
            // 
            // dtBas
            // 
            dtBas.Location = new Point(12, 69);
            dtBas.Name = "dtBas";
            dtBas.Size = new Size(250, 27);
            dtBas.TabIndex = 0;
            // 
            // dtBit
            // 
            dtBit.Location = new Point(375, 69);
            dtBit.Name = "dtBit";
            dtBit.Size = new Size(250, 27);
            dtBit.TabIndex = 1;
            // 
            // rbHepsi
            // 
            rbHepsi.AutoSize = true;
            rbHepsi.Location = new Point(712, 102);
            rbHepsi.Name = "rbHepsi";
            rbHepsi.Size = new Size(68, 24);
            rbHepsi.TabIndex = 2;
            rbHepsi.TabStop = true;
            rbHepsi.Text = "Hepsi";
            rbHepsi.UseVisualStyleBackColor = true;
            // 
            // rbAktif
            // 
            rbAktif.AutoSize = true;
            rbAktif.Location = new Point(712, 42);
            rbAktif.Name = "rbAktif";
            rbAktif.Size = new Size(61, 24);
            rbAktif.TabIndex = 3;
            rbAktif.TabStop = true;
            rbAktif.Text = "Aktif";
            rbAktif.UseVisualStyleBackColor = true;
            // 
            // rbTaburcu
            // 
            rbTaburcu.AutoSize = true;
            rbTaburcu.Location = new Point(712, 72);
            rbTaburcu.Name = "rbTaburcu";
            rbTaburcu.Size = new Size(81, 24);
            rbTaburcu.TabIndex = 4;
            rbTaburcu.TabStop = true;
            rbTaburcu.Text = "Taburcu";
            rbTaburcu.UseVisualStyleBackColor = true;
            // 
            // cbPoliklinik
            // 
            cbPoliklinik.FormattingEnabled = true;
            cbPoliklinik.Location = new Point(887, 68);
            cbPoliklinik.Name = "cbPoliklinik";
            cbPoliklinik.Size = new Size(151, 28);
            cbPoliklinik.TabIndex = 5;
            // 
            // txtDoktorKodu
            // 
            txtDoktorKodu.Location = new Point(1163, 68);
            txtDoktorKodu.Name = "txtDoktorKodu";
            txtDoktorKodu.Size = new Size(249, 27);
            txtDoktorKodu.TabIndex = 6;
            // 
            // btnListele
            // 
            btnListele.Location = new Point(1246, 118);
            btnListele.Name = "btnListele";
            btnListele.Size = new Size(94, 41);
            btnListele.TabIndex = 7;
            btnListele.Text = "Listele";
            btnListele.UseVisualStyleBackColor = true;
            btnListele.Click += btnListele_Click_1;
            // 
            // dgvSevkRapor
            // 
            dgvSevkRapor.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvSevkRapor.Location = new Point(12, 167);
            dgvSevkRapor.Name = "dgvSevkRapor";
            dgvSevkRapor.RowHeadersWidth = 51;
            dgvSevkRapor.Size = new Size(1431, 299);
            dgvSevkRapor.TabIndex = 8;
            dgvSevkRapor.SelectionChanged += dgvSevkRapor_SelectionChanged_1;
            // 
            // lblGenelToplam
            // 
            lblGenelToplam.AutoSize = true;
            lblGenelToplam.Location = new Point(906, 128);
            lblGenelToplam.Name = "lblGenelToplam";
            lblGenelToplam.Size = new Size(101, 20);
            lblGenelToplam.TabIndex = 9;
            lblGenelToplam.Text = "Genel Toplam";
            // 
            // dgvDetayIslemler
            // 
            dgvDetayIslemler.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvDetayIslemler.Location = new Point(12, 472);
            dgvDetayIslemler.Name = "dgvDetayIslemler";
            dgvDetayIslemler.RowHeadersWidth = 51;
            dgvDetayIslemler.Size = new Size(1431, 283);
            dgvDetayIslemler.TabIndex = 10;
            // 
            // btnYazdir
            // 
            btnYazdir.Location = new Point(699, 762);
            btnYazdir.Name = "btnYazdir";
            btnYazdir.Size = new Size(94, 29);
            btnYazdir.TabIndex = 11;
            btnYazdir.Text = "Yazdır";
            btnYazdir.UseVisualStyleBackColor = true;
            btnYazdir.Click += btnYazdir_Click_1;
            // 
            // btnKapat
            // 
            btnKapat.Location = new Point(1349, 758);
            btnKapat.Name = "btnKapat";
            btnKapat.Size = new Size(94, 29);
            btnKapat.TabIndex = 12;
            btnKapat.Text = "Kapat";
            btnKapat.UseVisualStyleBackColor = true;
            // 
            // lblSevkToplam
            // 
            lblSevkToplam.AutoSize = true;
            lblSevkToplam.Location = new Point(1199, 762);
            lblSevkToplam.Name = "lblSevkToplam";
            lblSevkToplam.Size = new Size(93, 20);
            lblSevkToplam.TabIndex = 13;
            lblSevkToplam.Text = "Sevk Toplam";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(12, 46);
            label1.Name = "label1";
            label1.Size = new Size(72, 20);
            label1.TabIndex = 14;
            label1.Text = "Başlangıç";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(375, 46);
            label2.Name = "label2";
            label2.Size = new Size(37, 20);
            label2.TabIndex = 15;
            label2.Text = "Bitiş";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(887, 46);
            label3.Name = "label3";
            label3.Size = new Size(67, 20);
            label3.TabIndex = 16;
            label3.Text = "Poliklinik";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(1163, 44);
            label4.Name = "label4";
            label4.Size = new Size(94, 20);
            label4.TabIndex = 17;
            label4.Text = "Doktor Kodu";
            // 
            // RaporlarForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1455, 799);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(lblSevkToplam);
            Controls.Add(btnKapat);
            Controls.Add(btnYazdir);
            Controls.Add(dgvDetayIslemler);
            Controls.Add(lblGenelToplam);
            Controls.Add(dgvSevkRapor);
            Controls.Add(btnListele);
            Controls.Add(txtDoktorKodu);
            Controls.Add(cbPoliklinik);
            Controls.Add(rbTaburcu);
            Controls.Add(rbAktif);
            Controls.Add(rbHepsi);
            Controls.Add(dtBit);
            Controls.Add(dtBas);
            Name = "RaporlarForm";
            Text = "RaporlarForm";
            Load += RaporlarForm_Load_1;
            ((System.ComponentModel.ISupportInitialize)dgvSevkRapor).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvDetayIslemler).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DateTimePicker dtBas;
        private DateTimePicker dtBit;
        private RadioButton rbHepsi;
        private RadioButton rbAktif;
        private RadioButton rbTaburcu;
        private ComboBox cbPoliklinik;
        private TextBox txtDoktorKodu;
        private Button btnListele;
        private DataGridView dgvSevkRapor;
        private Label lblGenelToplam;
        private DataGridView dgvDetayIslemler;
        private Button btnYazdir;
        private Button btnKapat;
        private Label lblSevkToplam;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
    }
}