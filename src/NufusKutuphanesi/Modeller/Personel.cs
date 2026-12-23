using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using Nufus.Hatalar;

namespace Nufus.Modeller
{
    /// <summary>
    /// Hafta 9: Kisi'den türeyen ikinci sınıf. Sisteme giriş yapan müdürlük personeli.
    /// Şifre düz metin olarak değil, SHA-256 özeti olarak saklanır.
    /// </summary>
    public class Personel : Kisi, IAnahtarli
    {
        private static readonly Regex kullaniciKalibi = new Regex(@"^[a-z0-9_.]{3,20}\z");

        public string KullaniciAdi { get; }
        public Yetki Yetki { get; }
        public string SifreOzeti { get; }

        public Personel(string kullaniciAdi, string ad, string soyad, Yetki yetki, string sifreOzeti)
            : base(ad, soyad)
        {
            if (kullaniciAdi == null || !kullaniciKalibi.IsMatch(kullaniciAdi))
                throw new GecersizVeriHatasi("Kullanıcı adı 3–20 karakter; küçük harf, rakam, '_' veya '.' olmalıdır.");
            if (sifreOzeti == null || sifreOzeti.Length != 64)
                throw new GecersizVeriHatasi("Şifre özeti geçersiz.");
            KullaniciAdi = kullaniciAdi;
            Yetki = yetki;
            SifreOzeti = sifreOzeti;
        }

        public string Anahtar => KullaniciAdi;

        public static string Ozetle(string sifre)
        {
            byte[] ozet = SHA256.HashData(Encoding.UTF8.GetBytes(sifre ?? ""));
            return Convert.ToHexString(ozet);
        }

        public bool SifreDogruMu(string sifre) =>
            string.Equals(Ozetle(sifre), SifreOzeti, StringComparison.OrdinalIgnoreCase);

        public override string Tanim() => Yetki == Yetki.Mudur ? "Nüfus Müdürü" : "Nüfus Memuru";
    }
}
