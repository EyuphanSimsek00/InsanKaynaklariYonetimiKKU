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

            // Ayları ekliyoruz (1'den 12'ye kadar döngü ile yazdırıyoruz)
            cmbDonemAy.Items.Clear();
            for (int i = 1; i <= 12; i++)
            {
                cmbDonemAy.Items.Add(i.ToString());
            }
            // ---------------------------------------------------------

            // Eğer FrmPersonel'den çift tıklayarak bu forma geldiysek:
            if (gelenPersonelId != "")
            {
                cmbPersonel.SelectedValue = gelenPersonelId;
                if (txtArama != null) txtArama.Text = cmbPersonel.Text;
            }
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
            // DİKKAT: MuhasebeId ve @p1 sorgudan çıkartıldı. SQL kendi numarasını kendi verecek.
            SqlCommand komut = new SqlCommand("INSERT INTO muhasebe (PersonelId, DonemYil, DonemAy, BrutMaas, Kesinti, EkOdeme, NetMaas, OdemeTarih) VALUES (@p2, @p3, @p4, @p5, @p6, @p7, @p8, @p9)", bgl.Baglanti());

            // @p1 satırını sildik, doğrudan @p2'den (Personel'den) başlıyoruz
            komut.Parameters.AddWithValue("@p2", cmbPersonel.SelectedValue);
            komut.Parameters.AddWithValue("@p3", cmbDonemYil.Text);
            komut.Parameters.AddWithValue("@p4", cmbDonemAy.Text);
            komut.Parameters.AddWithValue("@p5", Convert.ToDecimal(txtBrutMaas.Text));
            komut.Parameters.AddWithValue("@p6", Convert.ToDecimal(txtKesinti.Text));
            komut.Parameters.AddWithValue("@p7", Convert.ToDecimal(txtEkOdeme.Text));
            komut.Parameters.AddWithValue("@p8", Convert.ToDecimal(txtNetMaas.Text));
            komut.Parameters.AddWithValue("@p9", dtpOdemeTarih.Value);

            komut.ExecuteNonQuery();
            bgl.Baglanti().Close();

            MessageBox.Show("Maaş bordrosu başarıyla sisteme işlendi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            MuhasebeListele();
            txtArama.Clear();
            txtBrutMaas.Clear();
            txtKesinti.Clear();
            txtEkOdeme.Clear();
            txtNetMaas.Clear();
            
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            int secilen = dataGridView1.SelectedCells[0].RowIndex;
            txtMuhasebeId.Text = dataGridView1.Rows[secilen].Cells[0].Value.ToString();
            cmbPersonel.Text = dataGridView1.Rows[secilen].Cells[1].Value.ToString();
            cmbDonemYil.Text = dataGridView1.Rows[secilen].Cells[2].Value.ToString();
            cmbDonemAy.Text = dataGridView1.Rows[secilen].Cells[3].Value.ToString();
            txtBrutMaas.Text = dataGridView1.Rows[secilen].Cells[4].Value.ToString();
            txtKesinti.Text = dataGridView1.Rows[secilen].Cells[5].Value.ToString();
            txtEkOdeme.Text = dataGridView1.Rows[secilen].Cells[6].Value.ToString();
            // Net Maaş zaten TextChanged ile anında hesaplanır
            dtpOdemeTarih.Text = dataGridView1.Rows[secilen].Cells[8].Value.ToString();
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
            SqlCommand komut = new SqlCommand("UPDATE muhasebe SET PersonelId=@p2, DonemYil=@p3, DonemAy=@p4, BrutMaas=@p5, Kesinti=@p6, EkOdeme=@p7, NetMaas=@p8, OdemeTarih=@p9 WHERE MuhasebeId=@p1", bgl.Baglanti());

            komut.Parameters.AddWithValue("@p1", txtMuhasebeId.Text);
            komut.Parameters.AddWithValue("@p2", cmbPersonel.SelectedValue);
            komut.Parameters.AddWithValue("@p3", cmbDonemYil.Text);
            komut.Parameters.AddWithValue("@p4", cmbDonemAy.Text);
            komut.Parameters.AddWithValue("@p5", Convert.ToDecimal(txtBrutMaas.Text));
            komut.Parameters.AddWithValue("@p6", Convert.ToDecimal(txtKesinti.Text));
            komut.Parameters.AddWithValue("@p7", Convert.ToDecimal(txtEkOdeme.Text));
            komut.Parameters.AddWithValue("@p8", Convert.ToDecimal(txtNetMaas.Text));
            komut.Parameters.AddWithValue("@p9", dtpOdemeTarih.Value);

            komut.ExecuteNonQuery();
            bgl.Baglanti().Close();

            MessageBox.Show("Maaş bordrosu başarıyla güncellendi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            MuhasebeListele();
            txtArama.Clear();
            txtBrutMaas.Clear();
            txtKesinti.Clear();
            txtEkOdeme.Clear();
            txtNetMaas.Clear();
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
