using Nufus.Hatalar;
using Nufus.Yardimcilar;

namespace Nufus.Modeller
{
    /// <summary>
    /// Hafta 9: özet (abstract) temel sınıf. Vatandas ve Personel bu sınıftan türer.
    /// abstract sınıftan doğrudan nesne üretilemez (new Kisi(...) derlenmez).
    /// </summary>
    public abstract class Kisi
    {
        // Hafta 5: statik üye. Nesneye değil sınıfa aittir: Kisi.OlusturulanNesneSayisi
        private static int olusturulanNesneSayisi;
        public static int OlusturulanNesneSayisi => olusturulanNesneSayisi;

        private string ad = "";
        private string soyad = "";

        protected Kisi(string ad, string soyad)
        {
            Ad = ad;
            Soyad = soyad;
            Interlocked.Increment(ref olusturulanNesneSayisi);
        }

        /// <summary>Hafta 2: doğrulamalı property. Geçersiz ad kabul edilmez.</summary>
        public string Ad
        {
            get { return ad; }
            set
            {
                if (!MetinYardimcisi.AdGecerliMi(value))
                    throw new GecersizVeriHatasi($"Geçersiz ad: '{value}'. Ad yalnızca harflerden oluşmalı (2–40 karakter).");
                ad = MetinYardimcisi.IlkHarfBuyuk(value);
            }
        }

        public string Soyad
        {
            get { return soyad; }
            set
            {
                if (!MetinYardimcisi.AdGecerliMi(value))
                    throw new GecersizVeriHatasi($"Geçersiz soyad: '{value}'. Soyad yalnızca harflerden oluşmalı (2–40 karakter).");
                soyad = MetinYardimcisi.BuyukHarf(value);
            }
        }

        public string TamAd() => $"{Ad} {Soyad}";

        /// <summary>Türeyen sınıf kendi tanımını vermek zorundadır (abstract metot).</summary>
        public abstract string Tanim();

        public override string ToString() => TamAd();
    }
}
