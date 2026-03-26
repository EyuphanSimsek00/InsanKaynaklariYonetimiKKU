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

        private void FrmVardiya_Load(object sender, EventArgs e)
        {
            PersonelGetir();
            VardiyaListele();
        }

        private void btnListele_Click(object sender, EventArgs e)
        {
            VardiyaListele();
        }

        private void btnEkle_Click(object sender, EventArgs e)
        {
            SqlCommand komut = new SqlCommand("INSERT INTO vardiya (VardiyaId, PersonelId, BaslangicTarihSaat, BitisTarihSaat, ToplamSaat, Aciklama) VALUES (@p1, @p2, @p3, @p4, @p5, @p6)", bgl.Baglanti());

            komut.Parameters.AddWithValue("@p1", txtVardiyaId.Text);
            komut.Parameters.AddWithValue("@p2", cmbPersonel.SelectedValue);
            komut.Parameters.AddWithValue("@p3", dtpBaslangic.Value);
            komut.Parameters.AddWithValue("@p4", dtpBitis.Value);
            komut.Parameters.AddWithValue("@p5", Convert.ToDecimal(txtToplamSaat.Text)); // Doğru olan tek @p5
            komut.Parameters.AddWithValue("@p6", txtAciklama.Text); // Eksik olan @p6 parametresi
            komut.ExecuteNonQuery();
            bgl.Baglanti().Close();

            MessageBox.Show("Vardiya kaydı başarıyla eklendi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            VardiyaListele();
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            int secilen = dataGridView1.SelectedCells[0].RowIndex;
            txtVardiyaId.Text = dataGridView1.Rows[secilen].Cells[0].Value.ToString();
            cmbPersonel.Text = dataGridView1.Rows[secilen].Cells[1].Value.ToString();
            dtpBaslangic.Text = dataGridView1.Rows[secilen].Cells[2].Value.ToString();
            dtpBitis.Text = dataGridView1.Rows[secilen].Cells[3].Value.ToString();
            txtToplamSaat.Text = dataGridView1.Rows[secilen].Cells[4].Value.ToString();
            txtAciklama.Text = dataGridView1.Rows[secilen].Cells[5].Value.ToString();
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
            SqlCommand komut = new SqlCommand("UPDATE vardiya SET PersonelId=@p2, BaslangicTarihSaat=@p3, BitisTarihSaat=@p4, ToplamSaat=@p5, Aciklama=@p6 WHERE VardiyaId=@p1", bgl.Baglanti());

            komut.Parameters.AddWithValue("@p1", txtVardiyaId.Text);
            komut.Parameters.AddWithValue("@p2", cmbPersonel.SelectedValue);
            komut.Parameters.AddWithValue("@p3", dtpBaslangic.Value);
            komut.Parameters.AddWithValue("@p4", dtpBitis.Value);
            komut.Parameters.AddWithValue("@p5", Convert.ToDecimal(txtToplamSaat.Text));
            komut.Parameters.AddWithValue("@p6", txtAciklama.Text);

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
    }
}
