using Nufus.Hatalar;
using Nufus.Modeller;

namespace Nufus.Islemler
{
    /// <summary>
    /// İki kişinin evlilik kaydı. Kadın, kocasının soyadını alır; evlilik öncesi soyadı KizlikSoyadi'nda saklanır.
    /// </summary>
    public class EvlilikIslemi : Islem
    {
        public EvlilikIslemi(string tc1, string tc2, DateTime evlilikTarihi) : base(evlilikTarihi)
        {
            Tc1 = (tc1 ?? "").Trim();
            Tc2 = (tc2 ?? "").Trim();
        }

        public string Tc1 { get; }
        public string Tc2 { get; }

        public override IslemTuru Tur => IslemTuru.Evlilik;

        public override string IlgiliTc => Tc1;

        protected internal override void Dogrula(NufusMudurlugu m)
        {
            GelecekTarihKontrol("Evlilik");
            if (Tc1 == Tc2)
                throw new GecersizIslemHatasi("Bir kişi kendisiyle evlenemez.");

            Vatandas a = m[Tc1];
            Vatandas b = m[Tc2];

            foreach (Vatandas v in new[] { a, b })
            {
                if (!v.YasiyorMu)
                    throw new GecersizIslemHatasi($"{v.TamAd()} vefat etmiş; evlilik kaydı yapılamaz.");
                if (v.MedeniHal == MedeniHal.Evli)
                    throw new GecersizIslemHatasi($"{v.TamAd()} zaten evli.");
                if (v.YasHesapla(Tarih) < Vatandas.ResitYasi)
                    throw new GecersizIslemHatasi($"{v.TamAd()} evlilik tarihinde {Vatandas.ResitYasi} yaşını doldurmamış.");
            }

            if (a.Cinsiyet == b.Cinsiyet)
                throw new GecersizIslemHatasi("Evlilik kaydı için taraflar farklı cinsiyette olmalıdır.");
            if (m.YakinAkrabaMi(a, b))
                throw new GecersizIslemHatasi($"{a.TamAd()} ile {b.TamAd()} yakın akrabadır; evlenemezler.");
        }

        protected internal override void Uygula(NufusMudurlugu m)
        {
            Vatandas a = m[Tc1];
            Vatandas b = m[Tc2];
            Vatandas erkek = a.Cinsiyet == Cinsiyet.Erkek ? a : b;
            Vatandas kadin = a.Cinsiyet == Cinsiyet.Kadin ? a : b;

            // Daha önce evlenip dul kalmış bir kadının kızlık soyadı zaten kayıtlıdır; korunur.
            if (kadin.KizlikSoyadi == null)
                kadin.KizlikSoyadi = kadin.Soyad;
            kadin.Soyad = erkek.Soyad;

            erkek.EsTc = kadin.Tc.Deger;
            kadin.EsTc = erkek.Tc.Deger;
            erkek.MedeniHal = MedeniHal.Evli;
            kadin.MedeniHal = MedeniHal.Evli;
        }

        public override string Aciklama() => $"{Tc1} ile {Tc2} {Tarih:dd.MM.yyyy} tarihinde evlendi.";
    }
}
