using System;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace InsanKaynaklariYonetimSistemi
{
    // Veritabanında hiç kullanıcı yokken açılır ve ilk yöneticiyi oluşturur.
    // Herkesin bildiği hazır bir parola (eskiden admin/1234) olmasın diye kurulum betiği kullanıcı eklemiyor.
    // Küçük bir pencere olduğu için tasarımcı dosyası yerine kontroller burada kuruluyor.
    public class FrmIlkKullanici : Form
    {
        private const int EnAzParolaUzunlugu = 8;

        private readonly TextBox txtKullaniciAdi = new TextBox();
        private readonly TextBox txtParola = new TextBox();
        private readonly TextBox txtParolaTekrar = new TextBox();
        private readonly Button btnOlustur = new Button();

        public FrmIlkKullanici()
        {
            Text = "İlk Kurulum";
            ClientSize = new Size(380, 300);
            StartPosition = FormStartPosition.CenterScreen;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;

            var lblBaslik = new Label
            {
                Text = "Yönetici hesabı oluştur",
                Font = new Font("Segoe UI", 13F, FontStyle.Bold),
                AutoSize = true,
                Location = new Point(30, 20)
            };
            var lblAciklama = new Label
            {
                Text = $"Sistemde henüz kullanıcı yok. Parola en az {EnAzParolaUzunlugu} karakter olmalı.",
                AutoSize = false,
                Size = new Size(320, 40),
                Location = new Point(30, 52)
            };

            Controls.Add(lblBaslik);
            Controls.Add(lblAciklama);
            AlanEkle("Kullanıcı Adı", txtKullaniciAdi, 100);
            AlanEkle("Parola", txtParola, 150);
            AlanEkle("Parola (tekrar)", txtParolaTekrar, 200);
            txtParola.UseSystemPasswordChar = true;
            txtKullaniciAdi.MaxLength = 50; // Veritabanındaki sütun VARCHAR(50)
            txtParolaTekrar.UseSystemPasswordChar = true;

            btnOlustur.Text = "Hesabı Oluştur";
            btnOlustur.Size = new Size(320, 36);
            btnOlustur.Location = new Point(30, 248);
            btnOlustur.Click += btnOlustur_Click;
            Controls.Add(btnOlustur);
            AcceptButton = btnOlustur;

            ThemeManager.TemaUygula(this);
            lblBaslik.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
        }

        private void AlanEkle(string etiket, TextBox kutu, int y)
        {
            Controls.Add(new Label { Text = etiket, AutoSize = true, Location = new Point(30, y + 3) });
            kutu.Location = new Point(150, y);
            kutu.Size = new Size(200, 25);
            Controls.Add(kutu);
        }

        private void btnOlustur_Click(object sender, EventArgs e)
        {
            string ad = txtKullaniciAdi.Text.Trim();

            if (ad.Length == 0)
            {
                Uyar("Kullanıcı adı boş olamaz.");
                return;
            }
            if (txtParola.Text.Length < EnAzParolaUzunlugu)
            {
                Uyar($"Parola en az {EnAzParolaUzunlugu} karakter olmalı.");
                return;
            }
            if (txtParola.Text != txtParolaTekrar.Text)
            {
                Uyar("Parolalar birbirini tutmuyor.");
                return;
            }

            SqlBaglanti bgl = new SqlBaglanti();
            try
            {
                // Pencere açıkken başka biri kullanıcı eklemiş olabilir; tablo boşsa ekliyorum
                SqlCommand komut = new SqlCommand(
                    @"IF NOT EXISTS (SELECT 1 FROM Kullanicilar)
                      INSERT INTO Kullanicilar (KullaniciAdi, SifreHash, Rol) VALUES (@ad, @hash, 'Admin')",
                    bgl.Baglanti());
                komut.Parameters.AddWithValue("@ad", ad);
                komut.Parameters.AddWithValue("@hash", Parola.Olustur(txtParola.Text));

                // IF NOT EXISTS ekleme yapmazsa SQL Server satır sayısı döndürmüyor (-1); 1 değilse eklenmemiştir
                if (komut.ExecuteNonQuery() != 1)
                {
                    Uyar("Sistemde zaten bir kullanıcı var. Giriş ekranından devam edin.");
                }
                DialogResult = DialogResult.OK;
            }
            catch (SqlException ex)
            {
                Uyar("Hesap oluşturulamadı: " + ex.Message);
            }
            finally
            {
                bgl.Baglanti().Close();
            }
        }

        private static void Uyar(string mesaj)
        {
            MessageBox.Show(mesaj, "İlk Kurulum", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }
}
