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

            // Parola veritabanında özet olarak duruyor; önce kullanıcının kaydını alıp girilen parolayla karşılaştırıyorum
            string kayit;
            try
            {
                SqlCommand komut = new SqlCommand("SELECT SifreHash FROM Kullanicilar WHERE KullaniciAdi=@p1", bgl.Baglanti());
                komut.Parameters.AddWithValue("@p1", txtKullaniciAdi.Text);
                kayit = komut.ExecuteScalar() as string;
            }
            catch (SqlException ex)
            {
                // Eski betikle kurulmuş veritabanında SifreHash sütunu yok; çökmek yerine ne yapılacağını söylüyorum
                MessageBox.Show("Giriş kontrol edilemedi. Veritabanı eski betikle kurulmuş olabilir; veritabani/kurulum.sql ile yeniden kurun.\n\n" + ex.Message, "Veritabanı Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            finally
            {
                bgl.Kapat();
            }

            // Kullanıcı yoksa da parola yanlışsa da aynı mesaj; hangisinin yanlış olduğu belli olmasın
            if (Parola.Dogrula(txtSifre.Text, kayit))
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
        }

        private void FrmLogin_Load(object sender, EventArgs e)
        {

        }
    }
}
