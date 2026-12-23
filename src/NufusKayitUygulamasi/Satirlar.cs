using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using Nufus.Modeller;
using IslemKaydi = Nufus.Islemler.Kayit;
using GunlukKaydi = Nufus.Gunluk.Kayit;

namespace NufusKayitUygulamasi;

/// <summary>
/// Tablolarda (GridControl) gösterilen satırlar. Sütun başlıkları [DisplayName] ile verilir;
/// asıl nesne [Browsable(false)] olduğu için sütun olarak görünmez.
/// </summary>
public class VatandasSatiri
{
    public VatandasSatiri(Vatandas v, string yakinlik = "")
    {
        Vatandas = v;
        Yakinlik = yakinlik;
    }

    [Browsable(false)]
    public Vatandas Vatandas { get; }

    [DisplayName("Yakınlık")]
    public string Yakinlik { get; }

    [DisplayName("T.C. Kimlik No")]
    public string Tc => Vatandas.Tc.Deger;

    [DisplayName("Adı")]
    public string Ad => Vatandas.Ad;

    [DisplayName("Soyadı")]
    public string Soyad => Vatandas.Soyad;

    [DisplayName("Cinsiyet")]
    public string Cinsiyet => EnumMetinleri.Metin(Vatandas.Cinsiyet);

    [DisplayName("Doğum Tarihi")]
    [DisplayFormat(DataFormatString = "dd.MM.yyyy")]
    public DateTime DogumTarihi => Vatandas.DogumTarihi;

    [DisplayName("Yaş")]
    public int Yas => Vatandas.YasHesapla();

    [DisplayName("Medeni Hal")]
    public string MedeniHal => EnumMetinleri.Metin(Vatandas.MedeniHal);

    [DisplayName("İl")]
    public string Il => Vatandas.Adres.Il;

    [DisplayName("İlçe")]
    public string Ilce => Vatandas.Adres.Ilce;

    [DisplayName("Durum")]
    public string Durum => Vatandas.YasiyorMu ? "Sağ" : $"Ölüm ({Vatandas.OlumTarihi:dd.MM.yyyy})";
}

public class IslemSatiri
{
    public IslemSatiri(IslemKaydi k) { Kayit = k; }

    [Browsable(false)]
    public IslemKaydi Kayit { get; }

    [DisplayName("Tarih")]
    [DisplayFormat(DataFormatString = "dd.MM.yyyy HH:mm")]
    public DateTime Tarih => Kayit.Tarih;

    [DisplayName("İşlem")]
    public string Tur => Kayit.TurMetni;

    [DisplayName("T.C. Kimlik No")]
    public string Tc => Kayit.Tc;

    [DisplayName("Açıklama")]
    public string Aciklama => Kayit.Aciklama;

    [DisplayName("Personel")]
    public string Personel => Kayit.Personel;
}

public class GunlukSatiri
{
    public GunlukSatiri(GunlukKaydi k) { Kayit = k; }

    [Browsable(false)]
    public GunlukKaydi Kayit { get; }

    [DisplayName("Tarih")]
    [DisplayFormat(DataFormatString = "dd.MM.yyyy HH:mm:ss")]
    public DateTime Tarih => Kayit.Tarih;

    [DisplayName("Seviye")]
    public string Seviye => Kayit.Seviye;

    [DisplayName("Mesaj")]
    public string Mesaj => Kayit.Mesaj;
}

/// <summary>Kimlik kartı sekmesindeki "Alan / Değer" satırları.</summary>
public class BilgiSatiri
{
    public BilgiSatiri(string alan, string? deger)
    {
        Alan = alan;
        Deger = string.IsNullOrEmpty(deger) ? "-" : deger;
    }

    [DisplayName("Alan")]
    public string Alan { get; }

    [DisplayName("Değer")]
    public string Deger { get; }
}
