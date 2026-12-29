using Nufus.Hatalar;
using Nufus.Islemler;
using Nufus.Modeller;
using Nufus.Veri;
using Nufus.Yardimcilar;
using IslemKaydi = Nufus.Islemler.Kayit;   // Hafta 7: takma isim (Nufus.Gunluk.Kayit ile karışmasın)

namespace Nufus
{
    /// <summary>Hafta 10: olaylar için temsilciler.</summary>
    public delegate void VatandasEklendiHandler(Vatandas v);
    public delegate void IslemYapildiHandler(IslemKaydi kayit);

    /// <summary>
    /// Uygulamanın merkezi sınıfı.
    /// Hafta 3: composition (vatandaş deposu, personel deposu ve işlem kayıtlarına sahiptir), method overloading.
    /// Hafta 6: indeksleyici — mudurluk["12345678901"].
    /// Hafta 10: olaylar (event) ve kendi istisnalarımız.
    /// </summary>
    public class NufusMudurlugu
    {
        private readonly Depo<Vatandas> vatandaslar = new Depo<Vatandas>();
        private readonly Depo<Personel> personeller = new Depo<Personel>();
        private readonly List<IslemKaydi> islemKayitlari = new List<IslemKaydi>();
        private readonly Random rnd;

        /// <summary>
        /// İşlem sürerken oluşan olaylar burada bekletilir; işlem (veri + işlem kaydı) tamamen bittikten
        /// sonra tetiklenir. Böylece bir olay işleyicisi hata verse bile veri yarım kalmaz.
        /// </summary>
        private sealed class BekleyenOlaylar
        {
            public readonly List<Vatandas> Eklenenler = new List<Vatandas>();
            public readonly List<IslemKaydi> Kayitlar = new List<IslemKaydi>();
        }

        private BekleyenOlaylar? bekleyen;

        public event VatandasEklendiHandler? VatandasEklendi;
        public event IslemYapildiHandler? IslemYapildi;

        public NufusMudurlugu(int? tohum = null)
        {
            rnd = tohum.HasValue ? new Random(tohum.Value) : new Random();
            // Depo'nun olayını kendi olayımıza aktarıyoruz.
            vatandaslar.ElemanEklendi += v =>
            {
                if (bekleyen != null) bekleyen.Eklenenler.Add(v);
                else VatandasEklendi?.Invoke(v);
            };
        }

        // ---------- Erişim ----------

        public IReadOnlyList<Vatandas> Vatandaslar => vatandaslar.Tumu();
        public int VatandasSayisi => vatandaslar.Sayi;
        public IReadOnlyList<Personel> Personeller => personeller.Tumu();
        public IReadOnlyList<IslemKaydi> IslemKayitlari => islemKayitlari.AsReadOnly();

        /// <summary>İndeksleyici: kayıt yoksa VatandasBulunamadiHatasi fırlatır.</summary>
        public Vatandas this[string tc]
        {
            get
            {
                if (!vatandaslar.TryGetir(tc?.Trim(), out Vatandas? v))
                    throw new VatandasBulunamadiHatasi(tc);
                return v!;
            }
        }

        public Vatandas this[TcKimlik tc] => this[tc.Deger];

        /// <summary>Kayıt yoksa hata fırlatmak yerine null döndürür.</summary>
        public Vatandas? Bul(string? tc)
        {
            vatandaslar.TryGetir(tc?.Trim(), out Vatandas? v);
            return v;
        }

        // ---------- Ekleme (method overloading) ----------

        public void VatandasEkle(Vatandas v, Personel? yapan = null)
        {
            OlaylariErtele(() =>
            {
                vatandaslar.Ekle(v);   // aynı TC varsa KayitZatenVarHatasi
                if (yapan != null)
                    KayitEkle(new IslemKaydi(DateTime.Now, IslemTuru.YeniKayit, v.Tc.Deger,
                        $"{v.TamAd()} için yeni kayıt açıldı.", yapan.KullaniciAdi));
                return 0;
            });
        }

        public Vatandas VatandasEkle(string ad, string soyad, Cinsiyet cinsiyet, DateTime dogumTarihi,
                                     Adres adres, Personel? yapan = null)
        {
            var v = new Vatandas(YeniTcUret(), ad, soyad, cinsiyet, dogumTarihi, Sabitler.Belirtilmedi, adres);
            VatandasEkle(v, yapan);
            return v;
        }

        public void PersonelEkle(Personel p) => personeller.Ekle(p);

