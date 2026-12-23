using Nufus.Hatalar;
using Nufus.Yardimcilar;

namespace Nufus.Modeller
{
    /// <summary>
    /// Yerleşim yeri adresi. Değiştirilemez (immutable): adres değişikliğinde yeni bir Adres nesnesi oluşturulur.
    /// </summary>
    public class Adres
    {
        public string Il { get; }
        public string Ilce { get; }
        public string Mahalle { get; }
        public string Detay { get; }

        public Adres(string il, string ilce, string mahalle, string detay)
        {
            Il = Zorunlu(il, "İl", true, Sabitler.IlUzunlugu);
            Ilce = Zorunlu(ilce, "İlçe", true, Sabitler.IlUzunlugu);
            Mahalle = Zorunlu(mahalle, "Mahalle", true, Sabitler.MahalleUzunlugu);
            Detay = Zorunlu(detay, "Adres ayrıntısı", false, Sabitler.AdresDetayUzunlugu);
        }

        /// <summary>Adresi bilinmeyen kişiler için. Bu adreste oturanlar aynı hane sayılmaz.</summary>
        public static Adres Bilinmiyor()
        {
            return new Adres(Sabitler.Belirtilmedi, Sabitler.Belirtilmedi, Sabitler.Belirtilmedi, Sabitler.Belirtilmedi);
        }

        public bool BilinmiyorMu => Il == Sabitler.Belirtilmedi;

        /// <summary>Aynı haneyi bulmak için büyük/küçük harften bağımsız karşılaştırma anahtarı.</summary>
        public string Anahtar => MetinYardimcisi.BuyukHarf($"{Il}|{Ilce}|{Mahalle}|{Detay}");

        public override string ToString()
        {
            if (BilinmiyorMu) return Sabitler.Belirtilmedi;
            return $"{Mahalle} Mah. {Detay} {Ilce}/{Il}";
        }

        private static string Zorunlu(string? deger, string alanAdi, bool ilkHarfBuyuk, int enCok)
        {
            string temiz = MetinYardimcisi.BoslukDuzelt(MetinYardimcisi.CsvTemizle(deger));
            if (temiz.Length == 0)
                throw new GecersizVeriHatasi($"{alanAdi} boş bırakılamaz.");
            Sabitler.UzunlukDenetle(temiz, enCok, alanAdi);
            return ilkHarfBuyuk ? MetinYardimcisi.IlkHarfBuyuk(temiz) : temiz;
        }
    }
}
