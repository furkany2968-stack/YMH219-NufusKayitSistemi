using System.Security.Cryptography;
using System.Text;
using Nufus;
using Nufus.Hatalar;
using Nufus.Modeller;
using Nufus.Veri;

namespace NufusKutuphanesi.Tests;

/// <summary>Şifre özeti (PBKDF2) ve şifresiz CSV dışa aktarma testleri.</summary>
public class GuvenlikTestleri : IDisposable
{
    private readonly string klasor = Path.Combine(Path.GetTempPath(), "NufusGuvenlikTest_" + Guid.NewGuid().ToString("N"));

    public void Dispose()
    {
        if (Directory.Exists(klasor)) Directory.Delete(klasor, true);
    }

    /// <summary>Önceki sürümün özeti: tuzsuz SHA-256.</summary>
    internal static string EskiOzet(string sifre) => Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(sifre)));

    private static Personel EskiPersonel() => new Personel("mudur", "Veli", "Ak", Yetki.Mudur, EskiOzet("Gizli123"));

    [Fact]
    public void Ozetle_AyniSifre_HerSeferindeFarkliOzet()
    {
        string a = Personel.Ozetle("Gizli123"), b = Personel.Ozetle("Gizli123");
        Assert.NotEqual(a, b);
        Assert.True(new Personel("memur", "Ali", "Kaya", Yetki.Memur, a).SifreDogruMu("Gizli123"));
        Assert.True(new Personel("memur", "Ali", "Kaya", Yetki.Memur, b).SifreDogruMu("Gizli123"));
    }

    [Fact]
    public void GirisYap_EskiOzet_KabulEdilirVeYenilenir()
    {
        var m = new NufusMudurlugu();
        m.PersonelEkle(EskiPersonel());
        Personel? p = m.GirisYap("mudur", "Gizli123");
        Assert.NotNull(p);
        Assert.StartsWith("PBKDF2-SHA256$", p!.SifreOzeti);
        Assert.NotNull(m.GirisYap("mudur", "Gizli123"));
        Assert.Null(m.GirisYap("mudur", "gizli123"));
    }

    [Fact]
    public void GirisYap_YanlisSifre_EskiOzetDegismez()
    {
        var m = new NufusMudurlugu();
        Personel p = EskiPersonel();
        m.PersonelEkle(p);
        Assert.Null(m.GirisYap("mudur", "yanlis"));
        Assert.Equal(EskiOzet("Gizli123"), p.SifreOzeti);
    }

    [Theory]
    [InlineData("")]
    [InlineData("PBKDF2-SHA256$600000$tuz$ozet")]
    [InlineData("PBKDF2-SHA256$999999999$AAAAAAAAAAAAAAAAAAAAAA==$AAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAA=")]
    [InlineData("ZZZZZZZZZZZZZZZZZZZZZZZZZZZZZZZZZZZZZZZZZZZZZZZZZZZZZZZZZZZZZZZZ")]
    public void Personel_BozukOzet_Reddedilir(string ozet)
    {
        Assert.Throws<GecersizVeriHatasi>(() => new Personel("memur", "Ali", "Kaya", Yetki.Memur, ozet));
    }

    [Fact]
    public void DisaAktar_SifreOzetiIcermez_DigerVeriTam()
    {
        NufusMudurlugu m = new SahteVeriUretici(31).Uret(5);
        var depo = new CsvVeriDeposu(klasor);
        depo.DisaAktar(m);

        string[] satirlar = File.ReadAllLines(Path.Combine(klasor, CsvVeriDeposu.PersonelDosyasi));
        Assert.Equal("KullaniciAdi;Ad;Soyad;Yetki", satirlar[0]);
        Assert.Equal(m.Personeller.Count + 1, satirlar.Length);
        foreach (string dosya in Directory.GetFiles(klasor))
            foreach (Personel p in m.Personeller)
                Assert.DoesNotContain(p.SifreOzeti, File.ReadAllText(dosya));
        Assert.Equal(m.VatandasSayisi, depo.Yukle().VatandasSayisi);
    }
}
