using Nufus.Hatalar;
using Nufus.Yardimcilar;

namespace Nufus.Modeller
{
    /// <summary>
    /// Hafta 1: sınıf ve nesne. Hafta 2 ve 5: kapsülleme, doğrulamalı property, yapıcı metot, statik üye.
    /// Hafta 9: Kisi'den türer, IAnahtarli ve IDogrulanabilir arayüzlerini uygular.
    /// </summary>
    public class Vatandas : Kisi, IAnahtarli, IDogrulanabilir
    {
        /// <summary>Evlilik için gereken en düşük yaş (static readonly: çalışma zamanında bir kez atanır).</summary>
        public static readonly int ResitYasi = 18;

        private DateTime dogumTarihi;
        private DateTime? olumTarihi;
        private string dogumYeri = Sabitler.Belirtilmedi;
        private string meslek = Sabitler.Belirtilmedi;
        private string? telefon;
        private string? eposta;
        private string? anneTc;
        private string? babaTc;
        private string? esTc;
        private string? kizlikSoyadi;
        private Adres adres;

        // ---- Yapıcı metotlar (Hafta 5 ödevi: yapıcı metot aşırı yükleme) ----

        public Vatandas(TcKimlik tc, string ad, string soyad, Cinsiyet cinsiyet, DateTime dogumTarihi)
            : base(ad, soyad)
        {
            if (tc.Deger.Length == 0)
                throw new GecersizTcKimlikHatasi("");
            Tc = tc;
            Cinsiyet = cinsiyet;
            DogumTarihi = dogumTarihi;
            MedeniHal = MedeniHal.Bekar;
            KanGrubu = KanGrubu.Bilinmiyor;
            adres = Adres.Bilinmiyor();
        }

        public Vatandas(TcKimlik tc, string ad, string soyad, Cinsiyet cinsiyet, DateTime dogumTarihi,
                        string dogumYeri, Adres adres)
            : this(tc, ad, soyad, cinsiyet, dogumTarihi)
        {
            DogumYeri = dogumYeri;
            Adres = adres;
        }

        // ---- Özellikler ----

        /// <summary>Salt-okunur: yalnızca yapıcı metotta atanır, sonradan değiştirilemez.</summary>
        public TcKimlik Tc { get; }

        public string Anahtar => Tc.Deger;

        public Cinsiyet Cinsiyet { get; set; }

        public MedeniHal MedeniHal { get; set; }

        public KanGrubu KanGrubu { get; set; }

        public DateTime DogumTarihi
        {
            get { return dogumTarihi; }
            set
            {
                DateTime tarih = value.Date;
                if (tarih < Sabitler.EnEskiTarih || tarih > DateTime.Today)
                    throw new GecersizVeriHatasi($"Doğum tarihi {Sabitler.EnEskiTarih:dd.MM.yyyy} ile bugün arasında olmalıdır.");
                if (olumTarihi.HasValue && olumTarihi.Value < tarih)
                    throw new GecersizVeriHatasi("Doğum tarihi ölüm tarihinden sonra olamaz.");
                dogumTarihi = tarih;
            }
        }

        public DateTime? OlumTarihi
        {
            get { return olumTarihi; }
            set
            {
                if (value.HasValue)
                {
                    DateTime tarih = value.Value.Date;
                    if (tarih < dogumTarihi || tarih > DateTime.Today)
                        throw new GecersizVeriHatasi("Ölüm tarihi doğum tarihi ile bugün arasında olmalıdır.");
                    olumTarihi = tarih;
                }
                else
                {
                    olumTarihi = null;
                }
            }
        }

        public bool YasiyorMu => olumTarihi == null;

        public string DogumYeri
        {
            get { return dogumYeri; }
            set { dogumYeri = Sabitler.UzunlukDenetle(BosIseBelirtilmedi(value), Sabitler.DogumYeriUzunlugu, "Doğum yeri"); }
        }

        public string Meslek
        {
            get { return meslek; }
            set { meslek = Sabitler.UzunlukDenetle(BosIseBelirtilmedi(value), Sabitler.MeslekUzunlugu, "Meslek"); }
        }

        public string? Telefon
        {
            get { return telefon; }
            set
            {
                string temiz = (value ?? "").Replace(" ", "");
                if (temiz.Length == 0) { telefon = null; return; }
                if (!MetinYardimcisi.TelefonGecerliMi(temiz))
                    throw new GecersizVeriHatasi("Telefon 05XXXXXXXXX biçiminde 11 haneli olmalıdır.");
                telefon = temiz;
            }
        }

