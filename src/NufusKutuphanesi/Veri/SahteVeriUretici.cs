using System.Text;
using Nufus.Modeller;
using Nufus.Yardimcilar;

namespace Nufus.Veri
{
    /// <summary>
    /// Tutarlı sahte nüfus verisi üretir: aileler, 3 kuşak, evlilik, boşanma, ölüm ve dul kalma.
    /// Hafta 4: Random sınıfı. Aynı tohum (seed) her zaman aynı veriyi üretir.
    /// Veriler "geçmiş kayıtlar" olarak doğrudan yerleştirilir; işlem geçmişine yazılmaz.
    /// </summary>
    public class SahteVeriUretici
    {
        // Demo giriş bilgileri — yalnızca bu eğitim uygulaması için.
        public const string MemurKullaniciAdi = "memur";
        public const string MemurSifresi = "Memur2026!";
        public const string MudurKullaniciAdi = "mudur";
        public const string MudurSifresi = "Mudur2026!";

        private readonly int tohum;
        private Random rnd = new Random();
        private NufusMudurlugu m = new NufusMudurlugu();
        private readonly HashSet<string> kullanilanAdresler = new HashSet<string>();
        private DateTime bugun;

        public SahteVeriUretici(int tohum)
        {
            this.tohum = tohum;
        }

        public NufusMudurlugu Uret(int aileSayisi = 150)
        {
            rnd = new Random(tohum);
            m = new NufusMudurlugu(tohum);
            kullanilanAdresler.Clear();
            bugun = DateTime.Today;

            m.PersonelEkle(new Personel(MemurKullaniciAdi, "Ali", "Kaya", Yetki.Memur, Personel.Ozetle(MemurSifresi)));
            m.PersonelEkle(new Personel(MudurKullaniciAdi, "Zeynep", "Arslan", Yetki.Mudur, Personel.Ozetle(MudurSifresi)));

            for (int i = 0; i < aileSayisi; i++)
            {
                double z = rnd.NextDouble();
                if (z < 0.25) UcKusakAile();
                else if (z < 0.85) CekirdekAile();
                else YalnizKisi();
            }
            return m;
        }

        // =================== Aile tipleri ===================

        private void CekirdekAile()
        {
            Adres adres = AdresSec();
            string soyad = Sec(SahteVeriKaynaklari.Soyadlar);
            DateTime babaDogum = TarihSec(new DateTime(1950, 1, 1), new DateTime(2001, 12, 31));
            Vatandas baba = KisiOlustur(Cinsiyet.Erkek, soyad, babaDogum, adres);
            Vatandas anne = KisiOlustur(Cinsiyet.Kadin, Sec(SahteVeriKaynaklari.Soyadlar), EsDogumu(babaDogum, -3, 7), adres);
            Evlendir(baba, anne);

            List<Vatandas> cocuklar = CocuklarUret(anne, baba, soyad, adres, rnd.Next(0, 4));
            DateTime sonDogum = SonDogum(cocuklar, anne);

            double r = rnd.NextDouble();
            if (r < 0.12)
            {
                Bosandir(baba, anne);
                baba.Adres = AdresSec();   // boşanan baba başka adrese taşınır
            }
            else if (r < 0.25)
            {
                Vatandas olen = rnd.Next(2) == 0 ? baba : anne;
                OlumEkle(olen, Max(sonDogum, olen.DogumTarihi.AddYears(30)));
            }
        }

