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
    public partial class FrmKadro : Form
    {
        public FrmKadro()
        {
            InitializeComponent();
            ThemeManager.TemaUygula(this);
        }

        SqlBaglanti bgl = new SqlBaglanti();

        // 1. KADROLARI LİSTELEME
        private void KadroListele()
        {
            DataTable dt = new DataTable();
            // Tamamen sizin sütun isimlerinize göre SQL Sorgusu
            SqlDataAdapter da = new SqlDataAdapter("SELECT KadroId, BirimAd, UnvanAd FROM kadro", bgl.Baglanti());
            da.Fill(dt);
            dataGridView1.DataSource = dt;
        }

        private void FrmKadro_Load(object sender, EventArgs e)
        {
            KadroListele();
        }

        private void btnListele_Click(object sender, EventArgs e)
        {
            KadroListele();
        }

        private void btnEkle_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtBirimAd.Text) || string.IsNullOrWhiteSpace(txtUnvanAd.Text))
            {
                MessageBox.Show("Lütfen Birim Adı ve Ünvan alanlarını boş bırakmayınız!", "Eksik Veri", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // TEST 1 ve 2 ÇÖZÜMÜ: KadroId sorgudan çıkarıldı, SQL otomatik verecek.
            SqlCommand komut = new SqlCommand("INSERT INTO kadro (BirimAd, UnvanAd) VALUES (@p2, @p3)", bgl.Baglanti());
            komut.Parameters.AddWithValue("@p2", txtBirimAd.Text);
            komut.Parameters.AddWithValue("@p3", txtUnvanAd.Text);

            komut.ExecuteNonQuery();
            bgl.Baglanti().Close();

            MessageBox.Show("Yeni kadro başarıyla eklendi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            KadroListele(); // Tabloyu yenileme metodunuzun adını yazın

            // Kutuları temizle
            txtBirimAd.Clear();
            txtUnvanAd.Clear();
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            int secilen = dataGridView1.SelectedCells[0].RowIndex;
            txtKadroId.Text = dataGridView1.Rows[secilen].Cells[0].Value.ToString();
            txtBirimAd.Text = dataGridView1.Rows[secilen].Cells[1].Value.ToString();
            txtUnvanAd.Text = dataGridView1.Rows[secilen].Cells[2].Value.ToString();
        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            // Hiçbir şey seçilmemişse silmeyi durdur
            if (string.IsNullOrWhiteSpace(txtKadroId.Text))
            {
                MessageBox.Show("Lütfen silmek istediğiniz kadroyu listeden seçiniz!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                SqlCommand komut = new SqlCommand("DELETE FROM kadro WHERE KadroId=@p1", bgl.Baglanti());
                komut.Parameters.AddWithValue("@p1", txtKadroId.Text);
                komut.ExecuteNonQuery();
                bgl.Baglanti().Close();

                MessageBox.Show("Kadro sistemden silindi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                KadroListele();
            }
            catch (System.Data.SqlClient.SqlException ex)
            {
                // SQL Hata Kodu 547 = Foreign Key (İlişkili Veri) İhlali demektir
                if (ex.Number == 547)
                {
                    MessageBox.Show("Bu kadroyu silemezsiniz! Çünkü bu departmana bağlı çalışan personeller bulunmaktadır. Önce personellerin kadrosunu değiştirmeli veya silmelisiniz.", "İşlem Reddedildi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                else
                {
                    // Beklenmeyen başka bir SQL hatası varsa onu göster
                    MessageBox.Show("Veritabanı işlemi sırasında bir hata oluştu: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            finally
            {
                // Bağlantı açık kaldıysa güvenli şekilde kapat
                if (bgl.Baglanti().State == System.Data.ConnectionState.Open)
                {
                    bgl.Baglanti().Close();
                }
            }
        }

        private void btnGuncelle_Click(object sender, EventArgs e)
        {
            SqlCommand komut = new SqlCommand("UPDATE kadro SET BirimAd=@p2, UnvanAd=@p3 WHERE KadroId=@p1", bgl.Baglanti());

            komut.Parameters.AddWithValue("@p1", txtKadroId.Text);
            komut.Parameters.AddWithValue("@p2", txtBirimAd.Text);
            komut.Parameters.AddWithValue("@p3", txtUnvanAd.Text);

            komut.ExecuteNonQuery();
            bgl.Baglanti().Close();

            MessageBox.Show("Kadro bilgisi başarıyla güncellendi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            KadroListele();
        }
    }
}
