using System.Globalization;

namespace Nufus.Gunluk
{
    /// <summary>
    /// Sistem günlüğündeki (sistem.log) tek bir satır.
    /// Hafta 7: Nufus.Islemler.Kayit ile aynı adı taşır; farklı isim alanında olduğu için çakışmaz.
    /// İkisini aynı dosyada kullanırken takma isim (using alias) gerekir.
    /// </summary>
    public class Kayit
    {
        private const string TarihBicimi = "yyyy-MM-dd HH:mm:ss";
        private const char Ayrac = '|';

        public Kayit(DateTime tarih, string seviye, string mesaj)
        {
            Tarih = tarih;
            Seviye = seviye;
            // Satır sonu, satır yapısını bozacağından boşluğa çevrilir.
            Mesaj = (mesaj ?? "").Replace("\r\n", " ").Replace('\n', ' ').Replace('\r', ' ').Trim();
        }

        public DateTime Tarih { get; }
        public string Seviye { get; }
        public string Mesaj { get; }

        public string SatirOlustur() =>
            $"{Tarih.ToString(TarihBicimi, CultureInfo.InvariantCulture)}{Ayrac}{Seviye}{Ayrac}{Mesaj}";

        /// <summary>Satırı çözümler. Mesaj '|' içerebilir; bu yüzden en fazla 3 parçaya bölünür.</summary>
        public static bool TryAyristir(string? satir, out Kayit? kayit)
        {
            kayit = null;
            if (string.IsNullOrWhiteSpace(satir)) return false;
            string[] parcalar = satir.Split(Ayrac, 3);
            if (parcalar.Length != 3) return false;
            if (!DateTime.TryParseExact(parcalar[0], TarihBicimi, CultureInfo.InvariantCulture,
                                        DateTimeStyles.None, out DateTime tarih))
                return false;
            kayit = new Kayit(tarih, parcalar[1], parcalar[2]);
            return true;
        }

        public override string ToString() => SatirOlustur();
    }
}
