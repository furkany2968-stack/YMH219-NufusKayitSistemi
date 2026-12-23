using DevExpress.XtraEditors;
using Nufus.Modeller;
using Nufus.Veri;

namespace NufusKayitUygulamasi.Kontroller;

/// <summary>
/// İl / ilçe / mahalle / açık adres giriş kontrolü (yeni kayıt ve adres değişikliği formlarında ortak).
/// İl seçilince ilçe listesi o ile göre dolar (Hafta 4: düzensiz dizi Ilceler[i]).
/// </summary>
public partial class AdresGirisi : XtraUserControl
{
    public AdresGirisi()
    {
        InitializeComponent();
        cmbIl.Properties.Items.AddRange(SahteVeriKaynaklari.Iller);
        cmbMahalle.Properties.Items.AddRange(SahteVeriKaynaklari.Mahalleler);
    }

    /// <summary>Girilen değerlerden Adres nesnesi oluşturur; eksik alan varsa GecersizVeriHatasi fırlatır.</summary>
    public Adres AdresAl()
    {
        return new Adres(cmbIl.Text, cmbIlce.Text, cmbMahalle.Text, txtDetay.Text);
    }

    public void AdresYaz(Adres adres)
    {
        if (adres.BilinmiyorMu) return;
        cmbIl.Text = adres.Il;
        cmbIlce.Text = adres.Ilce;
        cmbMahalle.Text = adres.Mahalle;
        txtDetay.Text = adres.Detay;
    }

    private void cmbIl_TextChanged(object? sender, EventArgs e)
    {
        cmbIlce.Properties.Items.Clear();
        int i = Array.IndexOf(SahteVeriKaynaklari.Iller, cmbIl.Text);
        if (i >= 0)
            cmbIlce.Properties.Items.AddRange(SahteVeriKaynaklari.Ilceler[i]);
    }
}
