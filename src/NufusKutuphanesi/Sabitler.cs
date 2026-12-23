namespace Nufus
{
    /// <summary>
    /// Hafta 5: const ve static readonly üyeler. Nesne oluşturmadan Sabitler.SistemAdi biçiminde erişilir.
    /// </summary>
    public static class Sabitler
    {
        public const string SistemAdi = "Nüfus Kayıt Sistemi (Demo)";

        public const string BelgeUyarisi =
            "DEMO — Bu belge eğitim amacıyla sahte verilerle üretilmiştir. Resmi geçerliliği yoktur.";

        public const string Belirtilmedi = "Belirtilmedi";

        /// <summary>Kabul edilen en eski doğum tarihi.</summary>
        public static readonly DateTime EnEskiTarih = new DateTime(1900, 1, 1);

        // Metin alanlarının en çok uzunluğu: veritabanı sütunlarıyla aynı (SqlVeriDeposu.TabloSemasi).
        public const int IlUzunlugu = 40;
        public const int MahalleUzunlugu = 60;
        public const int AdresDetayUzunlugu = 250;
        public const int DogumYeriUzunlugu = 60;
        public const int MeslekUzunlugu = 100;
        public const int EpostaUzunlugu = 100;

        /// <summary>Değer en çok <paramref name="enCok"/> karakter olabilir; uzunsa anlaşılır bir hata verilir.</summary>
        public static string UzunlukDenetle(string deger, int enCok, string alanAdi)
        {
            if (deger.Length > enCok)
                throw new Hatalar.GecersizVeriHatasi($"{alanAdi} en çok {enCok} karakter olabilir (girilen: {deger.Length}).");
            return deger;
        }
    }
}
