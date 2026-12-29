using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using Nufus.Hatalar;

namespace Nufus.Modeller
{
    /// <summary>
    /// Hafta 9: Kisi'den türeyen ikinci sınıf. Sisteme giriş yapan müdürlük personeli.
    /// Şifre düz metin olarak değil, tuzlu PBKDF2 özeti olarak saklanır:
    /// "PBKDF2-SHA256$tekrar$tuz$özet". Tuz her şifrede farklıdır (aynı şifreler aynı özeti vermez),
    /// tekrar sayısı da deneme yanılmayı yavaşlatır.
    /// </summary>
    public class Personel : Kisi, IAnahtarli
    {
        private static readonly Regex kullaniciKalibi = new Regex(@"^[a-z0-9_.]{3,20}\z");

        private const string OzetOnEki = "PBKDF2-SHA256";
        private const int TekrarSayisi = 600_000;
        private const int EnFazlaTekrar = 10_000_000;   // bozuk bir kayıt girişi kilitlemesin
        private const int TuzUzunlugu = 16;
        private const int OzetUzunlugu = 32;

        /// <summary>Önceki sürümün tuzsuz SHA-256 özeti (64 onaltılık hane). Yalnızca okunur; ilk girişte yenilenir.</summary>
        private static readonly Regex eskiOzetKalibi = new Regex(@"^[0-9A-Fa-f]{64}\z");

        public string KullaniciAdi { get; }
        public Yetki Yetki { get; }
        public string SifreOzeti { get; private set; }

        public Personel(string kullaniciAdi, string ad, string soyad, Yetki yetki, string sifreOzeti)
            : base(ad, soyad)
        {
            if (kullaniciAdi == null || !kullaniciKalibi.IsMatch(kullaniciAdi))
                throw new GecersizVeriHatasi("Kullanıcı adı 3–20 karakter; küçük harf, rakam, '_' veya '.' olmalıdır.");
            if (sifreOzeti == null || !(EskiOzetMi(sifreOzeti) || TryOzetAyristir(sifreOzeti, out _, out _, out _)))
                throw new GecersizVeriHatasi("Şifre özeti geçersiz.");
            KullaniciAdi = kullaniciAdi;
            Yetki = yetki;
            SifreOzeti = sifreOzeti;
        }

        public string Anahtar => KullaniciAdi;

        public static string Ozetle(string sifre)
        {
            byte[] tuz = RandomNumberGenerator.GetBytes(TuzUzunlugu);
            byte[] ozet = Pbkdf2(sifre, tuz, TekrarSayisi);
            return $"{OzetOnEki}${TekrarSayisi}${Convert.ToBase64String(tuz)}${Convert.ToBase64String(ozet)}";
        }

        public bool SifreDogruMu(string sifre)
        {
            // FixedTimeEquals: karşılaştırma süresi, özetin ne kadarının tuttuğunu ele vermez.
            if (TryOzetAyristir(SifreOzeti, out int tekrar, out byte[] tuz, out byte[] ozet))
                return CryptographicOperations.FixedTimeEquals(Pbkdf2(sifre, tuz, tekrar), ozet);
            return CryptographicOperations.FixedTimeEquals(
                SHA256.HashData(Encoding.UTF8.GetBytes(sifre ?? "")), Convert.FromHexString(SifreOzeti));
        }

        /// <summary>Şifre doğruysa ve özet eski türdeyse yeni türe çevirir. Şifre ancak girişte bilindiği için burada yapılır.</summary>
        internal void EskiOzetiYenile(string sifre)
        {
            if (EskiOzetMi(SifreOzeti) && SifreDogruMu(sifre))
                SifreOzeti = Ozetle(sifre);
        }

        private static bool EskiOzetMi(string ozet) => eskiOzetKalibi.IsMatch(ozet);

        private static byte[] Pbkdf2(string? sifre, byte[] tuz, int tekrar) =>
            Rfc2898DeriveBytes.Pbkdf2(Encoding.UTF8.GetBytes(sifre ?? ""), tuz, tekrar, HashAlgorithmName.SHA256, OzetUzunlugu);

        private static bool TryOzetAyristir(string metin, out int tekrar, out byte[] tuz, out byte[] ozet)
        {
            tekrar = 0;
            tuz = new byte[TuzUzunlugu];
            ozet = new byte[OzetUzunlugu];
            string[] parcalar = metin.Split('$');
            return parcalar.Length == 4 && parcalar[0] == OzetOnEki
                && int.TryParse(parcalar[1], NumberStyles.None, CultureInfo.InvariantCulture, out tekrar)
                && tekrar is >= 1 and <= EnFazlaTekrar
                && Convert.TryFromBase64String(parcalar[2], tuz, out int tuzBoyu) && tuzBoyu == TuzUzunlugu
                && Convert.TryFromBase64String(parcalar[3], ozet, out int ozetBoyu) && ozetBoyu == OzetUzunlugu;
        }

        public override string Tanim() => Yetki == Yetki.Mudur ? "Nüfus Müdürü" : "Nüfus Memuru";
    }
}
