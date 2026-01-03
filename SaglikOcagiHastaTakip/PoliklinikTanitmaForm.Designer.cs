namespace SaglikOcagiHastaTakip
{
    partial class PoliklinikTanitmaForm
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
            txtPoliklinikAdi = new TextBox();
            chkGecerliMi = new CheckBox();
            btnKaydet = new Button();
            btnSil = new Button();
            btnYeni = new Button();
            btnKapat = new Button();
            dgvPoliklinik = new DataGridView();
            label1 = new Label();
            label2 = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvPoliklinik).BeginInit();
            SuspendLayout();
            // 
            // txtPoliklinikAdi
            // 
            txtPoliklinikAdi.Location = new Point(12, 30);
            txtPoliklinikAdi.Name = "txtPoliklinikAdi";
            txtPoliklinikAdi.Size = new Size(487, 27);
            txtPoliklinikAdi.TabIndex = 0;
            txtPoliklinikAdi.KeyPress += txtPoliklinikAdi_KeyPress_1;
            // 
            // chkGecerliMi
            // 
            chkGecerliMi.AutoSize = true;
            chkGecerliMi.Location = new Point(12, 127);
            chkGecerliMi.Name = "chkGecerliMi";
            chkGecerliMi.Size = new Size(108, 24);
            chkGecerliMi.TabIndex = 1;
            chkGecerliMi.Text = "Mevcut mu ";
            chkGecerliMi.UseVisualStyleBackColor = true;
            // 
            // btnKaydet
            // 
            btnKaydet.Location = new Point(714, 93);
            btnKaydet.Name = "btnKaydet";
            btnKaydet.Size = new Size(94, 63);
            btnKaydet.TabIndex = 2;
            btnKaydet.Text = "Kaydet";
            btnKaydet.UseVisualStyleBackColor = true;
            btnKaydet.Click += btnKaydet_Click_1;
            // 
            // btnSil
            // 
            btnSil.Location = new Point(924, 93);
            btnSil.Name = "btnSil";
            btnSil.Size = new Size(94, 63);
            btnSil.TabIndex = 3;
            btnSil.Text = "Sil";
            btnSil.UseVisualStyleBackColor = true;
            btnSil.Click += btnSil_Click_1;
            // 
            // btnYeni
            // 
            btnYeni.Location = new Point(1116, 93);
            btnYeni.Name = "btnYeni";
            btnYeni.Size = new Size(94, 63);
            btnYeni.TabIndex = 4;
            btnYeni.Text = "Yeni";
            btnYeni.UseVisualStyleBackColor = true;
            btnYeni.Click += btnYeni_Click_1;
            // 
            // btnKapat
            // 
            btnKapat.Location = new Point(924, 233);
            btnKapat.Name = "btnKapat";
            btnKapat.Size = new Size(94, 79);
            btnKapat.TabIndex = 5;
            btnKapat.Text = "Kapat";
            btnKapat.UseVisualStyleBackColor = true;
            btnKapat.Click += btnKapat_Click_1;
            // 
            // dgvPoliklinik
            // 
            dgvPoliklinik.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvPoliklinik.Location = new Point(12, 461);
            dgvPoliklinik.Name = "dgvPoliklinik";
            dgvPoliklinik.RowHeadersWidth = 51;
            dgvPoliklinik.Size = new Size(1383, 188);
            dgvPoliklinik.TabIndex = 6;
            dgvPoliklinik.CellClick += dgvPoliklinik_CellClick_1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(12, 7);
            label1.Name = "label1";
            label1.Size = new Size(94, 20);
            label1.TabIndex = 7;
            label1.Text = "Poliklinik Adı";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(12, 93);
            label2.Name = "label2";
            label2.Size = new Size(83, 20);
            label2.TabIndex = 8;
            label2.Text = "Geçerli mi?";
            // 
            // PoliklinikTanitmaForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1407, 661);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(dgvPoliklinik);
            Controls.Add(btnKapat);
            Controls.Add(btnYeni);
            Controls.Add(btnSil);
            Controls.Add(btnKaydet);
            Controls.Add(chkGecerliMi);
            Controls.Add(txtPoliklinikAdi);
            Name = "PoliklinikTanitmaForm";
            Text = "PoliklinikTanitimForm";
            Load += PoliklinikTanitmaForm_Load_1;
            ((System.ComponentModel.ISupportInitialize)dgvPoliklinik).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtPoliklinikAdi;
        private CheckBox chkGecerliMi;
        private Button btnKaydet;
        private Button btnSil;
        private Button btnYeni;
        private Button btnKapat;
        private DataGridView dgvPoliklinik;
        private Label label1;
        private Label label2;
    }
}