        public TcKimlik YeniTcUret()
        {
            TcKimlik tc;
            do
            {
                tc = TcKimlik.Uret(rnd);
            } while (vatandaslar.VarMi(tc.Deger));
            return tc;
        }

        // ---------- Arama (method overloading) ----------

        /// <summary>Metin rakamsa TC başlangıcına, değilse ad-soyad kelimelerine göre arar.</summary>
        public List<Vatandas> Ara(string metin)
        {
            string temiz = MetinYardimcisi.BoslukDuzelt(metin);
            var sonuc = new List<Vatandas>();
            if (temiz.Length == 0) return sonuc;

            bool rakamMi = temiz.All(char.IsDigit);
            string[] kelimeler = temiz.Split(' ');
            foreach (Vatandas v in vatandaslar.Tumu())
            {
                if (rakamMi)
                {
                    if (v.Tc.Deger.StartsWith(temiz, StringComparison.Ordinal))
                        sonuc.Add(v);
                }
                else if (kelimeler.All(k => MetinYardimcisi.Iceriyor(v.TamAd(), k)))
                {
                    sonuc.Add(v);
                }
            }
            return Sirala(sonuc);
        }

        public List<Vatandas> Ara(string ad, string soyad)
        {
            var sonuc = new List<Vatandas>();
            foreach (Vatandas v in vatandaslar.Tumu())
            {
                if (MetinYardimcisi.Iceriyor(v.Ad, ad) && MetinYardimcisi.Iceriyor(v.Soyad, soyad))
                    sonuc.Add(v);
            }
            return Sirala(sonuc);
        }

        private static List<Vatandas> Sirala(List<Vatandas> liste)
        {
            liste.Sort((x, y) =>
            {
                int s = string.Compare(x.Soyad, y.Soyad, MetinYardimcisi.Turkce, System.Globalization.CompareOptions.None);
                return s != 0 ? s : string.Compare(x.Ad, y.Ad, MetinYardimcisi.Turkce, System.Globalization.CompareOptions.None);
            });
            return liste;
        }

        // ---------- Aile ilişkileri ----------

        public Vatandas? Anne(Vatandas v) => Bul(v.AnneTc);
        public Vatandas? Baba(Vatandas v) => Bul(v.BabaTc);
        public Vatandas? Es(Vatandas v) => Bul(v.EsTc);

        public List<Vatandas> Cocuklar(Vatandas v)
        {
            string tc = v.Tc.Deger;
            var liste = new List<Vatandas>();
            foreach (Vatandas x in vatandaslar.Tumu())
                if (x.AnneTc == tc || x.BabaTc == tc)
                    liste.Add(x);
            liste.Sort((a, b) => a.DogumTarihi.CompareTo(b.DogumTarihi));
            return liste;
        }

        public List<Vatandas> Kardesler(Vatandas v)
        {
            var liste = new List<Vatandas>();
            foreach (Vatandas x in vatandaslar.Tumu())
                if (!ReferenceEquals(x, v) && OrtakEbeveynVarMi(x, v))
                    liste.Add(x);
            liste.Sort((a, b) => a.DogumTarihi.CompareTo(b.DogumTarihi));
            return liste;
        }

        /// <summary>
        /// Evlenmesi yasak yakın akrabalık: ebeveyn–çocuk, kardeş, büyükanne/büyükbaba–torun,
        /// amca/dayı/hala/teyze–yeğen.
        /// </summary>
        public bool YakinAkrabaMi(Vatandas a, Vatandas b)
        {
            if (EbeveyniMi(a, b) || EbeveyniMi(b, a)) return true;
            if (OrtakEbeveynVarMi(a, b)) return true;

            foreach (Vatandas p in Ebeveynler(a))
            {
                if (EbeveyniMi(b, p)) return true;              // b, a'nın büyükanne/büyükbabası
                if (OrtakEbeveynVarMi(p, b)) return true;        // b, a'nın amcası/halası/dayısı/teyzesi
            }
            foreach (Vatandas p in Ebeveynler(b))
            {
                if (EbeveyniMi(a, p)) return true;
                if (OrtakEbeveynVarMi(p, a)) return true;
            }
            return false;
        }

        /// <summary>ebeveyn, cocuk'un annesi ya da babası mı?</summary>
        private static bool EbeveyniMi(Vatandas ebeveyn, Vatandas cocuk) =>
            cocuk.AnneTc == ebeveyn.Tc.Deger || cocuk.BabaTc == ebeveyn.Tc.Deger;

