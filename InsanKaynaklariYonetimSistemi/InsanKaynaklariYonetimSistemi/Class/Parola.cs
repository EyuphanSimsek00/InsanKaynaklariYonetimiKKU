using System;
using System.Security.Cryptography;

namespace InsanKaynaklariYonetimSistemi
{
    // Parolalar veritabanında düz metin durmasın diye PBKDF2 (SHA-256) ile saklanıyor.
    // Kayıt biçimi: PBKDF2$<tekrar>$<tuz>$<özet>  (tuz ve özet Base64)
    // Tekrar sayısı kayıtta tutulduğu için ileride artırılırsa eski kayıtlar da doğrulanabilir.
    internal static class Parola
    {
        private const int TuzUzunlugu = 16;
        private const int OzetUzunlugu = 32;
        private const int Tekrar = 100000;

        public static string Olustur(string parola)
        {
            byte[] tuz = new byte[TuzUzunlugu];
            using (var rng = RandomNumberGenerator.Create())
            {
                rng.GetBytes(tuz);
            }

            byte[] ozet = OzetHesapla(parola, tuz, Tekrar);
            return $"PBKDF2${Tekrar}${Convert.ToBase64String(tuz)}${Convert.ToBase64String(ozet)}";
        }

        public static bool Dogrula(string parola, string kayit)
        {
            if (string.IsNullOrEmpty(kayit)) return false;

            string[] parcalar = kayit.Split('$');
            if (parcalar.Length != 4 || parcalar[0] != "PBKDF2") return false;

            int tekrar;
            if (!int.TryParse(parcalar[1], out tekrar)) return false;

            byte[] tuz, beklenen;
            try
            {
                tuz = Convert.FromBase64String(parcalar[2]);
                beklenen = Convert.FromBase64String(parcalar[3]);
            }
            catch (FormatException)
            {
                return false;
            }

            byte[] hesaplanan = OzetHesapla(parola, tuz, tekrar);
            return SabitSureliEsit(hesaplanan, beklenen);
        }

        private static byte[] OzetHesapla(string parola, byte[] tuz, int tekrar)
        {
            using (var pbkdf2 = new Rfc2898DeriveBytes(parola ?? "", tuz, tekrar, HashAlgorithmName.SHA256))
            {
                return pbkdf2.GetBytes(OzetUzunlugu);
            }
        }

        // Karşılaştırma ilk farklı baytta durursa geçen süreden özet tahmin edilebilir; hepsine bakıyorum
        private static bool SabitSureliEsit(byte[] a, byte[] b)
        {
            if (a.Length != b.Length) return false;
            int fark = 0;
            for (int i = 0; i < a.Length; i++)
            {
                fark |= a[i] ^ b[i];
            }
            return fark == 0;
        }
    }
}
