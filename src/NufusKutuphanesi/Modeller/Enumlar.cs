namespace Nufus.Modeller
{
    // Hafta 6: enum sabitleri. Değerler CSV'de adıyla (ör. "Evli") saklanır.

    public enum Cinsiyet { Erkek, Kadin }

    public enum MedeniHal { Bekar, Evli, Bosanmis, Dul }

    public enum KanGrubu
    {
        Bilinmiyor, ARhPozitif, ARhNegatif, BRhPozitif, BRhNegatif,
        ABRhPozitif, ABRhNegatif, SifirRhPozitif, SifirRhNegatif
    }

    public enum IslemTuru { YeniKayit, KayitDuzeltme, KayitSilme, Dogum, Evlilik, Bosanma, Olum, AdresDegisikligi }

    public enum Yetki { Memur, Mudur }

    /// <summary>
    /// Enum değerlerinin ekranda görünen Türkçe karşılıkları.
    /// Hafta 3: aynı isimli Metin metodu farklı parametre türleriyle aşırı yüklenmiştir (method overloading).
    /// </summary>
    public static class EnumMetinleri
    {
        public static string Metin(Cinsiyet c) => c == Cinsiyet.Erkek ? "Erkek" : "Kadın";

        public static string Metin(MedeniHal m)
        {
            switch (m)
            {
                case MedeniHal.Bekar: return "Bekâr";
                case MedeniHal.Evli: return "Evli";
                case MedeniHal.Bosanmis: return "Boşanmış";
                default: return "Dul";
            }
        }

        public static string Metin(KanGrubu k)
        {
            switch (k)
            {
                case KanGrubu.ARhPozitif: return "A Rh+";
                case KanGrubu.ARhNegatif: return "A Rh-";
                case KanGrubu.BRhPozitif: return "B Rh+";
                case KanGrubu.BRhNegatif: return "B Rh-";
                case KanGrubu.ABRhPozitif: return "AB Rh+";
                case KanGrubu.ABRhNegatif: return "AB Rh-";
                case KanGrubu.SifirRhPozitif: return "0 Rh+";
                case KanGrubu.SifirRhNegatif: return "0 Rh-";
                default: return "Bilinmiyor";
            }
        }

        public static string Metin(IslemTuru t)
        {
            switch (t)
            {
                case IslemTuru.YeniKayit: return "Yeni Kayıt";
                case IslemTuru.KayitDuzeltme: return "Kayıt Düzeltme";
                case IslemTuru.KayitSilme: return "Kayıt Silme";
                case IslemTuru.Dogum: return "Doğum";
                case IslemTuru.Evlilik: return "Evlilik";
                case IslemTuru.Bosanma: return "Boşanma";
                case IslemTuru.Olum: return "Ölüm";
                default: return "Adres Değişikliği";
            }
        }

        public static string Metin(Yetki y) => y == Yetki.Mudur ? "Müdür" : "Memur";
    }
}
