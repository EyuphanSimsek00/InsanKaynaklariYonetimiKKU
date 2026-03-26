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

        private void FrmPersonel_Load(object sender, EventArgs e)
        {
            PersonelListele(); // verileri çağıracağımız metodu kullanıyoruz.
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
            PersonelListele(); // Listeyi anında tazele
        }

        private void btnGuncelle_Click(object sender, EventArgs e)
        {
            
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
            PersonelListele();
        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            // Silme işleminde sadece kimlik numarasını (PersonelId) bilmemiz yeterlidir
            SqlCommand komut = new SqlCommand("DELETE FROM personel WHERE PersonelId=@p1", bgl.Baglanti());
            komut.Parameters.AddWithValue("@p1", txtPersonelId.Text);

            komut.ExecuteNonQuery();
            bgl.Baglanti().Close();

            MessageBox.Show("Personel kaydı sistemden silindi.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            PersonelListele();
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
    }
}
