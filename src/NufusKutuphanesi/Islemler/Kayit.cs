using Nufus.Modeller;

namespace Nufus.Islemler
{
    /// <summary>
    /// Yapılmış bir nüfus işleminin kaydı (işlem geçmişi).
    /// Hafta 7: Nufus.Gunluk isim alanında da "Kayit" adlı bir sınıf vardır; ikisi aynı dosyada
    /// kullanılırken "using IslemKaydi = Nufus.Islemler.Kayit;" gibi takma isimle ayrılır.
    /// </summary>
    public class Kayit
    {
        public Kayit(DateTime tarih, IslemTuru tur, string tc, string aciklama, string personel)
        {
            Tarih = tarih;
            Tur = tur;
            Tc = tc;
            Aciklama = aciklama;
            Personel = personel;
        }

        public DateTime Tarih { get; }
        public IslemTuru Tur { get; }
        public string Tc { get; }
        public string Aciklama { get; }
        /// <summary>İşlemi yapan personelin kullanıcı adı.</summary>
        public string Personel { get; }

        public string TurMetni => EnumMetinleri.Metin(Tur);
    }
}
