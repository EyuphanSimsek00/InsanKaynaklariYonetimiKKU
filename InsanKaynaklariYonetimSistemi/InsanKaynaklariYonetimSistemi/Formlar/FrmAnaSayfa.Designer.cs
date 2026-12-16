namespace InsanKaynaklariYonetimSistemi
{
    partial class FrmAnaSayfa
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
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.personelToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.kadraoİşlemleriToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.özlükİşlemleriToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.izinİşlemleriToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.vardiyaİşlemleriToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.muhasebeİşlemleriToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.menuStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // menuStrip1
            // 
            this.menuStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.personelToolStripMenuItem,
            this.kadraoİşlemleriToolStripMenuItem,
            this.özlükİşlemleriToolStripMenuItem,
            this.izinİşlemleriToolStripMenuItem,
            this.vardiyaİşlemleriToolStripMenuItem,
            this.muhasebeİşlemleriToolStripMenuItem});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Padding = new System.Windows.Forms.Padding(5, 2, 0, 2);
            this.menuStrip1.Size = new System.Drawing.Size(1729, 28);
            this.menuStrip1.TabIndex = 1;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // personelToolStripMenuItem
            // 
            this.personelToolStripMenuItem.Name = "personelToolStripMenuItem";
            this.personelToolStripMenuItem.Size = new System.Drawing.Size(142, 24);
            this.personelToolStripMenuItem.Text = " Personel İşlemleri";
            this.personelToolStripMenuItem.Click += new System.EventHandler(this.personelToolStripMenuItem_Click);
            // 
            // kadraoİşlemleriToolStripMenuItem
            // 
            this.kadraoİşlemleriToolStripMenuItem.Name = "kadraoİşlemleriToolStripMenuItem";
            this.kadraoİşlemleriToolStripMenuItem.Size = new System.Drawing.Size(123, 24);
            this.kadraoİşlemleriToolStripMenuItem.Text = "Kadro İşlemleri";
            this.kadraoİşlemleriToolStripMenuItem.Click += new System.EventHandler(this.kadraoİşlemleriToolStripMenuItem_Click);
            // 
            // özlükİşlemleriToolStripMenuItem
            // 
            this.özlükİşlemleriToolStripMenuItem.Name = "özlükİşlemleriToolStripMenuItem";
            this.özlükİşlemleriToolStripMenuItem.Size = new System.Drawing.Size(120, 24);
            this.özlükİşlemleriToolStripMenuItem.Text = "Özlük İşlemleri";
            this.özlükİşlemleriToolStripMenuItem.Click += new System.EventHandler(this.özlükİşlemleriToolStripMenuItem_Click);
            // 
            // izinİşlemleriToolStripMenuItem
            // 
            this.izinİşlemleriToolStripMenuItem.Name = "izinİşlemleriToolStripMenuItem";
            this.izinİşlemleriToolStripMenuItem.Size = new System.Drawing.Size(106, 24);
            this.izinİşlemleriToolStripMenuItem.Text = "İzin İşlemleri";
            this.izinİşlemleriToolStripMenuItem.Click += new System.EventHandler(this.izinİşlemleriToolStripMenuItem_Click);
            // 
            // vardiyaİşlemleriToolStripMenuItem
            // 
            this.vardiyaİşlemleriToolStripMenuItem.Name = "vardiyaİşlemleriToolStripMenuItem";
            this.vardiyaİşlemleriToolStripMenuItem.Size = new System.Drawing.Size(132, 24);
            this.vardiyaİşlemleriToolStripMenuItem.Text = "Vardiya İşlemleri";
            this.vardiyaİşlemleriToolStripMenuItem.Click += new System.EventHandler(this.vardiyaİşlemleriToolStripMenuItem_Click);
            // 
            // muhasebeİşlemleriToolStripMenuItem
            // 
            this.muhasebeİşlemleriToolStripMenuItem.Name = "muhasebeİşlemleriToolStripMenuItem";
            this.muhasebeİşlemleriToolStripMenuItem.Size = new System.Drawing.Size(151, 24);
            this.muhasebeİşlemleriToolStripMenuItem.Text = "Muhasebe İşlemleri";
            this.muhasebeİşlemleriToolStripMenuItem.Click += new System.EventHandler(this.muhasebeİşlemleriToolStripMenuItem_Click);
            // 
            // FrmAnaSayfa
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1729, 654);
            this.Controls.Add(this.menuStrip1);
            this.IsMdiContainer = true;
            this.MainMenuStrip = this.menuStrip1;
            this.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.Name = "FrmAnaSayfa";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "İnsan Kaynakları Yönetim Sistemi";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.FrmAnaSayfa_FormClosed);
            this.Load += new System.EventHandler(this.FrmAnaSayfa_Load);
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem personelToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem kadraoİşlemleriToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem özlükİşlemleriToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem izinİşlemleriToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem vardiyaİşlemleriToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem muhasebeİşlemleriToolStripMenuItem;
    }
}