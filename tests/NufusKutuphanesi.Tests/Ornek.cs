using Nufus.Modeller;

namespace NufusKutuphanesi.Tests;

/// <summary>Testlerde kısa yoldan geçerli nesne üretmek için yardımcı.</summary>
internal static class Ornek
{
    private static readonly Random rnd = new Random(42);

    public static Adres Adres(string detay = "Atatürk Cad. No: 1") =>
        new Adres("Elazığ", "Merkez", "Cumhuriyet", detay);

    public static Vatandas Vatandas(string ad = "Ayşe", string soyad = "Yılmaz",
        Cinsiyet cinsiyet = Cinsiyet.Kadin, DateTime? dogum = null, Adres? adres = null)
    {
        return new Vatandas(TcKimlik.Uret(rnd), ad, soyad, cinsiyet,
            dogum ?? new DateTime(1990, 5, 10), "Elazığ", adres ?? Adres());
    }
}
