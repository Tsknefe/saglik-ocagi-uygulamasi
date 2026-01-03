namespace SaglikOcagiHastaTakip
{
    partial class DoktorTanitmaForm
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
            txtDoktorKodu = new TextBox();
            txtSoyad = new TextBox();
            txtAd = new TextBox();
            btnKaydet = new Button();
            btnSil = new Button();
            btnYeni = new Button();
            btnKapat = new Button();
            dgvDoktor = new DataGridView();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvDoktor).BeginInit();
            SuspendLayout();
            // 
            // txtDoktorKodu
            // 
            txtDoktorKodu.Location = new Point(12, 290);
            txtDoktorKodu.Name = "txtDoktorKodu";
            txtDoktorKodu.Size = new Size(381, 27);
            txtDoktorKodu.TabIndex = 0;
            txtDoktorKodu.KeyPress += txtDoktorKodu_KeyPress_1;
            // 
            // txtSoyad
            // 
            txtSoyad.Location = new Point(12, 161);
            txtSoyad.Name = "txtSoyad";
            txtSoyad.Size = new Size(381, 27);
            txtSoyad.TabIndex = 1;
            // 
            // txtAd
            // 
            txtAd.Location = new Point(12, 50);
            txtAd.Name = "txtAd";
            txtAd.Size = new Size(381, 27);
            txtAd.TabIndex = 2;
            txtAd.TextChanged += txtAd_TextChanged;
            // 
            // btnKaydet
            // 
            btnKaydet.Location = new Point(1107, 64);
            btnKaydet.Name = "btnKaydet";
            btnKaydet.Size = new Size(94, 53);
            btnKaydet.TabIndex = 3;
            btnKaydet.Text = "Kaydet";
            btnKaydet.UseVisualStyleBackColor = true;
            btnKaydet.Click += btnKaydet_Click_1;
            // 
            // btnSil
            // 
            btnSil.Location = new Point(1107, 161);
            btnSil.Name = "btnSil";
            btnSil.Size = new Size(94, 53);
            btnSil.TabIndex = 4;
            btnSil.Text = "Sil";
            btnSil.UseVisualStyleBackColor = true;
            btnSil.Click += btnSil_Click_1;
            // 
            // btnYeni
            // 
            btnYeni.Location = new Point(641, 161);
            btnYeni.Name = "btnYeni";
            btnYeni.Size = new Size(94, 55);
            btnYeni.TabIndex = 5;
            btnYeni.Text = "Yeni";
            btnYeni.UseVisualStyleBackColor = true;
            btnYeni.Click += btnYeni_Click_1;
            // 
            // btnKapat
            // 
            btnKapat.Location = new Point(641, 64);
            btnKapat.Name = "btnKapat";
            btnKapat.Size = new Size(94, 53);
            btnKapat.TabIndex = 6;
            btnKapat.Text = "Kapat";
            btnKapat.UseVisualStyleBackColor = true;
            btnKapat.Click += btnKapat_Click_1;
            // 
            // dgvDoktor
            // 
            dgvDoktor.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvDoktor.Location = new Point(12, 397);
            dgvDoktor.Name = "dgvDoktor";
            dgvDoktor.RowHeadersWidth = 51;
            dgvDoktor.Size = new Size(1414, 188);
            dgvDoktor.TabIndex = 7;
            dgvDoktor.CellClick += dgvDoktor_CellClick_1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(12, 267);
            label1.Name = "label1";
            label1.Size = new Size(94, 20);
            label1.TabIndex = 8;
            label1.Text = "Doktor Kodu";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(12, 27);
            label2.Name = "label2";
            label2.Size = new Size(28, 20);
            label2.TabIndex = 9;
            label2.Text = "Ad";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(12, 138);
            label3.Name = "label3";
            label3.Size = new Size(50, 20);
            label3.TabIndex = 10;
            label3.Text = "Soyad";
            label3.Click += label3_Click;
            // 
            // DoktorTanitmaForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1438, 597);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(dgvDoktor);
            Controls.Add(btnKapat);
            Controls.Add(btnYeni);
            Controls.Add(btnSil);
            Controls.Add(btnKaydet);
            Controls.Add(txtAd);
            Controls.Add(txtSoyad);
            Controls.Add(txtDoktorKodu);
            Name = "DoktorTanitmaForm";
            Text = "DoktorTanitmaForm";
            Load += DoktorTanitmaForm_Load;
            ((System.ComponentModel.ISupportInitialize)dgvDoktor).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtDoktorKodu;
        private TextBox txtSoyad;
        private TextBox txtAd;
        private Button btnKaydet;
        private Button btnSil;
        private Button btnYeni;
        private Button btnKapat;
        private DataGridView dgvDoktor;
        private Label label1;
        private Label label2;
        private Label label3;
    }
}