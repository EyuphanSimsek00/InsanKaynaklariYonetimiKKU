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
    public partial class FrmMuhasebe : Form
    {
        public FrmMuhasebe()
        {
            InitializeComponent();
            ThemeManager.TemaUygula(this);
        }
        SqlBaglanti bgl = new SqlBaglanti();

        // Formlar arası geçiş yaparsak (Personel formundan çift tıklamayla gelirsek) ID'yi tutacak değişken
        public string gelenPersonelId = "";

        // 1. OTOMATİK NET MAAŞ HESAPLAMA METODU (Canlı Çalışır)
        private void NetMaasHesapla()
        {
            try
            {
                // Boşlukları veya geçersiz girişleri engellemek için 0 varsayıyoruz
                decimal brut = string.IsNullOrWhiteSpace(txtBrutMaas.Text) ? 0 : Convert.ToDecimal(txtBrutMaas.Text);
                decimal ekOdeme = string.IsNullOrWhiteSpace(txtEkOdeme.Text) ? 0 : Convert.ToDecimal(txtEkOdeme.Text);
                decimal kesinti = string.IsNullOrWhiteSpace(txtKesinti.Text) ? 0 : Convert.ToDecimal(txtKesinti.Text);

                // Matematik Formülü: (Brüt + Ek Ödemeler) - Kesintiler = Net Maaş
                decimal net = (brut + ekOdeme) - kesinti;
                txtNetMaas.Text = net.ToString("0.00"); // Kuruşlu format (Örn: 42000,00)
            }
            catch
            {
                txtNetMaas.Text = "0,00";
            }
        }
        public enum Aylar
        {
            Ocak = 1,
            Şubat = 2,
            Mart = 3,
            Nisan = 4,
            Mayıs = 5,
            Haziran = 6,
            Temmuz = 7,
            Ağustos = 8,
            Eylül = 9,
            Ekim = 10,
            Kasım = 11,
            Aralık = 12
        }
        // KULLANICI KUTULARA RAKAM GİRDİKÇE HESAPLAMAYI TETİKLEYEN OLAYLAR
        private void txtBrutMaas_TextChanged(object sender, EventArgs e) { NetMaasHesapla(); }
        private void txtEkOdeme_TextChanged(object sender, EventArgs e) { NetMaasHesapla(); }
        private void txtKesinti_TextChanged(object sender, EventArgs e) { NetMaasHesapla(); }

        // 2. MUHASEBE KAYITLARINI LİSTELEME
        private void MuhasebeListele()
        {
            DataTable dt = new DataTable();
            // Veritabanınızdaki gerçek sütun sıralamasına tam uyumlu sorgu
            SqlDataAdapter da = new SqlDataAdapter(@"
                SELECT m.MuhasebeId, (p.Ad + ' ' + p.Soyad) AS Personel, m.DonemYil, m.DonemAy, m.BrutMaas, m.Kesinti, m.EkOdeme, m.NetMaas, m.OdemeTarih 
                FROM muhasebe m
                INNER JOIN personel p ON m.PersonelId = p.PersonelId", bgl.Baglanti());
            da.Fill(dt);
            dataGridView1.DataSource = dt;
        }

        // 3. COMBOBOX DOLDURMA (Sadece bir kere çalışır)
        private void PersonelGetir()
        {
            SqlDataAdapter da = new SqlDataAdapter("SELECT PersonelId, (Ad + ' ' + Soyad) AS AdSoyad FROM personel", bgl.Baglanti());
            DataTable dt = new DataTable();
            da.Fill(dt);
            cmbPersonel.DisplayMember = "AdSoyad";
            cmbPersonel.ValueMember = "PersonelId";
            cmbPersonel.DataSource = dt;
        }
        private void FrmMuhasebe_Load(object sender, EventArgs e)
        {
            PersonelGetir();
            MuhasebeListele();


            // --- YENİ EKLENEN KISIM: YIL VE AY KUTULARINI DOLDURMA ---

            // Yılları ekliyoruz
            cmbDonemYil.Items.Clear();
            cmbDonemYil.Items.Add("2024");
            cmbDonemYil.Items.Add("2025");
            cmbDonemYil.Items.Add("2026");
            cmbDonemYil.Items.Add("2027");

            cmbDonemAy.DataSource = Enum.GetValues(typeof(Aylar));
            cmbDonemAy.SelectedIndex = -1; // İlk açılışta boş gelsin
        }

        private void btnListele_Click(object sender, EventArgs e)
        {
            MuhasebeListele();
        }

        private void txtArama_TextChanged(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtArama.Text))
            {
                MuhasebeListele();
                return;
            }

            DataTable dt = new DataTable();
            SqlCommand komut = new SqlCommand(@"
                SELECT m.MuhasebeId, (p.Ad + ' ' + p.Soyad) AS Personel, m.DonemYil, m.DonemAy, m.BrutMaas, m.Kesinti, m.EkOdeme, m.NetMaas, m.OdemeTarih 
                FROM muhasebe m
                INNER JOIN personel p ON m.PersonelId = p.PersonelId
                WHERE (p.Ad + ' ' + p.Soyad) LIKE @aranan", bgl.Baglanti());

            komut.Parameters.AddWithValue("@aranan", "%" + txtArama.Text + "%");
            SqlDataAdapter da = new SqlDataAdapter(komut);
            da.Fill(dt);
            dataGridView1.DataSource = dt;
        }

        private void btnEkle_Click(object sender, EventArgs e)
        {
   
            // --- 0. GÜVENLİK DUVARI: BOŞLUK KONTROLÜ ---
            if (cmbPersonel.SelectedIndex == -1 || cmbDonemYil.SelectedIndex == -1 || cmbDonemAy.SelectedIndex == -1)
            {
                MessageBox.Show("Lütfen Personel, Dönem Yılı ve Dönem Ayı seçimlerini eksiksiz yapınız!", "Eksik Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // --- 1. GÜVENLİK DUVARI: HARF TUZAĞI VE NEGATİF MAAŞ (Test 3 ve Test 4) ---
            decimal brut = 0, kesinti = 0, ekOdeme = 0;

            if (!decimal.TryParse(txtBrutMaas.Text, out brut) ||
                !decimal.TryParse(txtKesinti.Text, out kesinti) ||
                !decimal.TryParse(txtEkOdeme.Text, out ekOdeme))
            {
                MessageBox.Show("Lütfen maaş, kesinti ve ek ödeme alanlarına sadece rakam giriniz!", "Format Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            decimal netMaas = (brut + ekOdeme) - kesinti;

            if (netMaas < 0)
            {
                MessageBox.Show("Bir personelin net maaşı 0'ın altına düşemez! Lütfen kesinti miktarını kontrol ediniz.", "Mantık Hatası", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            // Net maaşı ekrana yazdır (Virgülden sonra 2 hane)
            txtNetMaas.Text = netMaas.ToString("N2");


            // --- 2. GÜVENLİK DUVARI: ÇİFTE MAAŞ SKANDALI (Test 2) ---
            int secilenAyRakami = (int)(Aylar)cmbDonemAy.SelectedItem;

            SqlCommand kontrolKomutu = new SqlCommand("SELECT COUNT(*) FROM muhasebe WHERE PersonelId=@k1 AND DonemYil=@k2 AND DonemAy=@k3", bgl.Baglanti());
            kontrolKomutu.Parameters.AddWithValue("@k1", cmbPersonel.SelectedValue);
            kontrolKomutu.Parameters.AddWithValue("@k2", cmbDonemYil.Text);
            kontrolKomutu.Parameters.AddWithValue("@k3", secilenAyRakami);

            int kayitSayisi = (int)kontrolKomutu.ExecuteScalar();
            bgl.Baglanti().Close();

            if (kayitSayisi > 0)
            {
                MessageBox.Show("Bu personele seçilen Dönem (Yıl/Ay) için zaten maaş tahakkuk ettirilmiş! Aynı aya ikinci bir maaş kaydedilemez.", "Çifte Maaş İhlali", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }


            // --- 3. AŞAMA: VERİTABANINA ASIL KAYIT İŞLEMİ (Eğer yukarıdaki tüm engeller aşılırsa burası çalışır) ---
            SqlCommand komut = new SqlCommand("INSERT INTO muhasebe (PersonelId, DonemYil, DonemAy, BrutMaas, Kesinti, EkOdeme, NetMaas, OdemeTarihi) VALUES (@p2, @p3, @p4, @p5, @p6, @p7, @p8, @p9)", bgl.Baglanti());

            komut.Parameters.AddWithValue("@p2", cmbPersonel.SelectedValue);
            komut.Parameters.AddWithValue("@p3", cmbDonemYil.Text);
            komut.Parameters.AddWithValue("@p4", secilenAyRakami); // Enum'dan aldığımız rakam
            komut.Parameters.AddWithValue("@p5", brut); // TryParse ile yukarıda aldığımız temiz ve güvenli sayılar
            komut.Parameters.AddWithValue("@p6", kesinti);
            komut.Parameters.AddWithValue("@p7", ekOdeme);
            komut.Parameters.AddWithValue("@p8", netMaas); // Otomatik hesaplanan net maaş
            komut.Parameters.AddWithValue("@p9", dtpOdemeTarih.Value.Date);

            komut.ExecuteNonQuery();
            bgl.Baglanti().Close();

            // --- 4. AŞAMA: BİLGİLENDİRME VE TEMİZLİK ---
            MessageBox.Show("Maaş bordrosu başarıyla kaydedildi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);

            // Sizin DataGridView yenileme metodunuzun adı neyse o (Örn: MuhasebeListele();)
            MuhasebeListele();
            txtArama.Clear();
            txtBrutMaas.Clear();
            txtKesinti.Clear();
            txtEkOdeme.Clear();
            txtNetMaas.Clear();
            cmbDonemAy.SelectedIndex = -1;
            cmbDonemYil.SelectedIndex = -1;
            
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            // GÜVENLİK DUVARI: Sütun başlıklarına (header) veya boşluğa tıklanma çökmesini engeller
            if (e.RowIndex >= 0)
            {
                DataGridViewRow satir = dataGridView1.Rows[e.RowIndex];

                txtMuhasebeId.Text = satir.Cells[0].Value.ToString();
                cmbPersonel.Text = satir.Cells[1].Value.ToString();
                cmbDonemYil.Text = satir.Cells[2].Value.ToString();

                // --- AY ENUM (COMBOBOX) DÖNÜŞÜM İŞLEMİ ---
                // Veritabanındaki (3. hücredeki) rakamı alıp güvenli bir şekilde sayıya çeviriyoruz
                if (int.TryParse(satir.Cells[3].Value.ToString(), out int gelenAyRakami))
                {
                    // Eğer rakam başarıyla alındıysa, Enum'a çevirip ComboBox'ta seçtir
                    cmbDonemAy.SelectedItem = (Aylar)gelenAyRakami;
                }
                else
                {
                    cmbDonemAy.SelectedIndex = -1; // Hatalı veriyse boş bırak
                }
                // ------------------------------------------

                txtBrutMaas.Text = satir.Cells[4].Value.ToString();
                txtKesinti.Text = satir.Cells[5].Value.ToString();
                txtEkOdeme.Text = satir.Cells[6].Value.ToString();

                // Net Maaş zaten TextChanged ile anında hesaplanır (Harika bir mimari kararı!)

                dtpOdemeTarih.Text = satir.Cells[8].Value.ToString();
            }
        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            SqlCommand komut = new SqlCommand("DELETE FROM muhasebe WHERE MuhasebeId=@p1", bgl.Baglanti());
            komut.Parameters.AddWithValue("@p1", txtMuhasebeId.Text);

            komut.ExecuteNonQuery();
            bgl.Baglanti().Close();

            MessageBox.Show("Maaş bordrosu sistemden silindi.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            MuhasebeListele();
            txtArama.Clear();
            txtBrutMaas.Clear();
            txtKesinti.Clear();
            txtEkOdeme.Clear();
            txtNetMaas.Clear();
        }

        private void btnGuncelle_Click(object sender, EventArgs e)
        {
            // --- 0.1 GÜVENLİK DUVARI: SEÇİM YAPILDI MI? ---
            // Eğer tablodan bir satır seçilmediyse (ID boşsa) işlem yapma
            if (string.IsNullOrWhiteSpace(txtMuhasebeId.Text))
            {
                MessageBox.Show("Lütfen güncellemek için listeden bir kayıt seçiniz!", "Kayıt Seçilmedi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // --- 0.2 GÜVENLİK DUVARI: BOŞLUK KONTROLÜ ---
            if (cmbPersonel.SelectedIndex == -1 || cmbDonemYil.SelectedIndex == -1 || cmbDonemAy.SelectedIndex == -1)
            {
                MessageBox.Show("Lütfen Personel, Dönem Yılı ve Dönem Ayı seçimlerini eksiksiz yapınız!", "Eksik Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // --- 1. GÜVENLİK DUVARI: HARF TUZAĞI VE NEGATİF MAAŞ ---
            decimal brut = 0, kesinti = 0, ekOdeme = 0;

            if (!decimal.TryParse(txtBrutMaas.Text, out brut) ||
                !decimal.TryParse(txtKesinti.Text, out kesinti) ||
                !decimal.TryParse(txtEkOdeme.Text, out ekOdeme))
            {
                MessageBox.Show("Lütfen maaş, kesinti ve ek ödeme alanlarına sadece rakam giriniz!", "Format Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            decimal netMaas = (brut + ekOdeme) - kesinti;

            if (netMaas < 0)
            {
                MessageBox.Show("Bir personelin net maaşı 0'ın altına düşemez! Lütfen kesinti miktarını kontrol ediniz.", "Mantık Hatası", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            txtNetMaas.Text = netMaas.ToString("N2");

            // --- 2. GÜVENLİK DUVARI: ÇİFTE MAAŞ (KENDİSİ HARİÇ) ---
            int secilenAyRakami = (int)(Aylar)cmbDonemAy.SelectedItem;

            // DİKKAT: "MuhasebeId != @k4" diyerek şu an güncellediğimiz kaydı saymasını engelliyoruz!
            SqlCommand kontrolKomutu = new SqlCommand("SELECT COUNT(*) FROM muhasebe WHERE PersonelId=@k1 AND DonemYil=@k2 AND DonemAy=@k3 AND MuhasebeId != @k4", bgl.Baglanti());
            kontrolKomutu.Parameters.AddWithValue("@k1", cmbPersonel.SelectedValue);
            kontrolKomutu.Parameters.AddWithValue("@k2", cmbDonemYil.Text);
            kontrolKomutu.Parameters.AddWithValue("@k3", secilenAyRakami);
            kontrolKomutu.Parameters.AddWithValue("@k4", txtMuhasebeId.Text); // Güncellenen ID

            int kayitSayisi = (int)kontrolKomutu.ExecuteScalar();
            bgl.Baglanti().Close();

            if (kayitSayisi > 0)
            {
                MessageBox.Show("Bu personelin seçilen Dönem (Yıl/Ay) için zaten BAŞKA bir maaş kaydı bulunuyor. Çifte kayıt oluşturamazsınız!", "Çifte Maaş İhlali", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // --- 3. AŞAMA: VERİTABANINA GÜNCELLEME İŞLEMİ (UPDATE SORGUSU) ---
            SqlCommand komut = new SqlCommand("UPDATE muhasebe SET PersonelId=@p2, DonemYil=@p3, DonemAy=@p4, BrutMaas=@p5, Kesinti=@p6, EkOdeme=@p7, NetMaas=@p8, OdemeTarihi=@p9 WHERE MuhasebeId=@p1", bgl.Baglanti());

            komut.Parameters.AddWithValue("@p1", txtMuhasebeId.Text); // WHERE şartımız
            komut.Parameters.AddWithValue("@p2", cmbPersonel.SelectedValue);
            komut.Parameters.AddWithValue("@p3", cmbDonemYil.Text);
            komut.Parameters.AddWithValue("@p4", secilenAyRakami);
            komut.Parameters.AddWithValue("@p5", brut);
            komut.Parameters.AddWithValue("@p6", kesinti);
            komut.Parameters.AddWithValue("@p7", ekOdeme);
            komut.Parameters.AddWithValue("@p8", netMaas);
            komut.Parameters.AddWithValue("@p9", dtpOdemeTarih.Value.Date);

            komut.ExecuteNonQuery();
            bgl.Baglanti().Close();

            // --- 4. AŞAMA: BİLGİLENDİRME VE TEMİZLİK ---
            MessageBox.Show("Maaş bordrosu başarıyla güncellendi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);

            // Listenizi yenileyin
            MuhasebeListele();
            txtArama.Clear();
            txtBrutMaas.Clear();
            txtKesinti.Clear();
            txtEkOdeme.Clear();
            txtNetMaas.Clear();
            cmbDonemAy.SelectedIndex = -1;
            cmbDonemYil.SelectedIndex = -1;
        }

        private void txtBrutMaas_TextChanged_1(object sender, EventArgs e)
        {
            NetMaasHesapla();
        }

        private void txtEkOdeme_TextChanged_1(object sender, EventArgs e)
        {
            NetMaasHesapla();
        }

        private void txtKesinti_TextChanged_1(object sender, EventArgs e)
        {
            NetMaasHesapla();
        }
    }
}
