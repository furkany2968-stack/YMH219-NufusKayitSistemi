using Nufus.Hatalar;
using Nufus.Modeller;
using Nufus.Veri;

namespace NufusKutuphanesi.Tests;

public class DepoTestleri
{
    [Fact]
    public void Ekle_OlayTetiklenir_IkiDinleyici()
    {
        var depo = new Depo<Vatandas>();
        var bildirilenler = new List<string>();
        int sayac = 0;
        depo.ElemanEklendi += v => bildirilenler.Add(v.Anahtar);   // 1. dinleyici
        depo.ElemanEklendi += v => sayac++;                         // 2. dinleyici (çoklu temsilci)

        var v1 = Ornek.Vatandas();
        depo.Ekle(v1);

        Assert.Single(bildirilenler);
        Assert.Equal(v1.Anahtar, bildirilenler[0]);
        Assert.Equal(1, sayac);
        Assert.Equal(1, depo.Sayi);
    }

    [Fact]
    public void Ekle_Ayni_Firlatir()
    {
        var depo = new Depo<Vatandas>();
        var v = Ornek.Vatandas();
        depo.Ekle(v);
        Assert.Throws<KayitZatenVarHatasi>(() => depo.Ekle(v));
        Assert.Equal(1, depo.Sayi);
    }

    [Fact]
    public void Getir_Yok_Firlatir()
    {
        var depo = new Depo<Vatandas>();
        Assert.Throws<KayitBulunamadiHatasi>(() => depo.Getir("10000000146"));
        Assert.False(depo.TryGetir("10000000146", out var yok));
        Assert.Null(yok);
        Assert.False(depo.VarMi("10000000146"));
    }

    [Fact]
    public void Sil_OlayVeSayi()
    {
        var depo = new Depo<Vatandas>();
        var v1 = Ornek.Vatandas();
        var v2 = Ornek.Vatandas();
        depo.Ekle(v1);
        depo.Ekle(v2);
        Vatandas? silinen = null;
        depo.ElemanSilindi += v => silinen = v;

        depo.Sil(v1.Anahtar);

        Assert.Same(v1, silinen);
        Assert.Equal(1, depo.Sayi);
        Assert.False(depo.VarMi(v1.Anahtar));
        Assert.Throws<KayitBulunamadiHatasi>(() => depo.Sil(v1.Anahtar));
    }

    [Fact]
    public void Tumu_EklemeSirasi()
    {
        var depo = new Depo<Vatandas>();
        var liste = new[] { Ornek.Vatandas(), Ornek.Vatandas(), Ornek.Vatandas() };
        foreach (var v in liste) depo.Ekle(v);
        Assert.Equal(liste, depo.Tumu());
        depo.Temizle();
        Assert.Equal(0, depo.Sayi);
    }
}
