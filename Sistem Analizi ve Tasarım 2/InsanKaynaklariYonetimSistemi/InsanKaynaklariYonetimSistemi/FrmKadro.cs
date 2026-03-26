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
            // KadroId'ler özel numaralar olduğu için manuel eklenecek şekilde tasarlandı
            SqlCommand komut = new SqlCommand("INSERT INTO kadro (KadroId, BirimAd, UnvanAd) VALUES (@p1, @p2, @p3)", bgl.Baglanti());

            komut.Parameters.AddWithValue("@p1", txtKadroId.Text);
            komut.Parameters.AddWithValue("@p2", txtBirimAd.Text);
            komut.Parameters.AddWithValue("@p3", txtUnvanAd.Text);

            komut.ExecuteNonQuery();
            bgl.Baglanti().Close();

            MessageBox.Show("Yeni kadro/birim başarıyla sisteme eklendi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            KadroListele();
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
            SqlCommand komut = new SqlCommand("DELETE FROM kadro WHERE KadroId=@p1", bgl.Baglanti());
            komut.Parameters.AddWithValue("@p1", txtKadroId.Text);

            komut.ExecuteNonQuery();
            bgl.Baglanti().Close();

            MessageBox.Show("Kadro sistemden silindi.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            KadroListele();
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
