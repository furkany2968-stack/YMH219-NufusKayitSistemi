using System.Globalization;
using Nufus.Hatalar;
using Nufus.Modeller;

namespace Nufus.Veri
{
    /// <summary>
    /// Vatandaş nesnesi ile metin alanları dizisi arasında dönüşüm. CSV deposu ve SQL deposu aynı kuralları kullanır;
    /// SQL deposu bu diziyi değişen kayıtları bulmak için de karşılaştırır.
    /// Alan sırası: Tc, Ad, Soyad, Cinsiyet, DogumTarihi, DogumYeri, AnneTc, BabaTc, EsTc, MedeniHal, KanGrubu, Meslek,
    /// KizlikSoyadi, Il, Ilce, Mahalle, AdresDetay, OlumTarihi, Telefon, Eposta (20 alan).
    /// </summary>
    internal static class KayitDonusturucu
    {
        public const int VatandasAlanSayisi = 20;
        public const string TarihBicimi = "yyyy-MM-dd";
        public static readonly CultureInfo Degismez = CultureInfo.InvariantCulture;

        public static string[] VatandasAlanlari(Vatandas v)
        {
            return new[]
            {
                v.Tc.Deger, v.Ad, v.Soyad, v.Cinsiyet.ToString(), v.DogumTarihi.ToString(TarihBicimi, Degismez),
                v.DogumYeri, v.AnneTc ?? "", v.BabaTc ?? "", v.EsTc ?? "",
                v.MedeniHal.ToString(), v.KanGrubu.ToString(), v.Meslek, v.KizlikSoyadi ?? "",
                v.Adres.Il, v.Adres.Ilce, v.Adres.Mahalle, v.Adres.Detay,
                v.OlumTarihi.HasValue ? v.OlumTarihi.Value.ToString(TarihBicimi, Degismez) : "",
                v.Telefon ?? "", v.Eposta ?? ""
            };
        }

        /// <summary>Alanlardan vatandaş kurar. Geçersiz bir alan NufusHatasi ya da FormatException fırlatır.</summary>
        public static Vatandas VatandasOlustur(string[] a)
        {
            var adres = new Adres(a[13], a[14], a[15], a[16]);
            var v = new Vatandas(new TcKimlik(a[0]), a[1], a[2], EnumAl<Cinsiyet>(a[3]), TarihAl(a[4]), a[5], adres);
            v.AnneTc = a[6];
            v.BabaTc = a[7];
            v.EsTc = a[8];
            v.MedeniHal = EnumAl<MedeniHal>(a[9]);
            v.KanGrubu = EnumAl<KanGrubu>(a[10]);
            v.Meslek = a[11];
            v.KizlikSoyadi = a[12];
            v.OlumTarihi = a[17].Length == 0 ? null : TarihAl(a[17]);
            v.Telefon = a[18];
            v.Eposta = a[19];
            return v;
        }

        public static DateTime TarihAl(string metin) => DateTime.ParseExact(metin, TarihBicimi, Degismez);

        /// <summary>Generic metot: metni istenen enum türüne çevirir; tanımsız değerde hata verir.</summary>
        public static T EnumAl<T>(string metin) where T : struct, Enum
        {
            if (Enum.TryParse(metin, false, out T deger) && Enum.IsDefined(deger) && !int.TryParse(metin, out _))
                return deger;
            throw new GecersizVeriHatasi($"'{metin}' geçerli bir {typeof(T).Name} değeri değil.");
        }
    }
}
