using DevExpress.XtraEditors;
using Nufus.Islemler;
using Nufus.Modeller;

namespace NufusKayitUygulamasi.Formlar;

/// <summary>Evlilik kaydı: iki kişi ve evlilik tarihi. Kurallar EvlilikIslemi.Dogrula içindedir.</summary>
public partial class EvlilikFormu : XtraForm
{
    public EvlilikFormu(Vatandas? onSecili = null)
    {
        InitializeComponent();
        dtTarih.DateTime = DateTime.Today;
        dtTarih.Properties.MaxValue = DateTime.Today;
        if (onSecili != null) tcKisi1.Secili = onSecili;
    }

    public Vatandas? Sonuc { get; private set; }

    private void Secim_Degisti(object? sender, EventArgs e)
    {
        Vatandas? a = tcKisi1.Secili, b = tcKisi2.Secili;
        if (a == null || b == null || a.Cinsiyet == b.Cinsiyet)
        {
            lblOnizleme.Text = "";
            return;
        }
        Vatandas erkek = a.Cinsiyet == Cinsiyet.Erkek ? a : b;
        Vatandas kadin = a.Cinsiyet == Cinsiyet.Kadin ? a : b;
        lblOnizleme.Text = $"Evlilikten sonra {kadin.Ad} {erkek.Soyad} soyadını alacak (önceki soyadı {kadin.Soyad} saklanır).";
    }

    private void btnKaydet_Click(object? sender, EventArgs e)
    {
        Vatandas? a = tcKisi1.Secili, b = tcKisi2.Secili;
        if (a == null || b == null)
        {
            Mesaj.Uyari("İki kişi de seçilmelidir.");
            return;
        }
        try
        {
            Oturum.Mudurluk.IslemYap(new EvlilikIslemi(a.Tc.Deger, b.Tc.Deger, dtTarih.DateTime.Date), Oturum.Yapan);
            Sonuc = a;
            Mesaj.Bilgi($"Evlilik kaydı yapıldı:\n{a.TamAd()} ile {b.TamAd()}", "Evlilik");
            DialogResult = DialogResult.OK;
            Close();
        }
        catch (Exception ex)
        {
            Mesaj.Hata(ex);
        }
    }
}