        private static bool OrtakEbeveynVarMi(Vatandas a, Vatandas b)
        {
            if (ReferenceEquals(a, b)) return false;
            return (a.AnneTc != null && a.AnneTc == b.AnneTc) || (a.BabaTc != null && a.BabaTc == b.BabaTc);
        }

        private List<Vatandas> Ebeveynler(Vatandas v)
        {
            var liste = new List<Vatandas>();
            Vatandas? anne = Anne(v), baba = Baba(v);
            if (anne != null) liste.Add(anne);
            if (baba != null) liste.Add(baba);
            return liste;
        }

        /// <summary>Aynı adreste yaşayan kişiler. Adresi bilinmeyen kişi tek başına bir hanedir.</summary>
        public Hane HaneGetir(Vatandas v)
        {
            var hane = new Hane(v.Adres);
            if (v.Adres.BilinmiyorMu)
            {
                hane.UyeEkle(v);
                return hane;
            }
            string anahtar = v.Adres.Anahtar;
            foreach (Vatandas x in vatandaslar.Tumu())
                if (x.YasiyorMu && x.Adres.Anahtar == anahtar)
                    hane.UyeEkle(x);
            return hane;
        }

        // ---------- İşlemler ----------

        /// <summary>
        /// Hafta 9: çok biçimlilik. Gelen işlem hangi türde olursa olsun önce doğrulanır, sonra uygulanır.
        /// Doğrulama başarısızsa hiçbir veri değişmez ve olay tetiklenmez.
        /// </summary>
        public IslemKaydi IslemYap(Islem islem, Personel yapan)
        {
            islem.Dogrula(this);
            return OlaylariErtele(() =>
            {
                islem.Uygula(this);
                var kayit = new IslemKaydi(DateTime.Now, islem.Tur, islem.IlgiliTc, islem.Aciklama(), yapan.KullaniciAdi);
                KayitEkle(kayit);
                return kayit;
            });
        }

        /// <summary>
        /// Kayıt düzeltme. Önce tüm değerler doğrulanır, sonra hepsi birden atanır;
        /// böylece hatalı bir alan yüzünden kayıt yarım güncellenmiş kalmaz.
        /// </summary>
        public void KayitDuzelt(string tc, string ad, string soyad, string dogumYeri, string meslek,
                                KanGrubu kanGrubu, string? telefon, string? eposta, Personel yapan)
        {
            Vatandas v = this[tc];
            if (!MetinYardimcisi.AdGecerliMi(ad))
                throw new GecersizVeriHatasi($"Geçersiz ad: '{ad}'.");
            if (!MetinYardimcisi.AdGecerliMi(soyad))
                throw new GecersizVeriHatasi($"Geçersiz soyad: '{soyad}'.");
            string tel = (telefon ?? "").Replace(" ", "");
            if (tel.Length > 0 && !MetinYardimcisi.TelefonGecerliMi(tel))
                throw new GecersizVeriHatasi("Telefon 05XXXXXXXXX biçiminde 11 haneli olmalıdır.");
            string ep = (eposta ?? "").Trim();
            if (ep.Length > 0 && !MetinYardimcisi.EpostaGecerliMi(ep))
                throw new GecersizVeriHatasi($"Geçersiz e-posta adresi: '{ep}'.");

            v.Ad = ad;
            v.Soyad = soyad;
            v.DogumYeri = dogumYeri;
            v.Meslek = meslek;
            v.KanGrubu = kanGrubu;
            v.Telefon = tel;
            v.Eposta = ep;

            KayitEkle(new IslemKaydi(DateTime.Now, IslemTuru.KayitDuzeltme, v.Tc.Deger,
                $"{v.TamAd()} kaydı düzeltildi.", yapan.KullaniciAdi));
        }

        /// <summary>Hatalı açılmış bir kaydı siler. Yalnızca müdür yetkisiyle ve kişiye başka kayıt bağlı değilse.</summary>
        public void Sil(string tc, Personel yapan)
        {
            if (yapan.Yetki != Yetki.Mudur)
                throw new GecersizIslemHatasi("Kayıt silme yetkisi yalnızca müdürdedir.");
            Vatandas v = this[tc];
            foreach (Vatandas x in vatandaslar.Tumu())
            {
                if (x.AnneTc == v.Tc.Deger || x.BabaTc == v.Tc.Deger || x.EsTc == v.Tc.Deger)
                    throw new GecersizIslemHatasi(
                        $"{v.TamAd()} kaydı silinemez: {x.TamAd()} kaydı bu kişiye bağlı (anne/baba/eş).");
            }
            vatandaslar.Sil(v.Tc.Deger);
            KayitEkle(new IslemKaydi(DateTime.Now, IslemTuru.KayitSilme, v.Tc.Deger,
                $"{v.TamAd()} kaydı silindi.", yapan.KullaniciAdi));
        }

