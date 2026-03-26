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
    public partial class FrmLogin : Form
    {
        public FrmLogin()
        {
            InitializeComponent();
            ThemeManager.TemaUygula(this);
        }

        private void btnGiris_Click(object sender, EventArgs e)
        {
            SqlBaglanti bgl = new SqlBaglanti();

            // 1. Parametreli SQL Sorgusu (Güvenlik Önlemi)
            SqlCommand komut = new SqlCommand("SELECT * FROM Kullanicilar WHERE KullaniciAdi=@p1 AND Sifre=@p2", bgl.Baglanti());
            komut.Parameters.AddWithValue("@p1", txtKullaniciAdi.Text);
            komut.Parameters.AddWithValue("@p2", txtSifre.Text);

            // 2. Veri Okuyucu (SqlDataReader)
            SqlDataReader dr = komut.ExecuteReader();

            if (dr.Read()) // 
            {
                // Giriş Başarılı: FrmAnaSayfa'yı aç, bu formu gizle
                FrmAnaSayfa frm = new FrmAnaSayfa();
                frm.Show();
                this.Hide();
            }
            else
            {
                // Giriş Başarısız: Kullanıcıyı uyar
                MessageBox.Show("Hatalı Kullanıcı Adı veya Şifre!", "Güvenlik Uyarısı", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            // 3. Açılan sql bağlantısı kapatılır
            bgl.Baglanti().Close();
        }

        private void FrmLogin_Load(object sender, EventArgs e)
        {

        }
    }
}
