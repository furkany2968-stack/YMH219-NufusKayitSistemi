using Nufus;
using Nufus.Hatalar;
using Nufus.Islemler;
using Nufus.Modeller;

namespace NufusKutuphanesi.Tests;

public class IslemTestleri
{
    private readonly NufusMudurlugu m = new NufusMudurlugu(tohum: 7);
    private readonly Personel memur = new Personel("memur", "Ali", "Kaya", Yetki.Memur, Personel.Ozetle("x"));

    private Vatandas Ekle(string ad, string soyad, Cinsiyet c, int yil, Adres? adres = null)
    {
        var v = Ornek.Vatandas(ad, soyad, c, new DateTime(yil, 3, 1), adres);
        m.VatandasEkle(v);
        return v;
    }

    private (Vatandas erkek, Vatandas kadin) Evlendir(int erkekYil = 1985, int kadinYil = 1987)
    {
        var e = Ekle("Ahmet", "Kaya", Cinsiyet.Erkek, erkekYil);
        var k = Ekle("Ayşe", "Yılmaz", Cinsiyet.Kadin, kadinYil);
        m.IslemYap(new EvlilikIslemi(e.Tc.Deger, k.Tc.Deger, new DateTime(2010, 6, 1)), memur);
        return (e, k);
    }

    // ---------- Doğum ----------

    [Fact]
    public void Dogum_SoyadBabadanAdresAnneden()
    {
        var anne = Ekle("Zeynep", "Ak", Cinsiyet.Kadin, 1990, Ornek.Adres("No 1"));
        var baba = Ekle("Murat", "Demir", Cinsiyet.Erkek, 1988, Ornek.Adres("No 2"));
        var islem = new DogumIslemi("Elif", Cinsiyet.Kadin, DateTime.Today.AddDays(-10), "Elazığ", anne.Tc.Deger, baba.Tc.Deger);

        m.IslemYap(islem, memur);

        Vatandas bebek = islem.OlusanVatandas!;
        Assert.Equal("DEMİR", bebek.Soyad);
        Assert.Equal(anne.Adres.Anahtar, bebek.Adres.Anahtar);
        Assert.Equal(anne.Tc.Deger, bebek.AnneTc);
        Assert.Equal(baba.Tc.Deger, bebek.BabaTc);
        Assert.Same(bebek, m[bebek.Tc.Deger]);
        Assert.Contains(bebek, m.Cocuklar(anne));
        Assert.Contains(bebek, m.Cocuklar(baba));
        Assert.Equal(MedeniHal.Bekar, bebek.MedeniHal);
    }

    [Fact]
    public void Dogum_BabasizSoyadAnneden()
    {
        var anne = Ekle("Zeynep", "Ak", Cinsiyet.Kadin, 1990);
        var islem = new DogumIslemi("Can", Cinsiyet.Erkek, DateTime.Today, "Elazığ", anne.Tc.Deger, null);
        m.IslemYap(islem, memur);
        Assert.Equal("AK", islem.OlusanVatandas!.Soyad);
        Assert.Null(islem.OlusanVatandas.BabaTc);
    }

    [Fact]
    public void Dogum_AnneErkek_Hata()
    {
        var erkek = Ekle("Murat", "Demir", Cinsiyet.Erkek, 1988);
        Assert.Throws<GecersizIslemHatasi>(() =>
            m.IslemYap(new DogumIslemi("Elif", Cinsiyet.Kadin, DateTime.Today, "Elazığ", erkek.Tc.Deger, null), memur));
    }

    [Fact]
    public void Dogum_AnneOlu_Hata()
    {
        var anne = Ekle("Zeynep", "Ak", Cinsiyet.Kadin, 1980);
        anne.OlumTarihi = new DateTime(2020, 1, 1);
        Assert.Throws<GecersizIslemHatasi>(() =>
            m.IslemYap(new DogumIslemi("Elif", Cinsiyet.Kadin, new DateTime(2022, 1, 1), "Elazığ", anne.Tc.Deger, null), memur));
    }

