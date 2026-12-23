namespace Nufus.Modeller
{
    // Hafta 9: arayüzler (interface). Gövde içermez; uygulayan sınıf doldurur.

    /// <summary>Depo&lt;T&gt; içinde benzersiz anahtarla saklanabilen kayıtlar.</summary>
    public interface IAnahtarli
    {
        string Anahtar { get; }
    }

    /// <summary>Kendi tutarlılığını denetleyebilen nesneler. Boş liste = sorun yok.</summary>
    public interface IDogrulanabilir
    {
        List<string> Dogrula();
    }

    /// <summary>Metin olarak yazdırılabilen belgeler.</summary>
    public interface IYazdirilabilir
    {
        string Baslik { get; }
        string MetinOlarakAl();
    }
}
