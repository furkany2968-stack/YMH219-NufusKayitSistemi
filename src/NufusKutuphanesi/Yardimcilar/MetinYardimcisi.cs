using System.Globalization;
using System.Text.RegularExpressions;

namespace Nufus.Yardimcilar
{
    /// <summary>
    /// Hafta 8: String metotları (Trim, Split, Join, Replace, ToUpper) ve düzenli ifadeler (Regex).
    /// Türkçe i/İ ve ı/I dönüşümleri için her zaman tr-TR kültürü kullanılır.
    /// </summary>
    public static class MetinYardimcisi
    {
        public static readonly CultureInfo Turkce = new CultureInfo("tr-TR");

        // Not: Föydeki kalıplarda satır sonu için $ kullanılır. $ sondaki bir "\n" karakterini de kabul ettiği için
        // burada metnin gerçek sonunu ifade eden \z kullanıyoruz.
        private static readonly Regex adKalibi =
            new Regex(@"^[A-Za-zÇĞİÖŞÜçğıöşü]+( [A-Za-zÇĞİÖŞÜçğıöşü]+)*\z");
        private static readonly Regex telefonKalibi = new Regex(@"^05[0-9]{9}\z");
        private static readonly Regex epostaKalibi = new Regex(@"^[\w\.-]+@[\w\.-]+\.\w+\z");

        /// <summary>Baştaki/sondaki boşlukları atar, aradaki birden fazla boşluğu teke indirir.</summary>
        public static string BoslukDuzelt(string? metin)
        {
            string[] parcalar = (metin ?? "").Split(' ', StringSplitOptions.RemoveEmptyEntries);
            return string.Join(" ", parcalar);
        }

        public static string BuyukHarf(string? metin) => BoslukDuzelt(metin).ToUpper(Turkce);

        public static string KucukHarf(string? metin) => BoslukDuzelt(metin).ToLower(Turkce);

        /// <summary>Her kelimenin ilk harfini büyük, kalanını küçük yapar: "FIRAT üniv" → "Fırat Üniv".</summary>
        public static string IlkHarfBuyuk(string? metin)
        {
            string[] kelimeler = BoslukDuzelt(metin).Split(' ', StringSplitOptions.RemoveEmptyEntries);
            for (int i = 0; i < kelimeler.Length; i++)
            {
                string k = kelimeler[i];
                kelimeler[i] = k.Substring(0, 1).ToUpper(Turkce) + k.Substring(1).ToLower(Turkce);
            }
            return string.Join(" ", kelimeler);
        }

        /// <summary>CSV dosyasını bozacak karakterleri temizler: ';' → ',', satır sonları → boşluk.</summary>
        public static string CsvTemizle(string? metin)
        {
            if (metin == null) return "";
            return metin.Replace("\r\n", " ").Replace('\n', ' ').Replace('\r', ' ').Replace(';', ',').Trim();
        }

        public static bool AdGecerliMi(string? ad)
        {
            string temiz = BoslukDuzelt(ad);
            return temiz.Length >= 2 && temiz.Length <= 40 && adKalibi.IsMatch(temiz);
        }

        public static bool TelefonGecerliMi(string? telefon) => telefon != null && telefonKalibi.IsMatch(telefon);

        public static bool EpostaGecerliMi(string? eposta) => eposta != null && epostaKalibi.IsMatch(eposta);

        /// <summary>Arama için karşılaştırma: Türkçe büyük harfe çevirip içeriyor mu bakar.</summary>
        public static bool Iceriyor(string? metin, string? aranan)
        {
            if (string.IsNullOrWhiteSpace(aranan)) return true;
            return BuyukHarf(metin).Contains(BuyukHarf(aranan), StringComparison.Ordinal);
        }
    }
}
