using Nufus;
using Nufus.Hatalar;
using Nufus.Islemler;
using Nufus.Modeller;

namespace NufusKutuphanesi.Tests;

public class NufusMudurluguTestleri
{
    private readonly NufusMudurlugu m = new NufusMudurlugu(tohum: 3);
    private readonly Personel memur = new Personel("memur", "Ali", "Kaya", Yetki.Memur, Personel.Ozetle("m1"));
    private readonly Personel mudur = new Personel("mudur", "Veli", "Ak", Yetki.Mudur, Personel.Ozetle("m2"));

    [Fact]
    public void Indexer_Yok_Firlatir()
    {
        var hata = Assert.Throws<VatandasBulunamadiHatasi>(() => m["10000000146"]);
        Assert.Equal("10000000146", hata.Tc);
        Assert.Null(m.Bul("10000000146"));
        Assert.Null(m.Bul(null));
    }

    [Fact]
    public void Indexer_TcKimlikIle()
    {
        var v = Ornek.Vatandas();
        m.VatandasEkle(v);
        Assert.Same(v, m[v.Tc]);
        Assert.Same(v, m[v.Tc.Deger]);
    }

    [Fact]
    public void VatandasEkle_AyniTc_Hata()
    {
        var v = Ornek.Vatandas();
        m.VatandasEkle(v);
        Assert.Throws<KayitZatenVarHatasi>(() => m.VatandasEkle(v));
    }

    [Fact]
    public void VatandasEkle_Overload_TcUretir_KayitEkler()
    {
        Vatandas v = m.VatandasEkle("Deniz", "Er", Cinsiyet.Erkek, new DateTime(2000, 1, 1), Ornek.Adres(), memur);
        Assert.True(TcKimlik.GecerliMi(v.Tc.Deger));
        Assert.Same(v, m[v.Tc]);
        Assert.Equal(IslemTuru.YeniKayit, m.IslemKayitlari[^1].Tur);
        Assert.Equal("memur", m.IslemKayitlari[^1].Personel);
    }

    [Fact]
    public void VatandasEklendi_OlayiTetiklenir()
    {
        Vatandas? gelen = null;
        m.VatandasEklendi += v => gelen = v;
        var yeni = Ornek.Vatandas();
        m.VatandasEkle(yeni);
        Assert.Same(yeni, gelen);
    }

    [Fact]
    public void Ara_TurkceBuyukKucukHarfDuyarsiz()
    {
        var v = Ornek.Vatandas("Işıl", "Işık");
        m.VatandasEkle(v);
        Assert.Contains(v, m.Ara("ışık"));
        Assert.Contains(v, m.Ara("IŞIL ışık"));
        Assert.DoesNotContain(v, m.Ara("isik"));
    }

    [Fact]
    public void Ara_TcBaslangici()
    {
        var v = Ornek.Vatandas();
        m.VatandasEkle(v);
        Assert.Contains(v, m.Ara(v.Tc.Deger.Substring(0, 5)));
    }

    [Fact]
    public void Ara_AdSoyadOverload()
    {
        var v = Ornek.Vatandas("Mehmet Can", "Yıldız");
        var w = Ornek.Vatandas("Mehmet", "Kara");
        m.VatandasEkle(v);
        m.VatandasEkle(w);
        List<Vatandas> sonuc = m.Ara("mehmet", "yıldız");
        Assert.Single(sonuc);
        Assert.Same(v, sonuc[0]);
    }

    [Fact]
    public void IslemYap_OlayTetiklenir_KayitEklenir()
    {
        var v = Ornek.Vatandas(dogum: new DateTime(1950, 1, 1));
        m.VatandasEkle(v);
        Kayit? gelen = null;
        m.IslemYapildi += k => gelen = k;

        Kayit kayit = m.IslemYap(new OlumIslemi(v.Tc.Deger, new DateTime(2020, 1, 1)), memur);

        Assert.Same(kayit, gelen);
        Assert.Equal(IslemTuru.Olum, kayit.Tur);
        Assert.Equal(v.Tc.Deger, kayit.Tc);
        Assert.Equal("memur", kayit.Personel);
        Assert.Contains(kayit, m.IslemKayitlari);
        Assert.Contains(m.KisiIslemleri(v.Tc.Deger), k => k.Tur == IslemTuru.Olum);
    }

    [Fact]
    public void IslemYap_HataliIslemdeOlayTetiklenmez()
    {
        bool tetiklendi = false;
        m.IslemYapildi += _ => tetiklendi = true;
        Assert.ThrowsAny<NufusHatasi>(() => m.IslemYap(new OlumIslemi("10000000146", DateTime.Today), memur));
        Assert.False(tetiklendi);
    }

    [Fact]
    public void Sil_MemurYetkisiz_Hata()
    {
        var v = Ornek.Vatandas();
        m.VatandasEkle(v);
        Assert.Throws<GecersizIslemHatasi>(() => m.Sil(v.Tc.Deger, memur));
        Assert.NotNull(m.Bul(v.Tc.Deger));
    }

