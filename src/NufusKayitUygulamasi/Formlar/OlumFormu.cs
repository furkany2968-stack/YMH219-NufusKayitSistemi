using DevExpress.XtraEditors;
using Nufus.Islemler;
using Nufus.Modeller;

namespace NufusKayitUygulamasi.Formlar;

/// <summary>Ölüm bildirimi. Geri alınamayan bir işlem olduğu için kaydetmeden önce onay istenir.</summary>
public partial class OlumFormu : XtraForm
{
    public OlumFormu(Vatandas? onSecili = null)
    {
        InitializeComponent();
        dtTarih.DateTime = DateTime.Today;
        dtTarih.Properties.MaxValue = DateTime.Today;
        if (onSecili != null) tcKisi.Secili = onSecili;
    }

    public Vatandas? Sonuc { get; private set; }

    private void btnKaydet_Click(object? sender, EventArgs e)
    {
        Vatandas? v = tcKisi.Secili;
        if (v == null)
        {
            Mesaj.Uyari("Kişi seçilmelidir.");
            return;
        }
        if (!Mesaj.Onay($"{v.TamAd()} ({v.Tc}) için {dtTarih.DateTime:dd.MM.yyyy} tarihli ölüm kaydı yapılacak.\n" +
                        "Bu işlem geri alınamaz. Onaylıyor musunuz?", "Ölüm Bildirimi"))
            return;
        try
        {
            Oturum.Mudurluk.IslemYap(new OlumIslemi(v.Tc.Deger, dtTarih.DateTime.Date), Oturum.Yapan);
            Sonuc = v;
            DialogResult = DialogResult.OK;
            Close();
        }
        catch (Exception ex)
        {
            Mesaj.Hata(ex);
        }
    }
}
