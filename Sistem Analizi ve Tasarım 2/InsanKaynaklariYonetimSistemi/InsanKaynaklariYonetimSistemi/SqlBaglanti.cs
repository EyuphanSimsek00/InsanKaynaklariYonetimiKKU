using System.Data.SqlClient;

namespace InsanKaynaklariYonetimSistemi
{
    public class SqlBaglanti
    {
        public SqlConnection Baglanti()
        {
            SqlConnection baglan = new SqlConnection(@"Data Source=.\SQLEXPRESS;Initial Catalog=İnsanKaynaklarıYönetimi;Integrated Security=True");
            baglan.Open();
            return baglan;
        }
    }
}