    [Fact]
    public void Sil_ReferansVar_Hata()
    {
        var anne = Ornek.Vatandas();
        var cocuk = Ornek.Vatandas(ad: "Elif", dogum: new DateTime(2015, 1, 1));
        m.VatandasEkle(anne);
        m.VatandasEkle(cocuk);
        cocuk.AnneTc = anne.Tc.Deger;
        Assert.Throws<GecersizIslemHatasi>(() => m.Sil(anne.Tc.Deger, mudur));
    }

    [Fact]
    public void Sil_Mudur_Basarili()
    {
        var v = Ornek.Vatandas();
        m.VatandasEkle(v);
        m.Sil(v.Tc.Deger, mudur);
        Assert.Null(m.Bul(v.Tc.Deger));
        Assert.Equal(IslemTuru.KayitSilme, m.IslemKayitlari[^1].Tur);
    }

    [Fact]
    public void KayitDuzelt_Basarili()
    {
        var v = Ornek.Vatandas();
        m.VatandasEkle(v);
        m.KayitDuzelt(v.Tc.Deger, "Ayşe Nur", "Yılmaz", "Malatya", "Öğretmen", KanGrubu.ARhPozitif,
            "05551234567", "aysenur@ornek.com", memur);
        Assert.Equal("Ayşe Nur", v.Ad);
        Assert.Equal("Malatya", v.DogumYeri);
        Assert.Equal(KanGrubu.ARhPozitif, v.KanGrubu);
        Assert.Equal(IslemTuru.KayitDuzeltme, m.IslemKayitlari[^1].Tur);
    }

    [Fact]
    public void KayitDuzelt_GecersizTelefon_HicbirAlanDegismez()
    {
        var v = Ornek.Vatandas("Ayşe", "Yılmaz");
        m.VatandasEkle(v);
        int kayitOnce = m.IslemKayitlari.Count;
        Assert.Throws<GecersizVeriHatasi>(() =>
            m.KayitDuzelt(v.Tc.Deger, "Fatma", "Demir", "Malatya", "Öğretmen", KanGrubu.ARhPozitif, "123", null, memur));
        Assert.Equal("Ayşe", v.Ad);
        Assert.Equal("YILMAZ", v.Soyad);
        Assert.Equal("Belirtilmedi", v.Meslek);
        Assert.Equal(kayitOnce, m.IslemKayitlari.Count);
    }

    [Fact]
    public void GirisYap_DogruYanlis()
    {
        m.PersonelEkle(memur);
        Assert.Same(memur, m.GirisYap("memur", "m1"));
        Assert.Same(memur, m.GirisYap("  MEMUR ", "m1"));
        Assert.Null(m.GirisYap("memur", "yanlis"));
        Assert.Null(m.GirisYap("yok", "m1"));
    }

    [Fact]
    public void HaneGetir_BilinmeyenAdres_TekKisi()
    {
        var a = new Vatandas(TcKimlik.Uret(new Random(1)), "Ali", "Can", Cinsiyet.Erkek, new DateTime(1990, 1, 1));
        var b = new Vatandas(TcKimlik.Uret(new Random(2)), "Can", "Ali", Cinsiyet.Erkek, new DateTime(1991, 1, 1));
        m.VatandasEkle(a);
        m.VatandasEkle(b);
        Assert.Single(m.HaneGetir(a).Uyeler);
    }

    [Fact]
    public void YeniTcUret_Benzersiz()
    {
        var gorulen = new HashSet<string>();
        for (int i = 0; i < 200; i++)
        {
            var v = m.VatandasEkle("Deniz", "Er", Cinsiyet.Erkek, new DateTime(2000, 1, 1), Ornek.Adres());
            Assert.True(gorulen.Add(v.Tc.Deger));
        }
    }

    [Fact]
    public void IslemYap_OlayIsleyicisiHataVerse_IslemYineDeTamamlanir()
    {
        var anne = Ornek.Vatandas("Zeynep", "Ak", Cinsiyet.Kadin, new DateTime(1990, 1, 1));
        m.VatandasEkle(anne);
        m.VatandasEklendi += _ => throw new IOException("günlük kilitli");
        var islem = new DogumIslemi("Elif", Cinsiyet.Kadin, DateTime.Today, "Elazığ", anne.Tc.Deger, null);

        Assert.Throws<IOException>(() => m.IslemYap(islem, memur));

        // Olay işleyicisinin hatası işlemi yarıda bırakmamalı: bebek, kaydı ve işlem kaydı tam olmalı.
        Assert.NotNull(islem.OlusanVatandas);
        Assert.Same(islem.OlusanVatandas, m.Bul(islem.OlusanVatandas!.Tc.Deger));
        Assert.Equal(IslemTuru.Dogum, m.IslemKayitlari[^1].Tur);
    }
}
