using Nufus.Hatalar;
using Nufus.Modeller;

namespace NufusKutuphanesi.Tests;

public class VatandasTestleri
{
    // Veritabanı sütunlarına sığmayan değer daha girişte reddedilmeli; yoksa her kayıt denemesi başarısız olur.
    [Theory]
    [InlineData(41, 5, 5, 5)]
    [InlineData(5, 41, 5, 5)]
    [InlineData(5, 5, 61, 5)]
    [InlineData(5, 5, 5, 251)]
    public void Adres_SutunaSigmayanAlan_Reddedilir(int il, int ilce, int mahalle, int detay)
    {
        Assert.Throws<GecersizVeriHatasi>(() =>
            new Adres(new string('a', il), new string('b', ilce), new string('c', mahalle), new string('d', detay)));
    }

    [Fact]
    public void Adres_EnUzunAlanlar_Kabul()
    {
        var a = new Adres(new string('a', 40), new string('b', 40), new string('c', 60), new string('d', 250));
        Assert.Equal(60, a.Mahalle.Length);
        Assert.Equal(250, a.Detay.Length);
    }

    [Fact]
    public void Vatandas_SutunaSigmayanAlan_Reddedilir()
    {
        Vatandas v = Ornek.Vatandas();
        Assert.Throws<GecersizVeriHatasi>(() => v.Meslek = new string('m', 101));
        Assert.Throws<GecersizVeriHatasi>(() => v.DogumYeri = new string('y', 61));
        Assert.Throws<GecersizVeriHatasi>(() => v.Eposta = new string('e', 95) + "@a.com");
        v.Meslek = new string('m', 100);
        v.DogumYeri = new string('y', 60);
        Assert.Equal(100, v.Meslek.Length);
    }

    [Fact]
    public void Soyad_TurkceBuyukHarf()
    {
        Assert.Equal("IŞIK", Ornek.Vatandas(soyad: "ışık").Soyad);
        Assert.Equal("YİĞİT", Ornek.Vatandas(soyad: "yiğit").Soyad);
    }

    [Fact]
    public void Ad_IlkHarfleriBuyuk()
    {
        Assert.Equal("İsmail Hakkı", Ornek.Vatandas(ad: "  ismail   hakkı ").Ad);
    }

    [Theory]
    [InlineData("A")]
    [InlineData("Ali3")]
    [InlineData("")]
    [InlineData("Ali;Veli")]
    public void Ad_Gecersiz_Firlatir(string ad)
    {
        Assert.Throws<GecersizVeriHatasi>(() => Ornek.Vatandas(ad: ad));
    }

    [Fact]
    public void DogumTarihi_Gelecek_Firlatir()
    {
        Assert.Throws<GecersizVeriHatasi>(() => Ornek.Vatandas(dogum: DateTime.Today.AddDays(1)));
    }

    [Fact]
    public void DogumTarihi_1900Oncesi_Firlatir()
    {
        Assert.Throws<GecersizVeriHatasi>(() => Ornek.Vatandas(dogum: new DateTime(1899, 12, 31)));
    }

    [Fact]
    public void Meslek_Bos_Belirtilmedi()
    {
        var v = Ornek.Vatandas();
        v.Meslek = "   ";
        Assert.Equal("Belirtilmedi", v.Meslek);
        v.DogumYeri = "";
        Assert.Equal("Belirtilmedi", v.DogumYeri);
    }

    [Fact]
    public void YasHesapla_DogumGunuOncesi()
    {
        var v = Ornek.Vatandas(dogum: new DateTime(2000, 6, 15));
        Assert.Equal(25, v.YasHesapla(new DateTime(2026, 6, 14)));
        Assert.Equal(26, v.YasHesapla(new DateTime(2026, 6, 15)));
    }

    [Fact]
    public void YasHesapla_OlmusseOlumTarihindekiYas()
    {
        var v = Ornek.Vatandas(dogum: new DateTime(1950, 1, 1));
        v.OlumTarihi = new DateTime(2000, 1, 1);
        Assert.False(v.YasiyorMu);
        Assert.Equal(50, v.YasHesapla(new DateTime(2026, 1, 1)));
    }

    [Fact]
    public void Telefon_Gecersiz_Firlatir()
    {
        var v = Ornek.Vatandas();
        Assert.Throws<GecersizVeriHatasi>(() => v.Telefon = "12345");
        v.Telefon = "05321234567";
        Assert.Equal("05321234567", v.Telefon);
        v.Telefon = " ";
        Assert.Null(v.Telefon);
    }

    [Fact]
    public void Eposta_FoydekiKalip()
    {
        var v = Ornek.Vatandas();
        v.Eposta = "ayse.yilmaz@ornek.com";
        Assert.Equal("ayse.yilmaz@ornek.com", v.Eposta);
        Assert.Throws<GecersizVeriHatasi>(() => v.Eposta = "ayse@");
    }

    [Fact]
    public void AdresDetay_NoktaliVirgulTemizlenir()
    {
        Adres a = Ornek.Adres("No: 5; Daire 2");
        Assert.Equal("No: 5, Daire 2", a.Detay);
    }

    [Fact]
    public void Adres_BosAlan_Firlatir()
    {
        Assert.Throws<GecersizVeriHatasi>(() => new Adres("", "Merkez", "Cumhuriyet", "No 1"));
    }

    [Fact]
    public void Adres_Anahtar_BuyukKucukHarfDuyarsiz()
    {
        var a = new Adres("elazığ", "merkez", "cumhuriyet", "no 1");
        var b = new Adres("ELAZIĞ", "MERKEZ", "CUMHURİYET", "NO 1");
        Assert.Equal(a.Anahtar, b.Anahtar);
    }

    [Fact]
    public void Hane_OrtalamaVeEnYasli()
    {
        var hane = new Hane(Ornek.Adres());
        var anne = Ornek.Vatandas(dogum: new DateTime(1970, 1, 1));
        var cocuk = Ornek.Vatandas(ad: "Elif", dogum: new DateTime(2004, 1, 1));
        hane.UyeEkle(anne);
        hane.UyeEkle(cocuk);
        Assert.Equal(2, hane.Uyeler.Count);
        Assert.Same(anne, hane.EnYasli());
        double beklenen = (anne.YasHesapla() + cocuk.YasHesapla()) / 2.0;
        Assert.Equal(beklenen, hane.OrtalamaYas());
    }

    [Fact]
    public void Hane_Bos_Ortalama0()
    {
        var hane = new Hane(Ornek.Adres());
        Assert.Equal(0, hane.OrtalamaYas());
        Assert.Null(hane.EnYasli());
    }

    [Fact]
    public void Personel_SifreDogrulama()
    {
        var p = new Personel("memur", "Ali", "Kaya", Yetki.Memur, Personel.Ozetle("Gizli123"));
        Assert.True(p.SifreDogruMu("Gizli123"));
        Assert.False(p.SifreDogruMu("gizli123"));
        Assert.Equal("memur", p.Anahtar);
    }

    [Fact]
    public void StatikSayac_Artar()
    {
        int once = Kisi.OlusturulanNesneSayisi;
        Ornek.Vatandas();
        Assert.True(Kisi.OlusturulanNesneSayisi > once);
    }

    [Fact]
    public void ResitYasi_18()
    {
        Assert.Equal(18, Vatandas.ResitYasi);
    }

    [Fact]
    public void Dogrula_TutarsizlikBulur()
    {
        var v = Ornek.Vatandas();
        Assert.Empty(v.Dogrula());
        v.MedeniHal = MedeniHal.Evli; // eşi yok
        Assert.NotEmpty(v.Dogrula());
    }
}