        private void UcKusakAile()
        {
            Adres adres = AdresSec();
            string soyad = Sec(SahteVeriKaynaklari.Soyadlar);
            DateTime dedeDogum = TarihSec(new DateTime(1928, 1, 1), new DateTime(1955, 12, 31));
            Vatandas dede = KisiOlustur(Cinsiyet.Erkek, soyad, dedeDogum, adres);
            Vatandas nine = KisiOlustur(Cinsiyet.Kadin, Sec(SahteVeriKaynaklari.Soyadlar), EsDogumu(dedeDogum, -2, 6), adres);
            Evlendir(dede, nine);

            List<Vatandas> cocuklar = CocuklarUret(nine, dede, soyad, adres, rnd.Next(2, 4));

            // Yetişkin bir çocuk evlenip kendi ailesini kurar (yeni adres).
            List<Vatandas> yetiskinler = cocuklar.FindAll(c => c.YasHesapla() >= 22);
            if (yetiskinler.Count > 0)
            {
                Vatandas c = yetiskinler[rnd.Next(yetiskinler.Count)];
                Adres yeniAdres = AdresSec();
                c.Adres = yeniAdres;
                if (c.Cinsiyet == Cinsiyet.Kadin)
                {
                    Vatandas koca = KisiOlustur(Cinsiyet.Erkek, Sec(SahteVeriKaynaklari.Soyadlar),
                                                EsDogumu(c.DogumTarihi, -6, 2), yeniAdres);
                    Evlendir(koca, c);
                    CocuklarUret(c, koca, koca.Soyad, yeniAdres, rnd.Next(1, 4));
                }
                else
                {
                    Vatandas es = KisiOlustur(Cinsiyet.Kadin, Sec(SahteVeriKaynaklari.Soyadlar),
                                              EsDogumu(c.DogumTarihi, -2, 6), yeniAdres);
                    Evlendir(c, es);
                    CocuklarUret(es, c, c.Soyad, yeniAdres, rnd.Next(1, 4));
                }
            }

            // Büyükanne / büyükbaba vefatları
            DateTime sonDogum = SonDogum(cocuklar, nine);
            double r = rnd.NextDouble();
            if (r < 0.55)
            {
                DateTime? dedeOlum = OlumEkle(dede, Max(sonDogum, dede.DogumTarihi.AddYears(55)));
                if (dedeOlum.HasValue && rnd.NextDouble() < 0.3)
                    OlumEkle(nine, Max(dedeOlum.Value, nine.DogumTarihi.AddYears(55)));
            }
            else if (r < 0.75)
            {
                OlumEkle(nine, Max(sonDogum, nine.DogumTarihi.AddYears(55)));
            }
        }

        private void YalnizKisi()
        {
            Cinsiyet c = rnd.Next(2) == 0 ? Cinsiyet.Erkek : Cinsiyet.Kadin;
            DateTime dogum = TarihSec(bugun.AddYears(-45), bugun.AddYears(-19));
            KisiOlustur(c, Sec(SahteVeriKaynaklari.Soyadlar), dogum, AdresSec());
        }

        // =================== Yardımcılar ===================

        private List<Vatandas> CocuklarUret(Vatandas anne, Vatandas baba, string soyad, Adres adres, int adet)
        {
            var cocuklar = new List<Vatandas>();
            DateTime enErken = Max(anne.DogumTarihi.AddYears(19), baba.DogumTarihi.AddYears(19));
            DateTime enGec = Min(anne.DogumTarihi.AddYears(40), bugun);
            DateTime t = TarihSec(enErken, enErken.AddYears(8));

            for (int i = 0; i < adet && t <= enGec; i++)
            {
                Cinsiyet c = rnd.Next(2) == 0 ? Cinsiyet.Erkek : Cinsiyet.Kadin;
                Vatandas cocuk = KisiOlustur(c, soyad, t, adres, cocuklar);
                cocuk.AnneTc = anne.Tc.Deger;
                cocuk.BabaTc = baba.Tc.Deger;
                cocuklar.Add(cocuk);
                t = t.AddDays(rnd.Next(400, 1800));
            }
            return cocuklar;
        }

        private Vatandas KisiOlustur(Cinsiyet cinsiyet, string soyad, DateTime dogum, Adres adres,
                                     List<Vatandas>? kardesler = null)
        {
            string[] adlar = cinsiyet == Cinsiyet.Erkek ? SahteVeriKaynaklari.ErkekAdlari : SahteVeriKaynaklari.KadinAdlari;
            string ad = Sec(adlar);
            for (int deneme = 0; deneme < 5 && kardesler != null && kardesler.Exists(k => k.Ad == ad); deneme++)
                ad = Sec(adlar);   // kardeşlerin adları farklı olsun

            var v = new Vatandas(m.YeniTcUret(), ad, soyad, cinsiyet, dogum, Sec(SahteVeriKaynaklari.Iller), adres);
            KanGrubu[] gruplar = Enum.GetValues<KanGrubu>();
            v.KanGrubu = gruplar[rnd.Next(1, gruplar.Length)];

            int yas = v.YasHesapla();
            if (yas >= 65) v.Meslek = "Emekli";
            else if (yas >= 23) v.Meslek = Sec(SahteVeriKaynaklari.Meslekler);
            else if (yas >= 6) v.Meslek = "Öğrenci";

            if (yas >= 18 && rnd.NextDouble() < 0.8)
                v.Telefon = $"05{rnd.Next(30, 56)}{rnd.Next(0, 10000000):D7}";
            if (yas >= 18 && rnd.NextDouble() < 0.5)
                v.Eposta = $"{Ascii(v.Ad)}.{Ascii(soyad)}{rnd.Next(10, 100)}@posta.example";

            m.VatandasEkle(v);
            return v;
        }

