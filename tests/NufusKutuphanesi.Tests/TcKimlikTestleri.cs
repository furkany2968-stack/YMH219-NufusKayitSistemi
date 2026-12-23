using Nufus.Hatalar;
using Nufus.Modeller;

namespace NufusKutuphanesi.Tests;

public class TcKimlikTestleri
{
    [Fact]
    public void GecerliMi_BilinenGecerliNumara()
    {
        Assert.True(TcKimlik.GecerliMi("10000000146"));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("01234567890")]   // 0 ile başlayamaz
    [InlineData("1000000014")]    // 10 hane
    [InlineData("10000000147")]   // son hane yanlış
    [InlineData("10000000156")]   // 10. hane yanlış
    [InlineData("1000000014a")]   // harf
    [InlineData(" 10000000146")]  // boşluk
    public void GecerliMi_Gecersizler(string? deger)
    {
        Assert.False(TcKimlik.GecerliMi(deger));
    }

    [Fact]
    public void Uret_HerZamanGecerli()
    {
        var rnd = new Random(1);
        for (int i = 0; i < 1000; i++)
        {
            TcKimlik tc = TcKimlik.Uret(rnd);
            Assert.True(TcKimlik.GecerliMi(tc.Deger), tc.Deger);
        }
    }

    [Fact]
    public void Esitlik_Operatorleri()
    {
        var a = new TcKimlik("10000000146");
        var b = new TcKimlik("10000000146");
        var c = TcKimlik.Uret(new Random(5));
        Assert.True(a == b);
        Assert.False(a != b);
        Assert.True(a != c);
        Assert.Equal(a.GetHashCode(), b.GetHashCode());
        Assert.Equal("10000000146", a.ToString());
    }

    [Fact]
    public void Ctor_Gecersiz_Firlatir()
    {
        Assert.Throws<GecersizTcKimlikHatasi>(() => new TcKimlik("123"));
    }

    [Fact]
    public void TryParse_GecerliVeGecersiz()
    {
        Assert.True(TcKimlik.TryParse("10000000146", out TcKimlik tc));
        Assert.Equal("10000000146", tc.Deger);
        Assert.False(TcKimlik.TryParse("12345678901", out _));
    }
}
