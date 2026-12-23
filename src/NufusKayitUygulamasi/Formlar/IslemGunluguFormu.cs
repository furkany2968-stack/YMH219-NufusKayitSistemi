using DevExpress.XtraEditors;

namespace NufusKayitUygulamasi.Formlar;

/// <summary>İşlem kayıtları (islemler.csv) ve sistem günlüğü (sistem.log). En yeni kayıt en üstte.</summary>
public partial class IslemGunluguFormu : XtraForm
{
    public IslemGunluguFormu()
    {
        InitializeComponent();

        var islemler = Oturum.Mudurluk.IslemKayitlari.Select(k => new IslemSatiri(k)).ToList();
        islemler.Reverse();
        GridYardimcisi.Doldur(gridIslem, viewIslem, islemler);
        tabIslem.Text = $"İşlem Kayıtları ({islemler.Count})";

        var gunluk = Oturum.Gunluk.Oku().Select(k => new GunlukSatiri(k)).ToList();
        gunluk.Reverse();
        GridYardimcisi.Doldur(gridGunluk, viewGunluk, gunluk);
        tabGunluk.Text = $"Sistem Günlüğü ({gunluk.Count})";
    }
}
