using Nufus.Yardimcilar;

namespace NufusKutuphanesi.Tests;

public class MetinYardimcisiTestleri
{
    [Fact]
    public void BuyukHarf_Turkce()
    {
        Assert.Equal("İSTANBUL", MetinYardimcisi.BuyukHarf("istanbul"));
        Assert.Equal("ILGAZ", MetinYardimcisi.BuyukHarf("ılgaz"));
    }

    [Fact]
    public void IlkHarfBuyuk_FazlaBosluklariSiler()
    {
        Assert.Equal("Fırat Üniversitesi", MetinYardimcisi.IlkHarfBuyuk("  FIRAT   üniversitesi "));
    }

    [Fact]
    public void CsvTemizle()
    {
        Assert.Equal("a, b c", MetinYardimcisi.CsvTemizle(" a; b\r\nc "));
        Assert.Equal("", MetinYardimcisi.CsvTemizle(null));
    }

    [Theory]
    [InlineData("05321234567", true)]
    [InlineData("5321234567", false)]
    [InlineData("0532123456a", false)]
    public void Telefon(string t, bool beklenen)
    {
        Assert.Equal(beklenen, MetinYardimcisi.TelefonGecerliMi(t));
    }

    [Theory]
    [InlineData("ogrenci@firat.edu.tr", true)]
    [InlineData("gecersiz@", false)]
    [InlineData("bosluk var@x.com", false)]
    public void Eposta(string e, bool beklenen)
    {
        Assert.Equal(beklenen, MetinYardimcisi.EpostaGecerliMi(e));
    }
}
