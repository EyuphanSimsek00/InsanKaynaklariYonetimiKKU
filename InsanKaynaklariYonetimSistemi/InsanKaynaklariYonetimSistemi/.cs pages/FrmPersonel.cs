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
    public partial class FrmPersonel : Form
    {
        public FrmPersonel()
        {
            InitializeComponent();
            ThemeManager.TemaUygula(this);
        }
        // Merkezi veritabanı bağlantı sınıfı
        SqlBaglanti bgl = new SqlBaglanti();

            // metod üzerinden listelemeyi çağırıyoruz
        private void PersonelListele()
        {
            // Verileri Kullanabilmek için SqlDataAdapter ve DataTable kullanıyoruz
            DataTable dt = new DataTable();
            SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM personel", bgl.Baglanti());
            da.Fill(dt);
            dataGridView1.DataSource = dt;
        }
        private void AcikFormlariSenkronizeEt()
        {
            // Programda o an açık olan tüm pencereleri tek tek tarıyoruz
            foreach (Form form in Application.OpenForms)
            {
                // Eğer o an taradığımız form "FrmIzin" ise:
                if (form is FrmIzin frmIzin)
                {
                    // İzin formunun içine Adım 1'de yazdığımız o public metodu uzaktan tetikliyoruz
                    frmIzin.EkraniTazele();
                }

                // --- İleride diğer formlar için de aynı mantığı buraya ekleyebilirsiniz ---
                // if (form is FrmMuhasebe frmMuhasebe)
                // {
                //     frmMuhasebe.EkraniTazele();
                // }
            }
        }
        private void FrmPersonel_Load(object sender, EventArgs e)
        {
            PersonelListele(); // verileri çağıracağımız metodu kullanıyoruz.
        }

        private bool VerilerGecerliMi()
        {
            // 1. BOŞLUK KONTROLÜ (Test 1 Çözümü)
            if (string.IsNullOrWhiteSpace(txtAd.Text) || string.IsNullOrWhiteSpace(txtSoyad.Text) || string.IsNullOrWhiteSpace(txtTcNo.Text))
            {
                MessageBox.Show("Lütfen Ad, Soyad ve TC Kimlik alanlarını boş bırakmayınız!", "Eksik Veri", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            // 2. TC KİMLİK UZUNLUK KONTROLÜ
            if (txtTcNo.Text.Length != 11)
            {
                MessageBox.Show("TC Kimlik numarası tam 11 haneli olmalıdır!", "Hatalı Veri", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            // 3. MÜKERRER TC KONTROLÜ (Test 3 Çözümü)
            SqlCommand komut = new SqlCommand("SELECT COUNT(*) FROM personel WHERE TcNo = @p1", bgl.Baglanti());
            komut.Parameters.AddWithValue("@p1", txtTcNo.Text);
            int kisiSayisi = (int)komut.ExecuteScalar();
            bgl.Baglanti().Close();

            if (kisiSayisi > 0)
            {
                MessageBox.Show("Bu TC Kimlik numarasıyla sisteme zaten kayıtlı bir personel bulunuyor!", "Mükerrer Kayıt", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
            if (!string.IsNullOrWhiteSpace(txtEposta.Text)) // Eğer e-posta kutusu boş değilse kontrol et
            {
                if (!txtEposta.Text.Contains("@") || !txtEposta.Text.Contains("."))
                {
                    MessageBox.Show("Lütfen geçerli bir e-posta adresi giriniz! (Örn: isim@sirket.com)", "Hatalı Format", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return false;
                }
            }
            // Her şey yolundaysa onay ver
            return true;
        }
        private void AraclariTemizle()
        {
            txtPersonelId.Clear();
            txtAd.Clear();
            txtSoyad.Clear();
            txtTcNo.Clear();
            txtEposta.Clear();
            txtTelefon.Clear(); // MaskedTextBox için de çalışır
            dtpDogumTarihi.Value = new DateTime(2000, 1, 1); // Güvenli bir varsayılan tarih
        }
        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            // Tıklanan satırın indeksini alıyoruz
            int secilen = dataGridView1.SelectedCells[0].RowIndex;

            // Hücrelerdeki verileri ilgili araçlara aktarıyoruz
            txtPersonelId.Text = dataGridView1.Rows[secilen].Cells[0].Value.ToString();
            txtAd.Text = dataGridView1.Rows[secilen].Cells[1].Value.ToString();
            txtSoyad.Text = dataGridView1.Rows[secilen].Cells[2].Value.ToString();
            txtTcNo.Text = dataGridView1.Rows[secilen].Cells[3].Value.ToString();
            dtpDogumTarihi.Text = dataGridView1.Rows[secilen].Cells[4].Value.ToString();
            txtEposta.Text = dataGridView1.Rows[secilen].Cells[5].Value.ToString();
            txtTelefon.Text = dataGridView1.Rows[secilen].Cells[6].Value.ToString();
        }

        private void btnEkle_Click(object sender, EventArgs e)
        {
            // GÜVENLİK KAPISI: Eğer veriler geçerli değilse, Ekleme işlemini iptal et (return)
            if (VerilerGecerliMi() == false)
            {
                return;
            }
            // PersonelId'yi de manuel girdiğimizi varsayarak parametreleri ile gönderiyoruz.
            SqlCommand komut = new SqlCommand("INSERT INTO personel (PersonelId, Ad, Soyad, TcNo, DogumTarihi, Eposta, Telefon) VALUES (@p1, @p2, @p3, @p4, @p5, @p6, @p7)", bgl.Baglanti());

            komut.Parameters.AddWithValue("@p1", txtPersonelId.Text);
            komut.Parameters.AddWithValue("@p2", txtAd.Text);
            komut.Parameters.AddWithValue("@p3", txtSoyad.Text);
            komut.Parameters.AddWithValue("@p4", txtTcNo.Text);
            komut.Parameters.AddWithValue("@p5", dtpDogumTarihi.Value); 
            komut.Parameters.AddWithValue("@p6", txtEposta.Text);
            komut.Parameters.AddWithValue("@p7", txtTelefon.Text);

            komut.ExecuteNonQuery(); // Sorguyu çalıştır
            bgl.Baglanti().Close();  // Bağlantıyı kapat

            MessageBox.Show("Yeni personel başarıyla sisteme eklendi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            PersonelListele(); // Tabloyu yeniler (Sizde ismi farklı olabilir)
            AraclariTemizle(); // Kutuları boşaltır
            AcikFormlariSenkronizeEt();     // Formları dinamik olarak günceller.
        }

        private void btnGuncelle_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtPersonelId.Text))
            {
                MessageBox.Show("Lütfen işlem yapmak istediğiniz personeli aşağıdaki listeden seçiniz!", "Seçim Yapılmadı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return; // İşlemi anında durdur
            }

            SqlCommand komut = new SqlCommand("UPDATE personel SET Ad=@p2, Soyad=@p3, TcNo=@p4, DogumTarihi=@p5, Eposta=@p6, Telefon=@p7 WHERE PersonelId=@p1", bgl.Baglanti());

            komut.Parameters.AddWithValue("@p1", txtPersonelId.Text);
            komut.Parameters.AddWithValue("@p2", txtAd.Text);
            komut.Parameters.AddWithValue("@p3", txtSoyad.Text);
            komut.Parameters.AddWithValue("@p4", txtTcNo.Text);
            komut.Parameters.AddWithValue("@p5", dtpDogumTarihi.Value);
            komut.Parameters.AddWithValue("@p6", txtEposta.Text);
            komut.Parameters.AddWithValue("@p7", txtTelefon.Text);

            komut.ExecuteNonQuery();
            bgl.Baglanti().Close();

            MessageBox.Show("Personel bilgileri başarıyla güncellendi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            PersonelListele(); // Tabloyu yeniler (Sizde ismi farklı olabilir)
            AraclariTemizle(); // Kutuları boşaltır
            AcikFormlariSenkronizeEt();     // Formları dinamik olarak günceller.

        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtPersonelId.Text))
            {
                MessageBox.Show("Lütfen işlem yapmak istediğiniz personeli aşağıdaki listeden seçiniz!", "Seçim Yapılmadı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return; // İşlemi anında durdur
            }

            // Silme işleminde sadece kimlik numarasını (PersonelId) bilmemiz yeterlidir
            SqlCommand komut = new SqlCommand("DELETE FROM personel WHERE PersonelId=@p1", bgl.Baglanti());
            komut.Parameters.AddWithValue("@p1", txtPersonelId.Text);

            komut.ExecuteNonQuery();
            bgl.Baglanti().Close();

            MessageBox.Show("Personel kaydı sistemden silindi.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            PersonelListele(); // Tabloyu yeniler (Sizde ismi farklı olabilir)
            AraclariTemizle(); // Kutuları boşaltır
            AcikFormlariSenkronizeEt();     // Formları dinamik olarak günceller.

        }

        private void btnCıkıs_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void dataGridView1_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            // 1. Çift tıklanan satırdaki PersonelId'yi alıyoruz (Sıfırıncı sütun olduğunu varsayıyorum)
            int secilen = dataGridView1.SelectedCells[0].RowIndex;
            string secilenId = dataGridView1.Rows[secilen].Cells[0].Value.ToString();

            // 2. Özlük formundan yeni bir nesne (kopya) üretiyoruz
            FrmOzluk frm = new FrmOzluk();

            // 3. Özlük formundaki o "public" değişkene, yakaladığımız ID'yi gönderiyoruz
            frm.gelenPersonelId = secilenId;

            // 4. Ve Özlük formunu ekranda gösteriyoruz (ShowDialog ile açarsak, işimiz bitene kadar arkadaki forma tıklanmaz, çok daha profesyoneldir)
            frm.ShowDialog();
        }

        private void btnListele_Click(object sender, EventArgs e)
        {
            PersonelListele(); // verileri çağıracağımız metodu kullanıyoruz.
        }
    }
}