    [Fact]
    public void Dogum_Gelecek_Hata()
    {
        var anne = Ekle("Zeynep", "Ak", Cinsiyet.Kadin, 1990);
        Assert.Throws<GecersizIslemHatasi>(() =>
            m.IslemYap(new DogumIslemi("Elif", Cinsiyet.Kadin, DateTime.Today.AddDays(1), "Elazığ", anne.Tc.Deger, null), memur));
    }

    [Fact]
    public void Dogum_AnneCokGenc_Hata()
    {
        var anne = Ornek.Vatandas("Zeynep", "Ak", Cinsiyet.Kadin, DateTime.Today.AddYears(-12));
        m.VatandasEkle(anne);
        Assert.Throws<GecersizIslemHatasi>(() =>
            m.IslemYap(new DogumIslemi("Elif", Cinsiyet.Kadin, DateTime.Today, "Elazığ", anne.Tc.Deger, null), memur));
    }

    [Fact]
    public void Dogum_AnneYok_VatandasBulunamadi()
    {
        Assert.Throws<VatandasBulunamadiHatasi>(() =>
            m.IslemYap(new DogumIslemi("Elif", Cinsiyet.Kadin, DateTime.Today, "Elazığ", "10000000146", null), memur));
    }

    [Fact]
    public void Dogum_GecersizAd_HicbirSeyEklenmez()
    {
        var anne = Ekle("Zeynep", "Ak", Cinsiyet.Kadin, 1990);
        int kisiOnce = m.VatandasSayisi;
        int kayitOnce = m.IslemKayitlari.Count;
        Assert.Throws<GecersizVeriHatasi>(() =>
            m.IslemYap(new DogumIslemi("E1if", Cinsiyet.Kadin, DateTime.Today, "Elazığ", anne.Tc.Deger, null), memur));
        Assert.Equal(kisiOnce, m.VatandasSayisi);
        Assert.Equal(kayitOnce, m.IslemKayitlari.Count);
    }

    // ---------- Evlilik ----------

    [Fact]
    public void Evlilik_Basarili_SoyadDegisir()
    {
        var (e, k) = Evlendir();
        Assert.Equal(MedeniHal.Evli, e.MedeniHal);
        Assert.Equal(MedeniHal.Evli, k.MedeniHal);
        Assert.Equal(k.Tc.Deger, e.EsTc);
        Assert.Equal(e.Tc.Deger, k.EsTc);
        Assert.Equal("KAYA", k.Soyad);
        Assert.Equal("YILMAZ", k.KizlikSoyadi);
        Assert.Null(e.KizlikSoyadi);
        Assert.Same(k, m.Es(e));
    }

    [Fact]
    public void Evlilik_ResitDegil_Hata()
    {
        var e = Ekle("Ahmet", "Kaya", Cinsiyet.Erkek, 1990);
        var k = Ornek.Vatandas("Ayşe", "Yılmaz", Cinsiyet.Kadin, DateTime.Today.AddYears(-17));
        m.VatandasEkle(k);
        Assert.Throws<GecersizIslemHatasi>(() => m.IslemYap(new EvlilikIslemi(e.Tc.Deger, k.Tc.Deger, DateTime.Today), memur));
    }

    [Fact]
    public void Evlilik_AyniCinsiyet_Hata()
    {
        var a = Ekle("Ahmet", "Kaya", Cinsiyet.Erkek, 1990);
        var b = Ekle("Mehmet", "Ak", Cinsiyet.Erkek, 1990);
        Assert.Throws<GecersizIslemHatasi>(() => m.IslemYap(new EvlilikIslemi(a.Tc.Deger, b.Tc.Deger, DateTime.Today), memur));
    }

    [Fact]
    public void Evlilik_Kardes_Hata()
    {
        var anne = Ekle("Fatma", "Kaya", Cinsiyet.Kadin, 1960);
        var a = Ekle("Ahmet", "Kaya", Cinsiyet.Erkek, 1990);
        var b = Ekle("Elif", "Kaya", Cinsiyet.Kadin, 1992);
        a.AnneTc = anne.Tc.Deger;
        b.AnneTc = anne.Tc.Deger;
        Assert.True(m.YakinAkrabaMi(a, b));
        Assert.Contains(b, m.Kardesler(a));
        Assert.Throws<GecersizIslemHatasi>(() => m.IslemYap(new EvlilikIslemi(a.Tc.Deger, b.Tc.Deger, DateTime.Today), memur));
    }

