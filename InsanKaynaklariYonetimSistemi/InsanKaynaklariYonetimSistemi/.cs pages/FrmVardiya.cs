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
    public partial class FrmVardiya : Form
    {
        public FrmVardiya()
        {
            InitializeComponent();
            ThemeManager.TemaUygula(this);
        }
        SqlBaglanti bgl = new SqlBaglanti();

        // 1. VARDİYALARI LİSTELEME
        private void VardiyaListele()
        {
            DataTable dt = new DataTable();
            SqlDataAdapter da = new SqlDataAdapter(@"
                SELECT v.VardiyaId, (p.Ad + ' ' + p.Soyad) AS Personel, v.BaslangicTarihSaat, v.BitisTarihSaat, v.ToplamSaat, v.Aciklama 
                FROM vardiya v
                INNER JOIN personel p ON v.PersonelId = p.PersonelId", bgl.Baglanti());
            da.Fill(dt);
            dataGridView1.DataSource = dt;
        }

        // 2. COMBOBOX'A PERSONELLERİ DOLDURMA
        private void PersonelGetir()
        {
            SqlDataAdapter da = new SqlDataAdapter("SELECT PersonelId, (Ad + ' ' + Soyad) AS AdSoyad FROM personel", bgl.Baglanti());
            DataTable dt = new DataTable();
            da.Fill(dt);
            cmbPersonel.DisplayMember = "AdSoyad";
            cmbPersonel.ValueMember = "PersonelId";
            cmbPersonel.DataSource = dt;
        }

        // BAŞLANGIÇ VE BİTİŞ ARASINDAKİ SAAT FARKINI OTOMATİK HESAPLAYAN METOT
        private void ToplamSaatiHesapla()
        {
            // Bitiş zamanından Başlangıç zamanını çıkartarak 'TimeSpan' (Zaman Aralığı) elde ediyoruz
            TimeSpan fark = dtpBitis.Value - dtpBaslangic.Value;

            // Kullanıcı yanlışlıkla bitişi, başlangıçtan daha eski bir tarih seçerse eksi rakam çıkmasını engelliyoruz
            if (fark.TotalHours <= 0)
            {
                txtToplamSaat.Text = "0";
            }
            else
            {
                // TotalHours bize küsuratlı bir saat verir (Örn: 8.5).
                // Math.Round ile virgülden sonra en fazla 2 hane olacak şekilde yuvarlayıp kutuya yazdırıyoruz.
                txtToplamSaat.Text = Math.Round(fark.TotalHours, 2).ToString();
            }
        }
        private void txtPersonelAra_TextChanged(object sender, EventArgs e)
        {
            // Veritabanından verileri çektiğiniz DataTable'ın adı 'tablo' ise:
            // (Eğer verileri doğrudan DataGridView'e basıyorsanız, Listeleme metodunuzu filtreli çalıştırmalıyız)

            DataTable tablo = new DataTable();
            SqlDataAdapter da = new SqlDataAdapter("SELECT VardiyaId, (Ad + ' ' + Soyad) as Personel, BaslangicTarihiSaat, BitisTarihiSaat, ToplamSaat, Aciklama FROM vardiya INNER JOIN personel ON vardiya.PersonelId = personel.PersonelId WHERE Ad LIKE @p1 OR Soyad LIKE @p1", bgl.Baglanti());
            da.SelectCommand.Parameters.AddWithValue("@p1", "%" + txtPersonelAra.Text + "%");
            da.Fill(tablo);
            dataGridView1.DataSource = tablo;
            bgl.Baglanti().Close();
        }
        public enum VardiyaTipi
        {
            Gündüz_Vardiyası,
            Gece_Vardiyası,
            Akşam_Vardiyası,
            Sabah_Vardiyası
        }

        private void FrmVardiya_Load(object sender, EventArgs e)
        {
            PersonelGetir();
            VardiyaListele();
            cmbVardiyaTipi.DataSource = Enum.GetValues(typeof(VardiyaTipi));
        }

        private void btnListele_Click(object sender, EventArgs e)
        {
            VardiyaListele();
        }

        private void btnEkle_Click(object sender, EventArgs e)
        {
            // --- 1. AŞAMA: GÜVENLİK VE MANTIK KONTROLLERİ ---
            if (dtpBitis.Value <= dtpBaslangic.Value)
            {
                MessageBox.Show("Hata: Mesai bitiş zamanı, başlangıç zamanından sonra olmalıdır!", "Zaman Paradoksu", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (cmbVardiyaTipi.SelectedIndex == -1)
            {
                MessageBox.Show("Lütfen bir vardiya tipi seçiniz!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // TOPLAM SAAT HESAPLAMA
            TimeSpan fark = dtpBitis.Value - dtpBaslangic.Value;
            double toplamSaat = fark.TotalHours;
            txtToplamSaat.Text = toplamSaat.ToString("N2");

            // --- 2. AŞAMA: ÇAKIŞMA KONTROLÜ (SELECT SORGUSU) ---
            // Veritabanına "Bu kişinin bu saatlerde başka kaydı var mı?" diye soruyoruz
            SqlCommand kontrolKomutu = new SqlCommand("SELECT COUNT(*) FROM vardiya WHERE PersonelId=@k1 AND ((@k2 BETWEEN BaslangicTarihSaat AND BitisTarihSaat) OR (@k3 BETWEEN BaslangicTarihSaat AND BitisTarihSaat))", bgl.Baglanti());
            kontrolKomutu.Parameters.AddWithValue("@k1", cmbPersonel.SelectedValue);
            kontrolKomutu.Parameters.AddWithValue("@k2", dtpBaslangic.Value);
            kontrolKomutu.Parameters.AddWithValue("@k3", dtpBitis.Value);

            // Sorunun cevabını (kayıt sayısını) alıyoruz
            int kayitSayisi = (int)kontrolKomutu.ExecuteScalar();
            bgl.Baglanti().Close(); // Okuma bitti, bağlantıyı geçici olarak kapat

            // Eğer içeride 0'dan fazla kayıt varsa, işlemi iptal et
            if (kayitSayisi > 0)
            {
                MessageBox.Show("Bu personel belirtilen saat aralığında zaten başka bir vardiyada görünüyor! Lütfen saatleri veya personeli değiştirin.", "Çakışan Vardiya", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // --- 3. AŞAMA: VERİ TABANINA KAYIT (INSERT SORGUSU) ---
            // Yukarıdaki tüm engelleri aştıysa, artık güvenle kaydedebiliriz
            SqlCommand ekleKomutu = new SqlCommand("INSERT INTO vardiya (PersonelId, BaslangicTarihSaat, BitisTarihSaat, ToplamSaat, Aciklama) VALUES (@p2, @p3, @p4, @p5, @p6)", bgl.Baglanti());

            ekleKomutu.Parameters.AddWithValue("@p2", cmbPersonel.SelectedValue);
            ekleKomutu.Parameters.AddWithValue("@p3", dtpBaslangic.Value);
            ekleKomutu.Parameters.AddWithValue("@p4", dtpBitis.Value);
            ekleKomutu.Parameters.AddWithValue("@p5", Convert.ToDecimal(txtToplamSaat.Text));
            ekleKomutu.Parameters.AddWithValue("@p6", cmbVardiyaTipi.SelectedItem.ToString().Replace("_", " "));

            ekleKomutu.ExecuteNonQuery();
            bgl.Baglanti().Close();

            // --- 4. AŞAMA: KULLANICIYI BİLGİLENDİRME VE TEMİZLİK ---
            MessageBox.Show("Vardiya kaydı başarıyla eklendi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            VardiyaListele(); // Tabloyu yenile
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            // GÜVENLİK DUVARI: Sütun başlıklarına (header) tıklandığında programın çökmesini engeller
            if (e.RowIndex >= 0)
            {
                // Tıklanan satırı güvenli bir şekilde hafızaya alıyoruz
                DataGridViewRow satir = dataGridView1.Rows[e.RowIndex];

                // Standart araçların doldurulması
                txtVardiyaId.Text = satir.Cells[0].Value.ToString();
                cmbPersonel.Text = satir.Cells[1].Value.ToString();
                dtpBaslangic.Text = satir.Cells[2].Value.ToString();
                dtpBitis.Text = satir.Cells[3].Value.ToString();
                txtToplamSaat.Text = satir.Cells[4].Value.ToString();

                // --- ENUM (COMBOBOX) DÖNÜŞÜM İŞLEMİ ---
                // 5. hücreden gelen metni (Örn: "Gündüz Vardiyası") alıyoruz
                string gelenAciklama = satir.Cells[5].Value.ToString();

                // Veritabanındaki boşluğu tekrar alt tireye çeviriyoruz (Örn: "Gündüz_Vardiyası")
                string enumFormati = gelenAciklama.Replace(" ", "_");

                // Metni enum'a dönüştürmeyi deniyoruz
                if (Enum.TryParse(enumFormati, out VardiyaTipi secilenVardiya))
                {
                    // Eşleşme başarılıysa ComboBox'ta o vardiyayı seç
                    cmbVardiyaTipi.SelectedItem = secilenVardiya;
                }
                else
                {
                    // Eşleşmezse (veya veri hatalıysa) ComboBox'ı boş bırak
                    cmbVardiyaTipi.SelectedIndex = -1;
                }
            }
        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            SqlCommand komut = new SqlCommand("DELETE FROM vardiya WHERE VardiyaId=@p1", bgl.Baglanti());
            komut.Parameters.AddWithValue("@p1", txtVardiyaId.Text);

            komut.ExecuteNonQuery();
            bgl.Baglanti().Close();

            MessageBox.Show("Vardiya kaydı sistemden silindi.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            VardiyaListele();
        }

        private void btnGuncelle_Click(object sender, EventArgs e)
        {
            // ZAMAN KONTROLÜ
            if (dtpBitis.Value <= dtpBaslangic.Value)
            {
                MessageBox.Show("Hata: Mesai bitiş zamanı, başlangıç zamanından sonra olmalıdır!", "Zaman Paradoksu", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return; // İşlemi burada durdur, SQL'e gitme
            }

            // TOPLAM SAAT HESAPLAMA (Otomatik)
            TimeSpan fark = dtpBitis.Value - dtpBaslangic.Value;
            double toplamSaat = fark.TotalHours;
            txtToplamSaat.Text = toplamSaat.ToString("N2"); // 8,50 gibi formatlar

            SqlCommand komut = new SqlCommand("UPDATE vardiya SET PersonelId=@p2, BaslangicTarihSaat=@p3, BitisTarihSaat=@p4, ToplamSaat=@p5, Aciklama=@p6 WHERE VardiyaId=@p1", bgl.Baglanti());

            komut.Parameters.AddWithValue("@p1", txtVardiyaId.Text);
            komut.Parameters.AddWithValue("@p2", cmbPersonel.SelectedValue);
            komut.Parameters.AddWithValue("@p3", dtpBaslangic.Value);
            komut.Parameters.AddWithValue("@p4", dtpBitis.Value);
            komut.Parameters.AddWithValue("@p5", Convert.ToDecimal(txtToplamSaat.Text));
            komut.Parameters.AddWithValue("@p6", cmbVardiyaTipi.SelectedItem.ToString().Replace("_", " "));

            komut.ExecuteNonQuery();
            bgl.Baglanti().Close();

            MessageBox.Show("Vardiya kaydı başarıyla güncellendi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            VardiyaListele();
        }

        private void dtpBaslangic_ValueChanged(object sender, EventArgs e)
        {
            ToplamSaatiHesapla();
        }

        private void dtpBitis_ValueChanged(object sender, EventArgs e)
        {
            ToplamSaatiHesapla();

        }

        private void txtPersonelAra_TextChanged_1(object sender, EventArgs e)
        {
            DataTable tablo = new DataTable();

            // DİKKAT: Sorgudaki sütun adları veritabanınızdaki orjinal isimlerle (BaslangicTarihSaat ve BitisTarihSaat) birebir aynı olacak şekilde düzeltildi.
            SqlDataAdapter da = new SqlDataAdapter("SELECT VardiyaId, (Ad + ' ' + Soyad) as Personel, BaslangicTarihSaat, BitisTarihSaat, ToplamSaat, Aciklama FROM vardiya INNER JOIN personel ON vardiya.PersonelId = personel.PersonelId WHERE Ad LIKE @p1 OR Soyad LIKE @p1", bgl.Baglanti());

            da.SelectCommand.Parameters.AddWithValue("@p1", "%" + txtPersonelAra.Text + "%");
            da.Fill(tablo);
            dataGridView1.DataSource = tablo;
            bgl.Baglanti().Close();
        }
    }
}
