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
    public partial class FrmIzin : Form
    {
        public FrmIzin()
        {
            InitializeComponent();
            ThemeManager.TemaUygula(this);
        }

        SqlBaglanti bgl = new SqlBaglanti();

        // 1. İZİNLERİ LİSTELEME (INNER JOIN İLE PERSONEL ADINI ÇEKİYORUZ)
        private void IzinListele()
        {
            DataTable dt = new DataTable();
            SqlDataAdapter da = new SqlDataAdapter(@"
                SELECT i.IzinId, (p.Ad + ' ' + p.Soyad) AS Personel, i.BaslangicTarihi, i.BitisTarihi, i.GunSayisi 
                FROM izin i
                INNER JOIN personel p ON i.PersonelId = p.PersonelId", bgl.Baglanti());
            da.Fill(dt);
            dataGridView1.DataSource = dt;
        }
        // OTOMATİK İZİN GÜNÜ HESAPLAMA METODU
        private void IzinGunuHesapla()
        {
            // Bitiş tarihinden, Başlangıç tarihini çıkarıyoruz (Sadece gün kısmını alıyoruz)
            TimeSpan fark = dtpBitisTarihi.Value.Date - dtpBaslangicTarihi.Value.Date;

            int gunSayisi = fark.Days;

            if (gunSayisi < 0)
            {
                // Zaman yolculuğu yapılmışsa (Bitiş, Başlangıçtan önceyse)
                MessageBox.Show("Hata: İzin bitiş tarihi, başlangıç tarihinden önce olamaz!", "Mantık Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtIzinSayisi.Text = "0";
                // Bitiş tarihini otomatik olarak başlangıç tarihiyle eşitleyip hatayı sıfırla
                dtpBitisTarihi.Value = dtpBaslangicTarihi.Value;
            }
            else
            {
                // Her şey normalse, aradaki farkı kutuya yazdır
                // Not: Şirket politikasına göre "+1" eklenebilir (Örn: Aynı gün dönüyorsa 1 gün sayılması için)
                txtIzinSayisi.Text = gunSayisi.ToString();
            }
        }

        // DİKKAT: Başına 'public' yazıyoruz ki diğer formlar bu metoda ulaşabilsin
        public void EkraniTazele()
        {
            PersonelGetir(); // ComboBox'ı SQL'den tekrar güncel haliyle çeker
                             // Sizdeki listeleme metodunun adı neyse onu yazın (Örn: IzinListele veya Listele vs.)
            IzinListele();   // Tabloyu (DataGridView) güncel haliyle tekrar çeker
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
        private void FrmIzin_Load(object sender, EventArgs e)
        {
            PersonelGetir();
            IzinListele();
        }

        private void btnListele_Click(object sender, EventArgs e)
        {
            IzinListele();
        }

        private void btnEkle_Click(object sender, EventArgs e)
        {
            if (txtIzinSayisi.Text == "0" || string.IsNullOrWhiteSpace(txtIzinSayisi.Text))
            {
                MessageBox.Show("Lütfen geçerli bir tarih aralığı seçiniz. 0 günlük izin kaydedilemez.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // DİKKAT: İzinId (@p1) sorgudan tamamen çıkartıldı. SQL kendi numarasını kendi verecek.
            SqlCommand komut = new SqlCommand("INSERT INTO izin (PersonelId, BaslangicTarihi, BitisTarihi, GunSayisi) VALUES (@p2, @p3, @p4, @p5)", bgl.Baglanti());

            komut.Parameters.AddWithValue("@p2", cmbPersonel.SelectedValue);
            komut.Parameters.AddWithValue("@p3", dtpBaslangicTarihi.Value.Date);
            komut.Parameters.AddWithValue("@p4", dtpBitisTarihi.Value.Date);
            komut.Parameters.AddWithValue("@p5", Convert.ToInt32(txtIzinSayisi.Text)); // Hesaplanan gün sayısı otomatik gidiyor

            komut.ExecuteNonQuery();
            bgl.Baglanti().Close();

            MessageBox.Show("İzin başarıyla kaydedildi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            IzinListele();
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            int secilen = dataGridView1.SelectedCells[0].RowIndex;
            txtIzinId.Text = dataGridView1.Rows[secilen].Cells[0].Value.ToString();
            cmbPersonel.Text = dataGridView1.Rows[secilen].Cells[1].Value.ToString();
            dtpBaslangicTarihi.Text = dataGridView1.Rows[secilen].Cells[2].Value.ToString();
            dtpBitisTarihi.Text = dataGridView1.Rows[secilen].Cells[3].Value.ToString();
            txtIzinSayisi.Text = dataGridView1.Rows[secilen].Cells[4].Value.ToString();
        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            SqlCommand komut = new SqlCommand("DELETE FROM izin WHERE IzinId=@p1", bgl.Baglanti());
            komut.Parameters.AddWithValue("@p1", txtIzinId.Text);
            komut.ExecuteNonQuery();
            bgl.Baglanti().Close();

            MessageBox.Show("İzin kaydı sistemden silindi.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            IzinListele();
        }

        private void btnGuncelle_Click(object sender, EventArgs e)
        {
            SqlCommand komut = new SqlCommand("UPDATE izin SET PersonelId=@p1, BaslangicTarihi=@p2, BitisTarihi=@p3, GunSayisi=@p4 WHERE IzinId=@p5", bgl.Baglanti());
            komut.Parameters.AddWithValue("@p1", cmbPersonel.SelectedValue);
            komut.Parameters.AddWithValue("@p2", dtpBaslangicTarihi.Value);
            komut.Parameters.AddWithValue("@p3", dtpBitisTarihi.Value);
            komut.Parameters.AddWithValue("@p4", txtIzinSayisi.Text);
            komut.Parameters.AddWithValue("@p5", txtIzinId.Text);

            komut.ExecuteNonQuery();
            bgl.Baglanti().Close();

            MessageBox.Show("İzin kaydı başarıyla güncellendi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            IzinListele();
        }

        private void dtpBaslangicTarihi_ValueChanged(object sender, EventArgs e)
        {
            IzinGunuHesapla();
        }

        private void dtpBitisTarihi_ValueChanged(object sender, EventArgs e)
        {
            IzinGunuHesapla();

        }
    }
}
