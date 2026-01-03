namespace SaglikOcagiHastaTakip
{
    partial class SaglikPersoneliTanitmaForm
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
            txtAd = new TextBox();
            txtSoyad = new TextBox();
            txtTelefon = new TextBox();
            txtPersonelKodu = new TextBox();
            txtGorev = new TextBox();
            btnYeni = new Button();
            btnSil = new Button();
            btnKaydet = new Button();
            btnKapat = new Button();
            dgvPersonel = new DataGridView();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvPersonel).BeginInit();
            SuspendLayout();
            // 
            // txtAd
            // 
            txtAd.Location = new Point(12, 48);
            txtAd.Name = "txtAd";
            txtAd.Size = new Size(251, 27);
            txtAd.TabIndex = 0;
            // 
            // txtSoyad
            // 
            txtSoyad.Location = new Point(12, 112);
            txtSoyad.Name = "txtSoyad";
            txtSoyad.Size = new Size(251, 27);
            txtSoyad.TabIndex = 1;
            // 
            // txtTelefon
            // 
            txtTelefon.Location = new Point(422, 50);
            txtTelefon.Name = "txtTelefon";
            txtTelefon.Size = new Size(251, 27);
            txtTelefon.TabIndex = 2;
            // 
            // txtPersonelKodu
            // 
            txtPersonelKodu.Location = new Point(422, 135);
            txtPersonelKodu.Name = "txtPersonelKodu";
            txtPersonelKodu.Size = new Size(251, 27);
            txtPersonelKodu.TabIndex = 3;
            txtPersonelKodu.KeyPress += txtPersonelKodu_KeyPress_1;
            // 
            // txtGorev
            // 
            txtGorev.Location = new Point(12, 183);
            txtGorev.Name = "txtGorev";
            txtGorev.Size = new Size(251, 27);
            txtGorev.TabIndex = 4;
            // 
            // btnYeni
            // 
            btnYeni.Location = new Point(1070, 48);
            btnYeni.Name = "btnYeni";
            btnYeni.Size = new Size(94, 29);
            btnYeni.TabIndex = 5;
            btnYeni.Text = "Yeni";
            btnYeni.UseVisualStyleBackColor = true;
            btnYeni.Click += btnYeni_Click_1;
            // 
            // btnSil
            // 
            btnSil.Location = new Point(915, 48);
            btnSil.Name = "btnSil";
            btnSil.Size = new Size(94, 29);
            btnSil.TabIndex = 6;
            btnSil.Text = "Sil";
            btnSil.UseVisualStyleBackColor = true;
            btnSil.Click += btnSil_Click_1;
            // 
            // btnKaydet
            // 
            btnKaydet.Location = new Point(749, 46);
            btnKaydet.Name = "btnKaydet";
            btnKaydet.Size = new Size(94, 29);
            btnKaydet.TabIndex = 7;
            btnKaydet.Text = "Kaydet";
            btnKaydet.UseVisualStyleBackColor = true;
            btnKaydet.Click += btnKaydet_Click_1;
            // 
            // btnKapat
            // 
            btnKapat.Location = new Point(1225, 48);
            btnKapat.Name = "btnKapat";
            btnKapat.Size = new Size(94, 29);
            btnKapat.TabIndex = 8;
            btnKapat.Text = "Kapat";
            btnKapat.UseVisualStyleBackColor = true;
            btnKapat.Click += btnKapat_Click_1;
            // 
            // dgvPersonel
            // 
            dgvPersonel.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvPersonel.Location = new Point(4, 250);
            dgvPersonel.Name = "dgvPersonel";
            dgvPersonel.RowHeadersWidth = 51;
            dgvPersonel.Size = new Size(1349, 188);
            dgvPersonel.TabIndex = 9;
            dgvPersonel.CellClick += dgvPersonel_CellClick_1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(12, 25);
            label1.Name = "label1";
            label1.Size = new Size(28, 20);
            label1.TabIndex = 10;
            label1.Text = "Ad";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(422, 27);
            label2.Name = "label2";
            label2.Size = new Size(58, 20);
            label2.TabIndex = 11;
            label2.Text = "Telefon";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(12, 89);
            label3.Name = "label3";
            label3.Size = new Size(50, 20);
            label3.TabIndex = 12;
            label3.Text = "Soyad";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(422, 112);
            label4.Name = "label4";
            label4.Size = new Size(103, 20);
            label4.TabIndex = 13;
            label4.Text = "Personel Kodu";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(12, 160);
            label5.Name = "label5";
            label5.Size = new Size(48, 20);
            label5.TabIndex = 14;
            label5.Text = "Gorev";
            // 
            // SaglikPersoneliTanitmaForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1365, 450);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(dgvPersonel);
            Controls.Add(btnKapat);
            Controls.Add(btnKaydet);
            Controls.Add(btnSil);
            Controls.Add(btnYeni);
            Controls.Add(txtGorev);
            Controls.Add(txtPersonelKodu);
            Controls.Add(txtTelefon);
            Controls.Add(txtSoyad);
            Controls.Add(txtAd);
            Name = "SaglikPersoneliTanitmaForm";
            Text = "SaglikPersoneliTanitmaForm";
            Load += SaglikPersoneliTanitmaForm_Load_1;
            ((System.ComponentModel.ISupportInitialize)dgvPersonel).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtAd;
        private TextBox txtSoyad;
        private TextBox txtTelefon;
        private TextBox txtPersonelKodu;
        private TextBox txtGorev;
        private Button btnYeni;
        private Button btnSil;
        private Button btnKaydet;
        private Button btnKapat;
        private DataGridView dgvPersonel;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
    }
}