    [Fact]
    public void Evlilik_EbeveynCocuk_Hata()
    {
        var anne = Ekle("Fatma", "Kaya", Cinsiyet.Kadin, 1960);
        var ogul = Ekle("Ahmet", "Kaya", Cinsiyet.Erkek, 1990);
        ogul.AnneTc = anne.Tc.Deger;
        Assert.Throws<GecersizIslemHatasi>(() => m.IslemYap(new EvlilikIslemi(ogul.Tc.Deger, anne.Tc.Deger, DateTime.Today), memur));
    }

    [Fact]
    public void Evlilik_AmcaYegen_Hata()
    {
        var dede = Ekle("Hasan", "Kaya", Cinsiyet.Erkek, 1930);
        var baba = Ekle("Ali", "Kaya", Cinsiyet.Erkek, 1960);
        var hala = Ekle("Emine", "Kaya", Cinsiyet.Kadin, 1965);
        var yegen = Ekle("Mert", "Kaya", Cinsiyet.Erkek, 1990);
        baba.BabaTc = dede.Tc.Deger;
        hala.BabaTc = dede.Tc.Deger;
        yegen.BabaTc = baba.Tc.Deger;
        Assert.True(m.YakinAkrabaMi(hala, yegen));
        Assert.True(m.YakinAkrabaMi(dede, yegen)); // büyükbaba - torun
        Assert.Throws<GecersizIslemHatasi>(() => m.IslemYap(new EvlilikIslemi(yegen.Tc.Deger, hala.Tc.Deger, DateTime.Today), memur));
    }

    [Fact]
    public void Evlilik_ZatenEvli_Hata()
    {
        var (e, _) = Evlendir();
        var baska = Ekle("Elif", "Su", Cinsiyet.Kadin, 1990);
        Assert.Throws<GecersizIslemHatasi>(() => m.IslemYap(new EvlilikIslemi(e.Tc.Deger, baska.Tc.Deger, DateTime.Today), memur));
    }

    [Fact]
    public void Evlilik_Kendisi_Hata()
    {
        var e = Ekle("Ahmet", "Kaya", Cinsiyet.Erkek, 1990);
        Assert.Throws<GecersizIslemHatasi>(() => m.IslemYap(new EvlilikIslemi(e.Tc.Deger, e.Tc.Deger, DateTime.Today), memur));
    }

    [Fact]
    public void Evlilik_Olu_Hata()
    {
        var e = Ekle("Ahmet", "Kaya", Cinsiyet.Erkek, 1950);
        var k = Ekle("Ayşe", "Yılmaz", Cinsiyet.Kadin, 1955);
        e.OlumTarihi = new DateTime(2020, 1, 1);
        Assert.Throws<GecersizIslemHatasi>(() => m.IslemYap(new EvlilikIslemi(e.Tc.Deger, k.Tc.Deger, DateTime.Today), memur));
    }

    [Fact]
    public void Evlilik_DulKadinTekrarEvlenir_KizlikSoyadiKorunur()
    {
        var (e, k) = Evlendir();
        m.IslemYap(new OlumIslemi(e.Tc.Deger, new DateTime(2020, 1, 1)), memur);
        var yeni = Ekle("Kemal", "Öz", Cinsiyet.Erkek, 1984);
        m.IslemYap(new EvlilikIslemi(yeni.Tc.Deger, k.Tc.Deger, new DateTime(2022, 1, 1)), memur);
        Assert.Equal("ÖZ", k.Soyad);
        Assert.Equal("YILMAZ", k.KizlikSoyadi);
    }

    // ---------- Boşanma ----------

    [Fact]
    public void Bosanma_SoyadGeriDoner()
    {
        var (e, k) = Evlendir();
        m.IslemYap(new BosanmaIslemi(k.Tc.Deger, DateTime.Today), memur);
        Assert.Equal(MedeniHal.Bosanmis, e.MedeniHal);
        Assert.Equal(MedeniHal.Bosanmis, k.MedeniHal);
        Assert.Null(e.EsTc);
        Assert.Null(k.EsTc);
        Assert.Equal("YILMAZ", k.Soyad);
        Assert.Null(k.KizlikSoyadi);
        Assert.Empty(e.Dogrula());
        Assert.Empty(k.Dogrula());
    }

