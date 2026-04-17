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
        }
        private void DashboardVerileriniGetir()
        {
            SqlBaglanti bgl = new SqlBaglanti();

            // Veritabanı bağlantı sınıfınızı(bgl) kullanarak bağlantıyı açın
            bgl.Baglanti();

            // --- 1. KUTU: TOPLAM PERSONEL SAYISI ---
            SqlCommand komut1 = new SqlCommand("SELECT COUNT(*) FROM personel", bgl.Baglanti());
            lblToplamPersonel.Text = komut1.ExecuteScalar().ToString();

            // --- 2. KUTU: TOPLAM ÖZLÜK/İZİN KAYDI SAYISI ---
            SqlCommand komut2 = new SqlCommand("SELECT COUNT(*) FROM ozluk", bgl.Baglanti());
            lblToplamOzluk.Text = komut2.ExecuteScalar().ToString();

            // --- 3. KUTU: BU AYKİ MAAŞ GİDERİ (MUHASEBE MODÜLÜ) ---
            // Eğer bu ay kimseye maaş girilmediyse null döner, program çökmesin diye kontrol ediyoruz
            SqlCommand komut3 = new SqlCommand("SELECT SUM(NetMaas) FROM muhasebe WHERE DonemAy = MONTH(GETDATE()) AND DonemYil = YEAR(GETDATE())", bgl.Baglanti());
            object toplamMaas = komut3.ExecuteScalar();
            lblAylikGider.Text = (toplamMaas != DBNull.Value) ? Convert.ToDecimal(toplamMaas).ToString("C2") : "0,00 ₺";

            // --- GRAFİK: SİSTEM VERİ YÜKÜ DAĞILIMI (PASTA GRAFİK) ---
            // Departman sütunu olmadığı için, sisteme ne kadar veri girildiğini (Personel/Vardiya/Muhasebe oranını) görselleştiriyoruz.

            SqlCommand komutVardiya = new SqlCommand("SELECT COUNT(*) FROM vardiya", bgl.Baglanti());
            int vardiyaSayisi = (int)komutVardiya.ExecuteScalar();

            SqlCommand komutMuhasebe = new SqlCommand("SELECT COUNT(*) FROM muhasebe", bgl.Baglanti());
            int muhasebeSayisi = (int)komutMuhasebe.ExecuteScalar();

            chart1.Series[0].Points.Clear(); // Önceki grafiği temizle
            chart1.Series[0].Points.AddXY("Personeller", int.Parse(lblToplamPersonel.Text));
            chart1.Series[0].Points.AddXY("Özlük Dosyaları", int.Parse(lblToplamOzluk.Text));
            chart1.Series[0].Points.AddXY("Vardiya Kayıtları", vardiyaSayisi);
            chart1.Series[0].Points.AddXY("Maaş Bordroları", muhasebeSayisi);

            bgl.Baglanti().Close();
        }
        private void FrmOzet_Load(object sender, EventArgs e)
        {
            panel1.BackColor = Color.SteelBlue;
            panel2.BackColor = Color.SeaGreen;
            panel3.BackColor = Color.Tomato;
            DashboardVerileriniGetir();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            DashboardVerileriniGetir();
        }
    }
}
