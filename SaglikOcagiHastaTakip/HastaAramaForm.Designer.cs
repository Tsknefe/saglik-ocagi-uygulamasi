namespace SaglikOcagiHastaTakip
{
    partial class HastaAramaForm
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
            txtKurum = new TextBox();
            btnSorgula = new Button();
            btnSec = new Button();
            btnKapat = new Button();
            dgvHastalar = new DataGridView();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvHastalar).BeginInit();
            SuspendLayout();
            // 
            // txtAd
            // 
            txtAd.Location = new Point(12, 53);
            txtAd.Name = "txtAd";
            txtAd.Size = new Size(449, 27);
            txtAd.TabIndex = 0;
            // 
            // txtSoyad
            // 
            txtSoyad.Location = new Point(12, 118);
            txtSoyad.Name = "txtSoyad";
            txtSoyad.Size = new Size(449, 27);
            txtSoyad.TabIndex = 1;
            // 
            // txtKurum
            // 
            txtKurum.Location = new Point(12, 186);
            txtKurum.Name = "txtKurum";
            txtKurum.Size = new Size(449, 27);
            txtKurum.TabIndex = 2;
            // 
            // btnSorgula
            // 
            btnSorgula.Location = new Point(1035, 94);
            btnSorgula.Name = "btnSorgula";
            btnSorgula.Size = new Size(126, 75);
            btnSorgula.TabIndex = 3;
            btnSorgula.Text = "Sorgula";
            btnSorgula.UseVisualStyleBackColor = true;
            btnSorgula.Click += btnSorgula_Click_1;
            // 
            // btnSec
            // 
            btnSec.Location = new Point(1259, 94);
            btnSec.Name = "btnSec";
            btnSec.Size = new Size(132, 75);
            btnSec.TabIndex = 4;
            btnSec.Text = "Seç";
            btnSec.UseVisualStyleBackColor = true;
            btnSec.Click += btnSec_Click_1;
            // 
            // btnKapat
            // 
            btnKapat.Location = new Point(773, 94);
            btnKapat.Name = "btnKapat";
            btnKapat.Size = new Size(135, 75);
            btnKapat.TabIndex = 5;
            btnKapat.Text = "Kapat";
            btnKapat.UseVisualStyleBackColor = true;
            btnKapat.Click += btnKapat_Click_1;
            // 
            // dgvHastalar
            // 
            dgvHastalar.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvHastalar.Dock = DockStyle.Bottom;
            dgvHastalar.Location = new Point(0, 262);
            dgvHastalar.Name = "dgvHastalar";
            dgvHastalar.RowHeadersWidth = 51;
            dgvHastalar.Size = new Size(1467, 188);
            dgvHastalar.TabIndex = 6;
            dgvHastalar.CellDoubleClick += dgvHastalar_CellDoubleClick_1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(12, 30);
            label1.Name = "label1";
            label1.Size = new Size(28, 20);
            label1.TabIndex = 7;
            label1.Text = "Ad";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(12, 95);
            label2.Name = "label2";
            label2.Size = new Size(50, 20);
            label2.TabIndex = 8;
            label2.Text = "Soyad";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(12, 164);
            label3.Name = "label3";
            label3.Size = new Size(52, 20);
            label3.TabIndex = 9;
            label3.Text = "Kurum";
            // 
            // HastaAramaForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1467, 450);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(dgvHastalar);
            Controls.Add(btnKapat);
            Controls.Add(btnSec);
            Controls.Add(btnSorgula);
            Controls.Add(txtKurum);
            Controls.Add(txtSoyad);
            Controls.Add(txtAd);
            Name = "HastaAramaForm";
            Text = "HastaAramaForm";
            Load += HastaAramaForm_Load_1;
            ((System.ComponentModel.ISupportInitialize)dgvHastalar).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtAd;
        private TextBox txtSoyad;
        private TextBox txtKurum;
        private Button btnSorgula;
        private Button btnSec;
        private Button btnKapat;
        private DataGridView dgvHastalar;
        private Label label1;
        private Label label2;
        private Label label3;
    }
}