    [Fact]
    public void Bosanma_Bekar_Hata()
    {
        var e = Ekle("Ahmet", "Kaya", Cinsiyet.Erkek, 1990);
        Assert.Throws<GecersizIslemHatasi>(() => m.IslemYap(new BosanmaIslemi(e.Tc.Deger, DateTime.Today), memur));
    }

    // ---------- Ölüm ----------

    [Fact]
    public void Olum_EsDulOlur()
    {
        var (e, k) = Evlendir();
        m.IslemYap(new OlumIslemi(e.Tc.Deger, new DateTime(2024, 2, 2)), memur);
        Assert.False(e.YasiyorMu);
        Assert.Equal(new DateTime(2024, 2, 2), e.OlumTarihi);
        Assert.Equal(MedeniHal.Dul, k.MedeniHal);
        Assert.Null(k.EsTc);
        Assert.Equal(k.Tc.Deger, e.EsTc); // ölen kişinin kaydında eşi kalır
        Assert.Empty(e.Dogrula());
        Assert.Empty(k.Dogrula());
    }

    [Fact]
    public void Olum_IkinciKez_Hata()
    {
        var e = Ekle("Ahmet", "Kaya", Cinsiyet.Erkek, 1950);
        m.IslemYap(new OlumIslemi(e.Tc.Deger, new DateTime(2020, 1, 1)), memur);
        Assert.Throws<GecersizIslemHatasi>(() => m.IslemYap(new OlumIslemi(e.Tc.Deger, new DateTime(2021, 1, 1)), memur));
    }

    [Fact]
    public void Olum_DogumdanOnce_Hata()
    {
        var e = Ekle("Ahmet", "Kaya", Cinsiyet.Erkek, 1950);
        Assert.Throws<GecersizIslemHatasi>(() => m.IslemYap(new OlumIslemi(e.Tc.Deger, new DateTime(1949, 1, 1)), memur));
    }

    [Fact]
    public void Olum_Gelecek_Hata()
    {
        var e = Ekle("Ahmet", "Kaya", Cinsiyet.Erkek, 1950);
        Assert.Throws<GecersizIslemHatasi>(() => m.IslemYap(new OlumIslemi(e.Tc.Deger, DateTime.Today.AddDays(1)), memur));
    }

    // ---------- Adres ----------

    [Fact]
    public void Adres_Olu_Hata()
    {
        var e = Ekle("Ahmet", "Kaya", Cinsiyet.Erkek, 1950);
        m.IslemYap(new OlumIslemi(e.Tc.Deger, new DateTime(2020, 1, 1)), memur);
        Assert.Throws<GecersizIslemHatasi>(() => m.IslemYap(new AdresDegisikligiIslemi(e.Tc.Deger, Ornek.Adres("No 99")), memur));
    }

    [Fact]
    public void Adres_AyniAdres_Hata()
    {
        var e = Ekle("Ahmet", "Kaya", Cinsiyet.Erkek, 1950, Ornek.Adres("No 5"));
        Assert.Throws<GecersizIslemHatasi>(() => m.IslemYap(new AdresDegisikligiIslemi(e.Tc.Deger, Ornek.Adres("no 5")), memur));
    }

    [Fact]
    public void Adres_HaneDegisir()
    {
        var a = Ekle("Ahmet", "Kaya", Cinsiyet.Erkek, 1980, Ornek.Adres("No 5"));
        var b = Ekle("Elif", "Kaya", Cinsiyet.Kadin, 1982, Ornek.Adres("No 5"));
        Assert.Equal(2, m.HaneGetir(a).Uyeler.Count);

        m.IslemYap(new AdresDegisikligiIslemi(b.Tc.Deger, Ornek.Adres("No 7")), memur);

        Assert.Single(m.HaneGetir(a).Uyeler);
        Assert.Single(m.HaneGetir(b).Uyeler);
        Assert.Equal("No 7", b.Adres.Detay);
    }
}
