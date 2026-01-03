namespace SaglikOcagiHastaTakip
{
    partial class MainForm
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
            menuStrip1 = new MenuStrip();
            hastaKabulToolStripMenuItem = new ToolStripMenuItem();
            raporlarToolStripMenuItem = new ToolStripMenuItem();
            referanslarToolStripMenuItem = new ToolStripMenuItem();
            poliklinikTanıtmaToolStripMenuItem = new ToolStripMenuItem();
            doktorTanıtmaToolStripMenuItem = new ToolStripMenuItem();
            kullanıcıTanıtmaToolStripMenuItem = new ToolStripMenuItem();
            sağlıkPersoneliTanıtmaToolStripMenuItem = new ToolStripMenuItem();
            çıkışToolStripMenuItem = new ToolStripMenuItem();
            label1 = new Label();
            menuStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // menuStrip1
            // 
            menuStrip1.ImageScalingSize = new Size(20, 20);
            menuStrip1.Items.AddRange(new ToolStripItem[] { hastaKabulToolStripMenuItem, raporlarToolStripMenuItem, referanslarToolStripMenuItem, çıkışToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(800, 28);
            menuStrip1.TabIndex = 0;
            menuStrip1.Text = "menuStrip1";
            // 
            // hastaKabulToolStripMenuItem
            // 
            hastaKabulToolStripMenuItem.Name = "hastaKabulToolStripMenuItem";
            hastaKabulToolStripMenuItem.Size = new Size(103, 24);
            hastaKabulToolStripMenuItem.Text = "Hasta Kabul";
            hastaKabulToolStripMenuItem.Click += hastaKabulToolStripMenuItem_Click_1;
            // 
            // raporlarToolStripMenuItem
            // 
            raporlarToolStripMenuItem.Name = "raporlarToolStripMenuItem";
            raporlarToolStripMenuItem.Size = new Size(80, 24);
            raporlarToolStripMenuItem.Text = "Raporlar";
            raporlarToolStripMenuItem.Click += raporlarToolStripMenuItem_Click_1;
            // 
            // referanslarToolStripMenuItem
            // 
            referanslarToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { poliklinikTanıtmaToolStripMenuItem, doktorTanıtmaToolStripMenuItem, kullanıcıTanıtmaToolStripMenuItem, sağlıkPersoneliTanıtmaToolStripMenuItem });
            referanslarToolStripMenuItem.Name = "referanslarToolStripMenuItem";
            referanslarToolStripMenuItem.Size = new Size(97, 24);
            referanslarToolStripMenuItem.Text = "Referanslar";
            // 
            // poliklinikTanıtmaToolStripMenuItem
            // 
            poliklinikTanıtmaToolStripMenuItem.Name = "poliklinikTanıtmaToolStripMenuItem";
            poliklinikTanıtmaToolStripMenuItem.Size = new Size(251, 26);
            poliklinikTanıtmaToolStripMenuItem.Text = "Poliklinik Tanıtma";
            poliklinikTanıtmaToolStripMenuItem.Click += poliklinikTanıtmaToolStripMenuItem_Click;
            // 
            // doktorTanıtmaToolStripMenuItem
            // 
            doktorTanıtmaToolStripMenuItem.Name = "doktorTanıtmaToolStripMenuItem";
            doktorTanıtmaToolStripMenuItem.Size = new Size(251, 26);
            doktorTanıtmaToolStripMenuItem.Text = "Doktor Tanıtma";
            doktorTanıtmaToolStripMenuItem.Click += doktorTanıtmaToolStripMenuItem_Click;
            // 
            // kullanıcıTanıtmaToolStripMenuItem
            // 
            kullanıcıTanıtmaToolStripMenuItem.Name = "kullanıcıTanıtmaToolStripMenuItem";
            kullanıcıTanıtmaToolStripMenuItem.Size = new Size(251, 26);
            kullanıcıTanıtmaToolStripMenuItem.Text = "Kullanıcı Tanıtma";
            kullanıcıTanıtmaToolStripMenuItem.Click += kullanıcıTanıtmaToolStripMenuItem_Click;
            // 
            // sağlıkPersoneliTanıtmaToolStripMenuItem
            // 
            sağlıkPersoneliTanıtmaToolStripMenuItem.Name = "sağlıkPersoneliTanıtmaToolStripMenuItem";
            sağlıkPersoneliTanıtmaToolStripMenuItem.Size = new Size(251, 26);
            sağlıkPersoneliTanıtmaToolStripMenuItem.Text = "Sağlık Personeli Tanıtma";
            sağlıkPersoneliTanıtmaToolStripMenuItem.Click += sağlıkPersoneliTanıtmaToolStripMenuItem_Click;
            // 
            // çıkışToolStripMenuItem
            // 
            çıkışToolStripMenuItem.Name = "çıkışToolStripMenuItem";
            çıkışToolStripMenuItem.Size = new Size(53, 24);
            çıkışToolStripMenuItem.Text = "Çıkış";
            // 
            // label1
            // 
            label1.Font = new Font("Segoe UI", 23F);
            label1.Location = new Point(195, 173);
            label1.Name = "label1";
            label1.Size = new Size(474, 84);
            label1.TabIndex = 1;
            label1.Text = "Menüden işlem seçiniz";
            label1.Click += label1_Click;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(label1);
            Controls.Add(menuStrip1);
            MainMenuStrip = menuStrip1;
            Name = "MainForm";
            Text = "MainForm";
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip menuStrip1;
        private ToolStripMenuItem hastaKabulToolStripMenuItem;
        private ToolStripMenuItem raporlarToolStripMenuItem;
        private ToolStripMenuItem referanslarToolStripMenuItem;
        private ToolStripMenuItem çıkışToolStripMenuItem;
        private ToolStripMenuItem poliklinikTanıtmaToolStripMenuItem;
        private ToolStripMenuItem doktorTanıtmaToolStripMenuItem;
        private ToolStripMenuItem kullanıcıTanıtmaToolStripMenuItem;
        private ToolStripMenuItem sağlıkPersoneliTanıtmaToolStripMenuItem;
        private Label label1;
    }
}