        private static void Evlendir(Vatandas erkek, Vatandas kadin)
        {
            kadin.KizlikSoyadi = kadin.Soyad;
            kadin.Soyad = erkek.Soyad;
            erkek.EsTc = kadin.Tc.Deger;
            kadin.EsTc = erkek.Tc.Deger;
            erkek.MedeniHal = MedeniHal.Evli;
            kadin.MedeniHal = MedeniHal.Evli;
        }

        private static void Bosandir(Vatandas erkek, Vatandas kadin)
        {
            erkek.MedeniHal = MedeniHal.Bosanmis;
            kadin.MedeniHal = MedeniHal.Bosanmis;
            erkek.EsTc = null;
            kadin.EsTc = null;
            if (kadin.KizlikSoyadi != null)
            {
                kadin.Soyad = kadin.KizlikSoyadi;
                kadin.KizlikSoyadi = null;
            }
        }

        /// <summary>enErken ile bugün arasında bir ölüm tarihi verir; aralık boşsa kişi yaşamaya devam eder.</summary>
        private DateTime? OlumEkle(Vatandas v, DateTime enErken)
        {
            if (enErken > bugun) return null;
            DateTime tarih = TarihSec(enErken, bugun);
            v.OlumTarihi = tarih;
            Vatandas? es = m.Bul(v.EsTc);
            if (es != null && es.YasiyorMu && es.EsTc == v.Tc.Deger)
            {
                es.MedeniHal = MedeniHal.Dul;
                es.EsTc = null;
            }
            return tarih;
        }

        private Adres AdresSec()
        {
            while (true)
            {
                int il = rnd.Next(SahteVeriKaynaklari.Iller.Length);
                var adres = new Adres(
                    SahteVeriKaynaklari.Iller[il],
                    Sec(SahteVeriKaynaklari.Ilceler[il]),
                    Sec(SahteVeriKaynaklari.Mahalleler),
                    $"{Sec(SahteVeriKaynaklari.Sokaklar)} No: {rnd.Next(1, 150)}");
                if (kullanilanAdresler.Add(adres.Anahtar))
                    return adres;   // her aileye ayrı hane
            }
        }

        /// <summary>Eşin doğum tarihi: verilen tarihe göre [enAz, enCok] yıl fark; en az 20 yaşında olacak şekilde.</summary>
        private DateTime EsDogumu(DateTime referans, int enAz, int enCok)
        {
            DateTime d = referans.AddYears(rnd.Next(enAz, enCok + 1)).AddDays(rnd.Next(-150, 150));
            DateTime enGec = bugun.AddYears(-20);
            return d > enGec ? enGec.AddDays(-rnd.Next(0, 300)) : d;
        }

        private static DateTime SonDogum(List<Vatandas> cocuklar, Vatandas anne)
        {
            DateTime son = anne.DogumTarihi;
            foreach (Vatandas c in cocuklar)
                if (c.DogumTarihi > son) son = c.DogumTarihi;
            return son;
        }

        private DateTime TarihSec(DateTime enErken, DateTime enGec)
        {
            if (enGec > bugun) enGec = bugun;
            if (enErken >= enGec) return enGec;
            int gun = (int)(enGec - enErken).TotalDays;
            return enErken.Date.AddDays(rnd.Next(gun + 1));
        }

        private string Sec(string[] dizi) => dizi[rnd.Next(dizi.Length)];

        private static DateTime Max(DateTime a, DateTime b) => a > b ? a : b;
        private static DateTime Min(DateTime a, DateTime b) => a < b ? a : b;

        /// <summary>E-posta için Türkçe karakterleri İngilizce karşılıklarına çevirir.</summary>
        private static string Ascii(string metin)
        {
            var sb = new StringBuilder();
            foreach (char ch in MetinYardimcisi.KucukHarf(metin))
            {
                sb.Append(ch switch
                {
                    'ç' => 'c', 'ğ' => 'g', 'ı' => 'i', 'ö' => 'o', 'ş' => 's', 'ü' => 'u', 'â' => 'a',
                    ' ' => '.',
                    _ => ch
                });
            }
            return sb.ToString();
        }
    }
}
