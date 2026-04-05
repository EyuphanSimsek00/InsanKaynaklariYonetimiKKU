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
    public partial class FrmOzluk : Form
    {
        public FrmOzluk()
        {
            InitializeComponent();
            ThemeManager.TemaUygula(this);
        }
        SqlBaglanti bgl = new SqlBaglanti();
        public string gelenPersonelId = ""; // Diğer formdan gelecek ID'yi tutacak değişken

        // 1. ÖZLÜK LİSTESİNİ GETİRME
        private void OzlukListele()
        {
            DataTable dt = new DataTable();
            SqlDataAdapter da = new SqlDataAdapter(@"
                SELECT o.OzlukId, (p.Ad + ' ' + p.Soyad) AS Personel, (k.BirimAd + ' - ' + k.UnvanAd) AS Kadro, o.BaslamaTarihi, o.BitisTarihi 
                FROM ozluk o
                INNER JOIN personel p ON o.PersonelId = p.PersonelId
                INNER JOIN kadro k ON o.KadroId = k.KadroId", bgl.Baglanti());
            da.Fill(dt);
            dataGridView1.DataSource = dt;
        }

        // 2. COMBOBOX'LARI DOLDURMA
        private void PersonelGetir()
        {
            SqlDataAdapter da = new SqlDataAdapter("SELECT PersonelId, (Ad + ' ' + Soyad) AS AdSoyad FROM personel", bgl.Baglanti());
            DataTable dt = new DataTable();
            da.Fill(dt);
            cmbPersonel.DisplayMember = "AdSoyad";
            cmbPersonel.ValueMember = "PersonelId";
            cmbPersonel.DataSource = dt;
        }

        private void KadroGetir()
        {
            SqlDataAdapter da = new SqlDataAdapter("SELECT KadroId, (BirimAd + ' - ' + UnvanAd) AS TamKadro FROM kadro", bgl.Baglanti());
            DataTable dt = new DataTable();
            da.Fill(dt);
            cmbKadro.DisplayMember = "TamKadro";
            cmbKadro.ValueMember = "KadroId";
            cmbKadro.DataSource = dt;
        }
        private void FrmOzluk_Load(object sender, EventArgs e)
        {
            PersonelGetir();
            KadroGetir();
            OzlukListele();
            // EĞER BU FORM BAŞKA BİR FORMDAN ÇİFT TIKLANARAK AÇILDIYSA:
            if (gelenPersonelId != "")
            {
                // ComboBox'ı otomatik olarak o kişiye ayarla
                cmbPersonel.SelectedValue = gelenPersonelId;

                // Arama kutusuna (daha önce yaptıysanız) kişinin adını yazarak aşağıdaki tabloyu sadece ona filtrele
                if (txtArama != null) txtArama.Text = cmbPersonel.Text;
            }
        }

        private void btnEkle_Click(object sender, EventArgs e)
        {
            // EĞER ÇIKIŞ TARİHİ CHECKBOX'I İŞARETLİYSE ZAMAN KONTROLÜ YAP
            // (Sizdeki CheckBox'ın adı neyse onu yazın, ben chkCikisTarihi varsaydım)
            if (dtpBitis.Checked == true)
            {
                if (dtpBitis.Value.Date < dtpBaslama.Value.Date)
                {
                    MessageBox.Show("Mantık Hatası: Bitiş tarihi, başlangıç tarihinden önce olamaz!", "Hatalı Tarih", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return; // İşlemi iptal et
                }
            }
            SqlCommand komut = new SqlCommand("INSERT INTO ozluk (PersonelId, KadroId, BaslamaTarihi, BitisTarihi) VALUES (@p1, @p2, @p3, @p4)", bgl.Baglanti());
            komut.Parameters.AddWithValue("@p1", cmbPersonel.SelectedValue);
            komut.Parameters.AddWithValue("@p2", cmbKadro.SelectedValue);
            komut.Parameters.AddWithValue("@p3", dtpBaslama.Value);

            // Eğer Bitiş tarihi kutusu işaretliyse tarihi gönder, işaretli değilse (Hala çalışıyorsa) NULL gönder.
            if (dtpBitis.Checked)
                komut.Parameters.AddWithValue("@p4", dtpBitis.Value);
            else
                komut.Parameters.AddWithValue("@p4", DBNull.Value);

            komut.ExecuteNonQuery();
            bgl.Baglanti().Close();

            MessageBox.Show("Personel kadro ataması yapıldı.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            OzlukListele();
            txtArama.Clear();

        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            int secilen = dataGridView1.SelectedCells[0].RowIndex;
            txtOzlukId.Text = dataGridView1.Rows[secilen].Cells[0].Value.ToString();
            cmbPersonel.Text = dataGridView1.Rows[secilen].Cells[1].Value.ToString();
            cmbKadro.Text = dataGridView1.Rows[secilen].Cells[2].Value.ToString();
            dtpBaslama.Text = dataGridView1.Rows[secilen].Cells[3].Value.ToString();

            // Bitiş tarihi hücresi boş (NULL) değilse tarihi yaz ve tiki at, boşsa tiki kaldır.
            string bitis = dataGridView1.Rows[secilen].Cells[4].Value.ToString();
            if (!string.IsNullOrEmpty(bitis))
            {
                dtpBitis.Value = Convert.ToDateTime(bitis);
                dtpBitis.Checked = true;
            }
            else
            {
                dtpBitis.Checked = false;
            }
        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtOzlukId.Text))
            {
                MessageBox.Show("Lütfen işlem yapmak için aşağıdaki listeden bir kayıt seçiniz!", "Seçim Yapılmadı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            SqlCommand komut = new SqlCommand("DELETE FROM ozluk WHERE OzlukId=@p1", bgl.Baglanti());
            komut.Parameters.AddWithValue("@p1", txtOzlukId.Text);
            komut.ExecuteNonQuery();
            bgl.Baglanti().Close();

            MessageBox.Show("Kadro ataması silindi.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            OzlukListele();
            txtArama.Clear();

        }

        private void btnGuncelle_Click(object sender, EventArgs e)
        {
            // EĞER ÇIKIŞ TARİHİ CHECKBOX'I İŞARETLİYSE ZAMAN KONTROLÜ YAP
            // (Sizdeki CheckBox'ın adı neyse onu yazın, ben chkCikisTarihi varsaydım)
            if (dtpBitis.Checked == true)
            {
                if (dtpBitis.Value.Date < dtpBaslama.Value.Date)
                {
                    MessageBox.Show("Mantık Hatası: Bitiş tarihi, başlangıç tarihinden önce olamaz!", "Hatalı Tarih", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return; // İşlemi iptal et
                }
            }
            if (string.IsNullOrWhiteSpace(txtOzlukId.Text))
            {
                MessageBox.Show("Lütfen işlem yapmak için aşağıdaki listeden bir kayıt seçiniz!", "Seçim Yapılmadı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            SqlCommand komut = new SqlCommand("UPDATE ozluk SET PersonelId=@p1, KadroId=@p2, BaslamaTarihi=@p3, BitisTarihi=@p4 WHERE OzlukId=@p5", bgl.Baglanti());
            komut.Parameters.AddWithValue("@p1", cmbPersonel.SelectedValue);
            komut.Parameters.AddWithValue("@p2", cmbKadro.SelectedValue);
            komut.Parameters.AddWithValue("@p3", dtpBaslama.Value);

            if (dtpBitis.Checked)
                komut.Parameters.AddWithValue("@p4", dtpBitis.Value);
            else
                komut.Parameters.AddWithValue("@p4", DBNull.Value);

            komut.Parameters.AddWithValue("@p5", txtOzlukId.Text);

            komut.ExecuteNonQuery();
            bgl.Baglanti().Close();

            MessageBox.Show("Atama kaydı güncellendi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            OzlukListele();
            txtArama.Clear();
        }

        private void btnListele_Click(object sender, EventArgs e)
        {
            OzlukListele();
        }

        private void txtArama_TextChanged(object sender, EventArgs e)
        {
            // Arama kutusu boşsa tüm listeyi geri getir
            if (string.IsNullOrWhiteSpace(txtArama.Text))
            {
                OzlukListele();
                return;
            }

            DataTable dt = new DataTable();
            // DİKKAT: WHERE kısmında Ad ve Soyadı birleştirip arıyoruz!
            SqlCommand komut = new SqlCommand(@"
            SELECT o.OzlukId, (p.Ad + ' ' + p.Soyad) AS Personel, (k.BirimAd + ' - ' + k.UnvanAd) AS Kadro, o.BaslamaTarihi, o.BitisTarihi 
            FROM ozluk o
            INNER JOIN personel p ON o.PersonelId = p.PersonelId
            INNER JOIN kadro k ON o.KadroId = k.KadroId
            WHERE (p.Ad + ' ' + p.Soyad) LIKE @aranan OR p.TcNo LIKE @aranan", bgl.Baglanti());

            komut.Parameters.AddWithValue("@aranan", "%" + txtArama.Text + "%");

            SqlDataAdapter da = new SqlDataAdapter(komut);
            da.Fill(dt);
            dataGridView1.DataSource = dt;
        }

 
    }
}