        public List<IslemKaydi> KisiIslemleri(string tc)
        {
            var liste = new List<IslemKaydi>();
            foreach (IslemKaydi k in islemKayitlari)
                if (k.Tc == tc || k.Aciklama.Contains(tc, StringComparison.Ordinal))
                    liste.Add(k);
            return liste;
        }

        public Personel? GirisYap(string kullaniciAdi, string sifre)
        {
            string anahtar = (kullaniciAdi ?? "").Trim().ToLowerInvariant();
            if (personeller.TryGetir(anahtar, out Personel? p) && p!.SifreDogruMu(sifre))
            {
                p.EskiOzetiYenile(sifre);
                return p;
            }
            return null;
        }

        /// <summary>Yaşayan nüfusun özet istatistikleri (Hafta 4 dizi metotlarıyla).</summary>
        public IstatistikRaporu IstatistikHesapla()
        {
            var rapor = new IstatistikRaporu();
            var yasayanlar = new List<Vatandas>();
            foreach (Vatandas v in vatandaslar.Tumu())
            {
                if (v.YasiyorMu) yasayanlar.Add(v);
                else rapor.VefatEden++;
            }

            int[] yaslar = new int[yasayanlar.Count];
            for (int i = 0; i < yasayanlar.Count; i++)
            {
                Vatandas v = yasayanlar[i];
                yaslar[i] = v.YasHesapla();

                if (v.Cinsiyet == Cinsiyet.Erkek) rapor.Erkek++;
                else rapor.Kadin++;

                string il = v.Adres.Il;
                rapor.IlDagilimi[il] = rapor.IlDagilimi.GetValueOrDefault(il) + 1;
                rapor.MedeniHalDagilimi[v.MedeniHal] = rapor.MedeniHalDagilimi.GetValueOrDefault(v.MedeniHal) + 1;

                if (rapor.EnYasli == null || v.DogumTarihi < rapor.EnYasli.DogumTarihi) rapor.EnYasli = v;
                if (rapor.EnGenc == null || v.DogumTarihi > rapor.EnGenc.DogumTarihi) rapor.EnGenc = v;
            }

            rapor.ToplamNufus = yasayanlar.Count;
            rapor.OrtalamaYas = Istatistik.Ortalama(yaslar);
            rapor.MedyanYas = Istatistik.Medyan(yaslar);

            int[] gruplar = Istatistik.GruplaraAyir(yaslar, IstatistikRaporu.YasSinirlari);
            string[] etiketler = Istatistik.GrupEtiketleri(IstatistikRaporu.YasSinirlari);
            for (int i = 0; i < gruplar.Length; i++)
                rapor.YasGrubuDagilimi[etiketler[i]] = gruplar[i];

            return rapor;
        }

        private void KayitEkle(IslemKaydi kayit)
        {
            islemKayitlari.Add(kayit);
            if (bekleyen != null) bekleyen.Kayitlar.Add(kayit);
            else IslemYapildi?.Invoke(kayit);
        }

        /// <summary>
        /// Verilen işi yapar; iş sırasında doğan olayları iş bitene kadar bekletir, sonra sırayla tetikler.
        /// İç içe çağrıda (ör. doğum işleminin içindeki VatandasEkle) olayları en dıştaki çağrı tetikler.
        /// Hafta 10: Func&lt;T&gt; temsilcisi.
        /// </summary>
        private T OlaylariErtele<T>(Func<T> is_)
        {
            if (bekleyen != null)
                return is_();

            var olaylar = new BekleyenOlaylar();
            bekleyen = olaylar;
            T sonuc;
            try
            {
                sonuc = is_();
            }
            finally
            {
                bekleyen = null;
            }
            foreach (Vatandas v in olaylar.Eklenenler)
                VatandasEklendi?.Invoke(v);
            foreach (IslemKaydi k in olaylar.Kayitlar)
                IslemYapildi?.Invoke(k);
            return sonuc;
        }

        /// <summary>Dosyadan yükleme sırasında olay tetiklemeden işlem kaydı ekler.</summary>
        internal void YuklenenKaydiEkle(IslemKaydi kayit) => islemKayitlari.Add(kayit);
    }
}
