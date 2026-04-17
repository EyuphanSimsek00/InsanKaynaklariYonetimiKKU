using InsanKaynaklariYonetimSistemi.cs_pages;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace InsanKaynaklariYonetimSistemi
{
    public partial class FrmAnaSayfa : Form
    {
        public FrmAnaSayfa()
        {
            InitializeComponent();
            ThemeManager.TemaUygula(this);
        }
        // Parametre olarak gönderilen formun açık olup olmadığını kontrol eden mimari metot
        private void FormGoster(Form frmChild)
        {
            // Ana formun içindeki açık olan tüm alt formları  tarıyoruz
            foreach (Form acikForm in this.MdiChildren)
            {
                // Eğer tıklanan form zaten açıksa...
                if (acikForm.GetType() == frmChild.GetType())
                {
                    acikForm.Activate(); // Sadece onu en öne getir/odakla
                    return;
                }
            }

            // Eğer döngüden çıkabildiyse demek ki form açık değil, yeni bir tane oluşturup gösteriyoruz
            frmChild.MdiParent = this;
            frmChild.Show();
        }
        private void personelToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormGoster(new FrmPersonel());
        }

        private void kadraoİşlemleriToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormGoster(new FrmKadro());
        }

        private void özlükİşlemleriToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormGoster(new FrmOzluk());
        }

        private void izinİşlemleriToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormGoster(new FrmIzin());
        }

        private void vardiyaİşlemleriToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormGoster(new FrmVardiya());
        }

        private void muhasebeİşlemleriToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormGoster(new FrmMuhasebe());
        }
       
        private void FrmAnaSayfa_Load(object sender, EventArgs e)
        {
            FrmOzet frmDash = new FrmOzet();
            frmDash.MdiParent = this; // "Senin anan benim" diyoruz :)
            frmDash.Show();

        }

        private void FrmAnaSayfa_FormClosed(object sender, FormClosedEventArgs e)
        {
            Application.Exit();
        }
    }
}


