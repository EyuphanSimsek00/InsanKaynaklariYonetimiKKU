using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace InsanKaynaklariYonetimSistemi
{
    public class SqlBaglanti
    {
        // Formlar sorgudan sonra bgl.Baglanti().Close() diyor. Her çağrıda yeni bağlantı açılsaydı
        // bu satır kullanılan bağlantıyı değil yeni açılanı kapatırdı ve asıl bağlantılar açık kalırdı.
        // Bu yüzden her SqlBaglanti nesnesi tek bir bağlantıyı tutuyor; kapalıysa yeniden açıyor.
        private SqlConnection _baglanti;

        public SqlConnection Baglanti()
        {
            if (_baglanti == null)
            {
                // Sunucu adı her bilgisayarda farklı olabildiği için bağlantı bilgisi kodda değil App.config'te
                string baglantiCumlesi = ConfigurationManager.ConnectionStrings["IKYonetimi"].ConnectionString;
                _baglanti = new SqlConnection(baglantiCumlesi);
            }

            if (_baglanti.State != ConnectionState.Open)
            {
                _baglanti.Open();
            }
            return _baglanti;
        }
    }
}
