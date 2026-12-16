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

namespace InsanKaynaklariYonetimSistemi.cs_pages
{
    public partial class FrmOzet : Form
    {
        public FrmOzet()
        {
            InitializeComponent();
            Resize += (s, e) => GrafigiSigdir();
        }

        // Grafik sabit yükseklikteyken küçük ekranlarda formun altından taşıyordu.
        // Kartların altında kalan alanı dolduracak şekilde yüksekliğini her boyut değişiminde yeniden ayarlıyorum.
        private void GrafigiSigdir()
        {
            const int altBosluk = 20;
            int yukseklik = ClientSize.Height - chart1.Top - altBosluk;
            if (yukseklik > 200)
            {
                chart1.Height = yukseklik;
            }
        }
        public void DashboardVerileriniGetir()
        {
            SqlBaglanti bgl = new SqlBaglanti();
            SqlConnection baglanti = bgl.Baglanti(); // Tek bir bağlantı nesnesi üzerinden ilerliyoruz

            try
            {
                // --- 1. KART: TOPLAM PERSONEL (Sisteme kayıtlı herkes) ---
                SqlCommand komut1 = new SqlCommand("SELECT COUNT(*) FROM personel", baglanti);
                lblToplamPersonel.Text = komut1.ExecuteScalar().ToString();

                // --- 2. KART: AKTİF ÇALIŞAN (İşten ayrılmamış, BitisTarihi NULL olanlar) ---
                SqlCommand komut2 = new SqlCommand("SELECT COUNT(*) FROM ozluk WHERE BitisTarihi IS NULL", baglanti);
                lblAktifCalisan.Text = komut2.ExecuteScalar().ToString();

                // --- 3. KART: BUGÜN İZİNLİ OLANLAR (Bugünün tarihi izin aralığına düşenler) ---
                SqlCommand komut3 = new SqlCommand("SELECT COUNT(*) FROM izin WHERE CAST(GETDATE() AS DATE) BETWEEN BaslangicTarihi AND BitisTarihi", baglanti);
                lblIzinliSayisi.Text = komut3.ExecuteScalar().ToString();

                // --- 4. KART: BU AYKİ MAAŞ GİDERİ (Geçerli ay ve yıl) ---
                SqlCommand komut4 = new SqlCommand("SELECT SUM(NetMaas) FROM muhasebe WHERE DonemAy = MONTH(GETDATE()) AND DonemYil = YEAR(GETDATE())", baglanti);
                object toplamMaas = komut4.ExecuteScalar();
                lblAylikGider.Text = (toplamMaas != DBNull.Value) ? Convert.ToDecimal(toplamMaas).ToString("C2") : "0,00 ₺";

                // --- GRAFİK: DEPARTMANLARA (KADROLARA) GÖRE PERSONEL DAĞILIMI ---
                // INNER JOIN kullanarak aktif personellerin hangi birimlerde çalıştığını grupluyoruz.
                SqlCommand komutGrafik = new SqlCommand(@"
            SELECT k.BirimAd, COUNT(o.PersonelId) AS KisiSayisi 
            FROM kadro k 
            INNER JOIN ozluk o ON k.KadroId = o.KadroId 
            WHERE o.BitisTarihi IS NULL 
            GROUP BY k.BirimAd", baglanti);

                SqlDataReader dr = komutGrafik.ExecuteReader();

                chart1.Series[0].Points.Clear(); // Önceki grafiği temizle
                chart1.Series[0].ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Doughnut; // Modern Halka (Doughnut) Grafik tipi

                while (dr.Read())
                {
                    // Grafiğe X ekseni olarak Departman adını, Y ekseni olarak Kişi Sayısını ekliyoruz
                    chart1.Series[0].Points.AddXY(dr["BirimAd"].ToString(), dr["KisiSayisi"].ToString());
                }
                dr.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Dashboard verileri çekilirken bir hata oluştu: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                baglanti.Close(); // İşlem bitince bağlantıyı mutlaka kapatıyoruz
            }
        }
        private void FrmOzet_Load(object sender, EventArgs e)
        {
            GrafigiSigdir();

            // Daha modern ve kurumsal renk kodları (Flat UI Palette)
            panel1.BackColor = Color.FromArgb(52, 152, 219);  // Modern Mavi
            panel2.BackColor = Color.FromArgb(46, 204, 113);  // Zümrüt Yeşili
            panel3.BackColor = Color.FromArgb(241, 196, 15);  // Gün Işığı Sarısı
            panel4.BackColor = Color.FromArgb(231, 76, 60);   // Alizarin Kırmızısı

            chart1.Titles.Clear();
            chart1.Titles.Add("Birimlere Göre Personel Dağılımı");
            chart1.Titles[0].Font = new Font("Segoe UI", 12F, FontStyle.Bold);

            DashboardVerileriniGetir();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            DashboardVerileriniGetir();
        }
    }
}
