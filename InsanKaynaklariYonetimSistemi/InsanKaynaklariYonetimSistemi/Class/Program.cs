using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace InsanKaynaklariYonetimSistemi
{
    internal static class Program
    {
        /// <summary>
        /// Uygulamanın ana girdi noktası.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            int kullaniciSayisi;
            try
            {
                SqlBaglanti bgl = new SqlBaglanti();
                kullaniciSayisi = (int)new SqlCommand("SELECT COUNT(*) FROM Kullanicilar", bgl.Baglanti()).ExecuteScalar();
                bgl.Baglanti().Close();
            }
            catch (Exception ex) when (ex is SqlException || ex is System.Configuration.ConfigurationErrorsException || ex is ArgumentException || ex is InvalidOperationException)
            {
                // En sık sebep sunucu adının bu bilgisayarda farklı olması; ham hata yerine nereye bakılacağını söylüyorum
                MessageBox.Show(
                    "Veritabanına bağlanılamadı. App.config içindeki IKYonetimi bağlantı bilgisini ve " +
                    "veritabanının veritabani/kurulum.sql ile kurulduğunu kontrol edin.\n\n" + ex.Message,
                    "Bağlantı Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // İlk açılışta yönetici hesabı yoksa önce onu oluşturuyorum; vazgeçilirse uygulama kapanıyor
            if (kullaniciSayisi == 0)
            {
                using (var ilkKullanici = new FrmIlkKullanici())
                {
                    if (ilkKullanici.ShowDialog() != DialogResult.OK) return;
                }
            }

            Application.Run(new FrmLogin());
        }
    }
}
