namespace InsanKaynaklariYonetimSistemi
{
    partial class FrmMuhasebe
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
            this.txtMuhasebeId = new System.Windows.Forms.TextBox();
            this.cmbPersonel = new System.Windows.Forms.ComboBox();
            this.label2 = new System.Windows.Forms.Label();
            this.txtNetMaas = new System.Windows.Forms.TextBox();
            this.txtKesinti = new System.Windows.Forms.TextBox();
            this.txtEkOdeme = new System.Windows.Forms.TextBox();
            this.txtBrutMaas = new System.Windows.Forms.TextBox();
            this.txtArama = new System.Windows.Forms.TextBox();
            this.dtpOdemeTarih = new System.Windows.Forms.DateTimePicker();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.cmbDonemAy = new System.Windows.Forms.ComboBox();
            this.cmbDonemYil = new System.Windows.Forms.ComboBox();
            this.label6 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.btnListele = new System.Windows.Forms.Button();
            this.btnEkle = new System.Windows.Forms.Button();
            this.btnSil = new System.Windows.Forms.Button();
            this.btnGuncelle = new System.Windows.Forms.Button();
            this.label9 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();
            // 
            // txtMuhasebeId
            // 
            this.txtMuhasebeId.Location = new System.Drawing.Point(93, 27);
            this.txtMuhasebeId.Name = "txtMuhasebeId";
            this.txtMuhasebeId.Size = new System.Drawing.Size(172, 20);
            this.txtMuhasebeId.TabIndex = 0;
            this.txtMuhasebeId.Visible = false;
            // 
            // cmbPersonel
            // 
            this.cmbPersonel.FormattingEnabled = true;
            this.cmbPersonel.Location = new System.Drawing.Point(93, 263);
            this.cmbPersonel.Name = "cmbPersonel";
            this.cmbPersonel.Size = new System.Drawing.Size(172, 21);
            this.cmbPersonel.TabIndex = 1;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(19, 268);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(48, 13);
            this.label2.TabIndex = 3;
            this.label2.Text = "Personel";
            // 
            // txtNetMaas
            // 
            this.txtNetMaas.Location = new System.Drawing.Point(93, 185);
            this.txtNetMaas.Name = "txtNetMaas";
            this.txtNetMaas.ReadOnly = true;
            this.txtNetMaas.Size = new System.Drawing.Size(172, 20);
            this.txtNetMaas.TabIndex = 4;
            // 
            // txtKesinti
            // 
            this.txtKesinti.Location = new System.Drawing.Point(93, 133);
            this.txtKesinti.Name = "txtKesinti";
            this.txtKesinti.Size = new System.Drawing.Size(172, 20);
            this.txtKesinti.TabIndex = 5;
            this.txtKesinti.TextChanged += new System.EventHandler(this.txtKesinti_TextChanged_1);
            // 
            // txtEkOdeme
            // 
            this.txtEkOdeme.Location = new System.Drawing.Point(95, 159);
            this.txtEkOdeme.Name = "txtEkOdeme";
            this.txtEkOdeme.Size = new System.Drawing.Size(172, 20);
            this.txtEkOdeme.TabIndex = 6;
            this.txtEkOdeme.TextChanged += new System.EventHandler(this.txtEkOdeme_TextChanged_1);
            // 
            // txtBrutMaas
            // 
            this.txtBrutMaas.Location = new System.Drawing.Point(93, 107);
            this.txtBrutMaas.Name = "txtBrutMaas";
            this.txtBrutMaas.Size = new System.Drawing.Size(172, 20);
            this.txtBrutMaas.TabIndex = 7;
            this.txtBrutMaas.TextChanged += new System.EventHandler(this.txtBrutMaas_TextChanged_1);
            // 
            // txtArama
            // 
            this.txtArama.Location = new System.Drawing.Point(93, 237);
            this.txtArama.Name = "txtArama";
            this.txtArama.Size = new System.Drawing.Size(172, 20);
            this.txtArama.TabIndex = 8;
            this.txtArama.TextChanged += new System.EventHandler(this.txtArama_TextChanged);
            // 
            // dtpOdemeTarih
            // 
            this.dtpOdemeTarih.Location = new System.Drawing.Point(95, 211);
            this.dtpOdemeTarih.Name = "dtpOdemeTarih";
            this.dtpOdemeTarih.Size = new System.Drawing.Size(172, 20);
            this.dtpOdemeTarih.TabIndex = 10;
            // 
            // dataGridView1
            // 
            this.dataGridView1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Location = new System.Drawing.Point(287, 53);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.RowHeadersWidth = 51;
            this.dataGridView1.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dataGridView1.Size = new System.Drawing.Size(739, 399);
            this.dataGridView1.TabIndex = 11;
            this.dataGridView1.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellClick);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(21, 110);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(55, 13);
            this.label3.TabIndex = 12;
            this.label3.Text = "Brüt Maaş";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(19, 162);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(57, 13);
            this.label4.TabIndex = 13;
            this.label4.Text = "Ek Ödeme";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(21, 136);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(38, 13);
            this.label5.TabIndex = 14;
            this.label5.Text = "Kesinti";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(21, 188);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(53, 13);
            this.label1.TabIndex = 15;
            this.label1.Text = "Net Maaş";
            // 
            // cmbDonemAy
            // 
            this.cmbDonemAy.FormattingEnabled = true;
            this.cmbDonemAy.Location = new System.Drawing.Point(93, 53);
            this.cmbDonemAy.Name = "cmbDonemAy";
            this.cmbDonemAy.Size = new System.Drawing.Size(172, 21);
            this.cmbDonemAy.TabIndex = 16;
            // 
            // cmbDonemYil
            // 
            this.cmbDonemYil.FormattingEnabled = true;
            this.cmbDonemYil.Location = new System.Drawing.Point(95, 80);
            this.cmbDonemYil.Name = "cmbDonemYil";
            this.cmbDonemYil.Size = new System.Drawing.Size(172, 21);
            this.cmbDonemYil.TabIndex = 17;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(17, 56);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(58, 13);
            this.label6.TabIndex = 18;
            this.label6.Text = "Dönem Ayı";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(17, 83);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(57, 13);
            this.label7.TabIndex = 19;
            this.label7.Text = "Dönem Yılı";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(21, 218);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(70, 13);
            this.label8.TabIndex = 20;
            this.label8.Text = "Ödeme Tarihi";
            // 
            // btnListele
            // 
            this.btnListele.Location = new System.Drawing.Point(158, 346);
            this.btnListele.Name = "btnListele";
            this.btnListele.Size = new System.Drawing.Size(75, 23);
            this.btnListele.TabIndex = 21;
            this.btnListele.Text = "Listele";
            this.btnListele.UseVisualStyleBackColor = true;
            this.btnListele.Click += new System.EventHandler(this.btnListele_Click);
            // 
            // btnEkle
            // 
            this.btnEkle.Location = new System.Drawing.Point(158, 375);
            this.btnEkle.Name = "btnEkle";
            this.btnEkle.Size = new System.Drawing.Size(75, 23);
            this.btnEkle.TabIndex = 22;
            this.btnEkle.Text = "Ekle";
            this.btnEkle.UseVisualStyleBackColor = true;
            this.btnEkle.Click += new System.EventHandler(this.btnEkle_Click);
            // 
            // btnSil
            // 
            this.btnSil.Location = new System.Drawing.Point(78, 346);
            this.btnSil.Name = "btnSil";
            this.btnSil.Size = new System.Drawing.Size(75, 23);
            this.btnSil.TabIndex = 23;
            this.btnSil.Text = "Sil";
            this.btnSil.UseVisualStyleBackColor = true;
            this.btnSil.Click += new System.EventHandler(this.btnSil_Click);
            // 
            // btnGuncelle
            // 
            this.btnGuncelle.Location = new System.Drawing.Point(78, 375);
            this.btnGuncelle.Name = "btnGuncelle";
            this.btnGuncelle.Size = new System.Drawing.Size(75, 23);
            this.btnGuncelle.TabIndex = 24;
            this.btnGuncelle.Text = "Güncelle";
            this.btnGuncelle.UseVisualStyleBackColor = true;
            this.btnGuncelle.Click += new System.EventHandler(this.btnGuncelle_Click);
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(19, 243);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(40, 13);
            this.label9.TabIndex = 25;
            this.label9.Text = "Arama:";
            // 
            // FrmMuhasebe
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1038, 522);
            this.Controls.Add(this.label9);
            this.Controls.Add(this.btnGuncelle);
            this.Controls.Add(this.btnSil);
            this.Controls.Add(this.btnEkle);
            this.Controls.Add(this.btnListele);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.cmbDonemYil);
            this.Controls.Add(this.cmbDonemAy);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.dataGridView1);
            this.Controls.Add(this.dtpOdemeTarih);
            this.Controls.Add(this.txtArama);
            this.Controls.Add(this.txtBrutMaas);
            this.Controls.Add(this.txtEkOdeme);
            this.Controls.Add(this.txtKesinti);
            this.Controls.Add(this.txtNetMaas);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.cmbPersonel);
            this.Controls.Add(this.txtMuhasebeId);
            this.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.Name = "FrmMuhasebe";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Muhasebe İşlemleri";
            this.Load += new System.EventHandler(this.FrmMuhasebe_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox txtMuhasebeId;
        private System.Windows.Forms.ComboBox cmbPersonel;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txtNetMaas;
        private System.Windows.Forms.TextBox txtKesinti;
        private System.Windows.Forms.TextBox txtEkOdeme;
        private System.Windows.Forms.TextBox txtBrutMaas;
        private System.Windows.Forms.TextBox txtArama;
        private System.Windows.Forms.DateTimePicker dtpOdemeTarih;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ComboBox cmbDonemAy;
        private System.Windows.Forms.ComboBox cmbDonemYil;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Button btnListele;
        private System.Windows.Forms.Button btnEkle;
        private System.Windows.Forms.Button btnSil;
        private System.Windows.Forms.Button btnGuncelle;
        private System.Windows.Forms.Label label9;
    }
}