        public string? Eposta
        {
            get { return eposta; }
            set
            {
                string temiz = (value ?? "").Trim();
                if (temiz.Length == 0) { eposta = null; return; }
                Sabitler.UzunlukDenetle(temiz, Sabitler.EpostaUzunlugu, "E-posta");
                if (!MetinYardimcisi.EpostaGecerliMi(temiz))
                    throw new GecersizVeriHatasi($"Geçersiz e-posta adresi: '{temiz}'.");
                eposta = temiz;
            }
        }

        public string? AnneTc
        {
            get { return anneTc; }
            set { anneTc = TcAlaniKontrol(value, "Anne"); }
        }

        public string? BabaTc
        {
            get { return babaTc; }
            set { babaTc = TcAlaniKontrol(value, "Baba"); }
        }

        public string? EsTc
        {
            get { return esTc; }
            set { esTc = TcAlaniKontrol(value, "Eş"); }
        }

        /// <summary>Evlenen kadının evlilik öncesi soyadı. Bekâr ya da erkekse null.</summary>
        public string? KizlikSoyadi
        {
            get { return kizlikSoyadi; }
            set
            {
                if (string.IsNullOrWhiteSpace(value)) { kizlikSoyadi = null; return; }
                if (!MetinYardimcisi.AdGecerliMi(value))
                    throw new GecersizVeriHatasi($"Geçersiz kızlık soyadı: '{value}'.");
                kizlikSoyadi = MetinYardimcisi.BuyukHarf(value);
            }
        }

        public Adres Adres
        {
            get { return adres; }
            set { adres = value ?? throw new GecersizVeriHatasi("Adres boş olamaz."); }
        }

        // ---- Nesneye ait metotlar (Hafta 5) ----

        /// <summary>
        /// Tam yaşı hesaplar: doğum günü henüz gelmediyse bir eksik.
        /// Kişi ölmüşse ölüm tarihindeki yaşını verir.
        /// </summary>
        public int YasHesapla(DateTime? referans = null)
        {
            DateTime son = (referans ?? DateTime.Today).Date;
            if (olumTarihi.HasValue && olumTarihi.Value < son)
                son = olumTarihi.Value;

            int yas = son.Year - dogumTarihi.Year;
            if (son < dogumTarihi.AddYears(yas))
                yas--;
            return Math.Max(yas, 0);
        }

        public string BilgiYaz()
        {
            string durum = YasiyorMu ? $"{YasHesapla()} yaşında" : "vefat etti";
            return $"{Tc} - {TamAd()} - {durum} - {EnumMetinleri.Metin(MedeniHal)}";
        }

        public override string Tanim() => "Vatandaş";

        /// <summary>Kaydın kendi içinde tutarlı olup olmadığını denetler (IDogrulanabilir).</summary>
        public List<string> Dogrula()
        {
            var sorunlar = new List<string>();
            if (MedeniHal == MedeniHal.Evli && esTc == null)
                sorunlar.Add("Medeni hali 'Evli' ancak eş kaydı yok.");
            if (esTc != null && MedeniHal != MedeniHal.Evli)
                sorunlar.Add("Eş kaydı var ancak medeni hali 'Evli' değil.");
            if (kizlikSoyadi != null && Cinsiyet == Cinsiyet.Erkek)
                sorunlar.Add("Erkek vatandaşta kızlık soyadı olamaz.");
            if (anneTc != null && anneTc == babaTc)
                sorunlar.Add("Anne ve baba aynı kişi olamaz.");
            return sorunlar;
        }

        // ---- Yardımcılar ----

        private static string BosIseBelirtilmedi(string? deger)
        {
            string temiz = MetinYardimcisi.BoslukDuzelt(MetinYardimcisi.CsvTemizle(deger));
            return temiz.Length == 0 ? Sabitler.Belirtilmedi : MetinYardimcisi.IlkHarfBuyuk(temiz);
        }

        private string? TcAlaniKontrol(string? deger, string alanAdi)
        {
            if (string.IsNullOrWhiteSpace(deger)) return null;
            string temiz = deger.Trim();
            if (!TcKimlik.GecerliMi(temiz))
                throw new GecersizTcKimlikHatasi(temiz);
            if (temiz == Tc.Deger)
                throw new GecersizVeriHatasi($"{alanAdi} T.C. numarası kişinin kendi numarası olamaz.");
            return temiz;
        }
    }
}
