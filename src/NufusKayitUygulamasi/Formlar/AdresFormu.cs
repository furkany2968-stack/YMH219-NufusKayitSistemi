using DevExpress.XtraEditors;
using Nufus.Islemler;
using Nufus.Modeller;

namespace NufusKayitUygulamasi.Formlar;

/// <summary>Adres değişikliği. İstenirse aynı hanede yaşayan herkes birlikte taşınır.</summary>
public partial class AdresFormu : XtraForm
{
    public AdresFormu(Vatandas? onSecili = null)
    {
        InitializeComponent();
        if (onSecili != null) tcKisi.Secili = onSecili;
    }

    public Vatandas? Sonuc { get; private set; }

    private void tcKisi_SecimDegisti(object? sender, EventArgs e)
    {
        Vatandas? v = tcKisi.Secili;
        if (v == null)
        {
            lblMevcut.Text = "";
            chkHane.Text = "Hanedeki diğer kişileri de taşı";
            return;
        }
        lblMevcut.Text = "Mevcut adres: " + v.Adres;
        int digerleri = Oturum.Mudurluk.HaneGetir(v).Uyeler.Count - 1;
        chkHane.Text = $"Hanedeki diğer {digerleri} kişiyi de taşı";
        chkHane.Enabled = digerleri > 0;
        chkHane.Checked = digerleri > 0;
    }

    private void btnKaydet_Click(object? sender, EventArgs e)
    {
        Vatandas? v = tcKisi.Secili;
        if (v == null)
        {
            Mesaj.Uyari("Kişi seçilmelidir.");
            return;
        }
        try
        {
            Adres yeni = adresGirisi.AdresAl();
            List<Vatandas> tasinacaklar = chkHane.Checked
                ? new List<Vatandas>(Oturum.Mudurluk.HaneGetir(v).Uyeler)
                : new List<Vatandas> { v };

            // Önce herkes için doğrulama yapılır; biri bile uygun değilse kimse taşınmaz.
            var islemler = tasinacaklar.ConvertAll(k => new AdresDegisikligiIslemi(k.Tc.Deger, yeni));
            foreach (Vatandas k in tasinacaklar)
                if (!k.YasiyorMu)
                    throw new Nufus.Hatalar.GecersizIslemHatasi($"{k.TamAd()} vefat etmiş; adresi değiştirilemez.");
            foreach (AdresDegisikligiIslemi islem in islemler)
                Oturum.Mudurluk.IslemYap(islem, Oturum.Yapan);

            Sonuc = v;
            Mesaj.Bilgi($"{tasinacaklar.Count} kişinin adresi güncellendi.\nYeni adres: {yeni}", "Adres Değişikliği");
            DialogResult = DialogResult.OK;
            Close();
        }
        catch (Exception ex)
        {
            Mesaj.Hata(ex);
        }
    }
}
