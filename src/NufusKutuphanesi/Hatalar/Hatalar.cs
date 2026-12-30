namespace Nufus.Hatalar
{
    // Hafta 10: kendi istisna sınıflarımız. Hepsi Exception'dan türeyen NufusHatasi'ndan türer;
    // arayüz "catch (NufusHatasi)" ile kullanıcı hatalarını, diğerlerini ise beklenmeyen hata olarak ayırır.

    public class NufusHatasi : Exception
    {
        public NufusHatasi(string mesaj) : base(mesaj) { }
    }

    public class GecersizTcKimlikHatasi : NufusHatasi
    {
        public GecersizTcKimlikHatasi(string? deger)
            : base($"Geçersiz T.C. kimlik numarası: '{deger}'. 11 haneli, 0 ile başlamayan ve kontrol haneleri doğru bir numara girin.") { }
    }

    public class GecersizVeriHatasi : NufusHatasi
    {
        public GecersizVeriHatasi(string mesaj) : base(mesaj) { }
    }

    public class GecersizIslemHatasi : NufusHatasi
    {
        public GecersizIslemHatasi(string mesaj) : base(mesaj) { }
    }

    public class VatandasBulunamadiHatasi : NufusHatasi
    {
        public string Tc { get; }

        public VatandasBulunamadiHatasi(string? tc)
            : base($"'{tc}' T.C. kimlik numaralı vatandaş kayıtlarda bulunamadı.")
        {
            Tc = tc ?? "";
        }
    }

    public class KayitZatenVarHatasi : NufusHatasi
    {
        public KayitZatenVarHatasi(string anahtar) : base($"'{anahtar}' anahtarlı kayıt zaten var.") { }
    }

    public class KayitBulunamadiHatasi : NufusHatasi
    {
        public KayitBulunamadiHatasi(string anahtar) : base($"'{anahtar}' anahtarlı kayıt bulunamadı.") { }
    }

    /// <summary>Veritabanı sunucusuna bağlanılamadı ya da veritabanı bu sürümle uyumsuz.</summary>
    public class VeritabaniHatasi : NufusHatasi
    {
        public VeritabaniHatasi(string mesaj) : base(mesaj) { }
    }

    /// <summary>Akıllı Arama yapılamadı: anahtar, internet ya da anlaşılmayan cümle. Program normal çalışmaya devam eder.</summary>
    public class YapayZekaHatasi : NufusHatasi
    {
        public YapayZekaHatasi(string mesaj) : base(mesaj) { }
    }
}
