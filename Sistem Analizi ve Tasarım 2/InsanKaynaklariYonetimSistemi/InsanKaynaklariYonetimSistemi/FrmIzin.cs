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
          // INSERT sorgusuna IzinId'yi ve @p5 parametresini ekledik
    SqlCommand komut = new SqlCommand("INSERT INTO izin (IzinId, PersonelId, BaslangicTarihi, BitisTarihi, GunSayisi) VALUES (@p5, @p1, @p2, @p3, @p4)", bgl.Baglanti());

            // Formdaki txtIzinId kutusuna yazdığınız numarayı veritabanına gönderiyoruz
            komut.Parameters.AddWithValue("@p5", txtIzinId.Text);
            komut.Parameters.AddWithValue("@p1", cmbPersonel.SelectedValue);
            komut.Parameters.AddWithValue("@p2", dtpBaslangic.Value);
            komut.Parameters.AddWithValue("@p3", dtpBitis.Value);
            komut.Parameters.AddWithValue("@p4", txtGunSayisi.Text);

            komut.ExecuteNonQuery();
            bgl.Baglanti().Close();

            MessageBox.Show("İzin kaydı başarıyla eklendi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            IzinListele();
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            int secilen = dataGridView1.SelectedCells[0].RowIndex;
            txtIzinId.Text = dataGridView1.Rows[secilen].Cells[0].Value.ToString();
            cmbPersonel.Text = dataGridView1.Rows[secilen].Cells[1].Value.ToString();
            dtpBaslangic.Text = dataGridView1.Rows[secilen].Cells[2].Value.ToString();
            dtpBitis.Text = dataGridView1.Rows[secilen].Cells[3].Value.ToString();
            txtGunSayisi.Text = dataGridView1.Rows[secilen].Cells[4].Value.ToString();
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
            komut.Parameters.AddWithValue("@p2", dtpBaslangic.Value);
            komut.Parameters.AddWithValue("@p3", dtpBitis.Value);
            komut.Parameters.AddWithValue("@p4", txtGunSayisi.Text);
            komut.Parameters.AddWithValue("@p5", txtIzinId.Text);

            komut.ExecuteNonQuery();
            bgl.Baglanti().Close();

            MessageBox.Show("İzin kaydı başarıyla güncellendi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            IzinListele();
        }
    }
}
