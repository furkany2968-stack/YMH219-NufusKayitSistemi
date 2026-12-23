using System.Text.RegularExpressions;
using Nufus.Hatalar;

namespace Nufus.Modeller
{
    /// <summary>
    /// Hafta 6: struct (değer tipi) ve operatör aşırı yükleme (==, !=).
    /// Hafta 8: Regex ile biçim kontrolü.
    /// Geçersiz bir numarayla TcKimlik nesnesi oluşturulamaz (Hafta 2: kapsülleme).
    /// </summary>
    public readonly struct TcKimlik : IEquatable<TcKimlik>
    {
        private static readonly Regex kalip = new Regex(@"^[1-9][0-9]{10}\z");

        private readonly string? deger;

        public string Deger => deger ?? "";

        public TcKimlik(string deger)
        {
            if (!GecerliMi(deger))
                throw new GecersizTcKimlikHatasi(deger);
            this.deger = deger;
        }

        /// <summary>
        /// T.C. kimlik numarası kuralları:
        /// 11 hane, ilk hane 0 olamaz;
        /// 10. hane = ((1+3+5+7+9. haneler) * 7 - (2+4+6+8. haneler)) mod 10;
        /// 11. hane = (ilk 10 hanenin toplamı) mod 10.
        /// </summary>
        public static bool GecerliMi(string? deger)
        {
            if (deger == null || !kalip.IsMatch(deger))
                return false;

            int[] h = new int[11];
            for (int i = 0; i < 11; i++)
                h[i] = deger[i] - '0';

            return h[9] == OnuncuHane(h) && h[10] == OnBirinciHane(h);
        }

        public static bool TryParse(string? deger, out TcKimlik tc)
        {
            if (GecerliMi(deger))
            {
                tc = new TcKimlik(deger!);
                return true;
            }
            tc = default;
            return false;
        }

        /// <summary>Kurallara uyan rastgele (sahte) bir numara üretir.</summary>
        public static TcKimlik Uret(Random rnd)
        {
            int[] h = new int[11];
            h[0] = rnd.Next(1, 10);
            for (int i = 1; i <= 8; i++)
                h[i] = rnd.Next(0, 10);
            h[9] = OnuncuHane(h);
            h[10] = OnBirinciHane(h);
            return new TcKimlik(string.Concat(h));
        }

        private static int OnuncuHane(int[] h)
        {
            int tekler = h[0] + h[2] + h[4] + h[6] + h[8];
            int ciftler = h[1] + h[3] + h[5] + h[7];
            int sonuc = (tekler * 7 - ciftler) % 10;
            if (sonuc < 0) sonuc += 10; // C#'ta negatif sayının modu negatif çıkar
            return sonuc;
        }

        private static int OnBirinciHane(int[] h)
        {
            int toplam = 0;
            for (int i = 0; i < 10; i++)
                toplam += h[i];
            return toplam % 10;
        }

        public static bool operator ==(TcKimlik a, TcKimlik b) => a.Deger == b.Deger;

        public static bool operator !=(TcKimlik a, TcKimlik b) => !(a == b);

        // == yüklendiğinde Equals ve GetHashCode da yazılmalıdır (föydeki derleyici uyarısı).
        public bool Equals(TcKimlik diger) => Deger == diger.Deger;

        public override bool Equals(object? obj) => obj is TcKimlik diger && Equals(diger);

        public override int GetHashCode() => Deger.GetHashCode();

        public override string ToString() => Deger;
    }
}
