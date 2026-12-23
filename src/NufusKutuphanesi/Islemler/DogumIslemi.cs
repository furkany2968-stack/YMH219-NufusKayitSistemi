using Nufus.Hatalar;
using Nufus.Modeller;
using Nufus.Yardimcilar;

namespace Nufus.Islemler
{
    /// <summary>
    /// Yeni doğan bebeğin kaydı. Soyadı babadan (baba yoksa anneden), adresi anneden alınır.
    /// </summary>
    public class DogumIslemi : Islem
    {
        public const int EnDusukEbeveynYasi = 15;

        public DogumIslemi(string ad, Cinsiyet cinsiyet, DateTime dogumTarihi, string dogumYeri,
                           string anneTc, string? babaTc)
            : base(dogumTarihi)
        {
            Ad = ad;
            Cinsiyet = cinsiyet;
            DogumYeri = dogumYeri;
            AnneTc = (anneTc ?? "").Trim();
            BabaTc = string.IsNullOrWhiteSpace(babaTc) ? null : babaTc.Trim();
        }

        public string Ad { get; }
        public Cinsiyet Cinsiyet { get; }
        public string DogumYeri { get; }
        public string AnneTc { get; }
        public string? BabaTc { get; }

        /// <summary>İşlem uygulandıktan sonra oluşan bebek kaydı.</summary>
        public Vatandas? OlusanVatandas { get; private set; }

        public override IslemTuru Tur => IslemTuru.Dogum;

        public override string IlgiliTc => OlusanVatandas?.Tc.Deger ?? AnneTc;

        protected internal override void Dogrula(NufusMudurlugu m)
        {
            GelecekTarihKontrol("Doğum");
            if (!MetinYardimcisi.AdGecerliMi(Ad))
                throw new GecersizVeriHatasi($"Geçersiz ad: '{Ad}'. Ad yalnızca harflerden oluşmalı (2–40 karakter).");

            Vatandas anne = m[AnneTc];
            if (anne.Cinsiyet != Cinsiyet.Kadin)
                throw new GecersizIslemHatasi($"Anne olarak seçilen kişi ({anne.TamAd()}) kadın değil.");
            if (anne.OlumTarihi.HasValue && anne.OlumTarihi.Value < Tarih)
                throw new GecersizIslemHatasi($"Anne ({anne.TamAd()}) doğum tarihinde hayatta değil.");
            if (anne.YasHesapla(Tarih) < EnDusukEbeveynYasi)
                throw new GecersizIslemHatasi($"Anne doğum tarihinde en az {EnDusukEbeveynYasi} yaşında olmalıdır.");

            if (BabaTc != null)
            {
                Vatandas baba = m[BabaTc];
                if (baba.Cinsiyet != Cinsiyet.Erkek)
                    throw new GecersizIslemHatasi($"Baba olarak seçilen kişi ({baba.TamAd()}) erkek değil.");
                if (baba.YasHesapla(Tarih) < EnDusukEbeveynYasi)
                    throw new GecersizIslemHatasi($"Baba doğum tarihinde en az {EnDusukEbeveynYasi} yaşında olmalıdır.");
                // Baba doğumdan önce vefat etmiş olabilir, ancak en fazla 10 ay önce.
                if (baba.OlumTarihi.HasValue && baba.OlumTarihi.Value < Tarih.AddMonths(-10))
                    throw new GecersizIslemHatasi($"Baba ({baba.TamAd()}) doğumdan 10 aydan uzun süre önce vefat etmiş.");
            }
        }

        protected internal override void Uygula(NufusMudurlugu m)
        {
            Vatandas anne = m[AnneTc];
            Vatandas? baba = BabaTc != null ? m[BabaTc] : null;
            string soyad = baba != null ? baba.Soyad : anne.Soyad;

            var bebek = new Vatandas(m.YeniTcUret(), Ad, soyad, Cinsiyet, Tarih, DogumYeri, anne.Adres);
            bebek.AnneTc = anne.Tc.Deger;
            bebek.BabaTc = baba?.Tc.Deger;

            m.VatandasEkle(bebek);
            OlusanVatandas = bebek;
        }

        public override string Aciklama()
        {
            string ad = OlusanVatandas?.TamAd() ?? Ad;
            return $"{ad} {Tarih:dd.MM.yyyy} tarihinde doğdu. Anne T.C.: {AnneTc}, Baba T.C.: {BabaTc ?? "-"}";
        }
    }
}
