using DevExpress.XtraEditors;
using Nufus.Islemler;
using Nufus.Modeller;

namespace NufusKayitUygulamasi.Formlar;

/// <summary>Doğum bildirimi: anne (zorunlu), baba (isteğe bağlı), bebeğin bilgileri.</summary>
public partial class DogumFormu : XtraForm
{
    public DogumFormu(Vatandas? onSecili = null)
    {
        InitializeComponent();
        tcBaba.BosMetni = "Boş bırakılabilir; boşsa soyadı anneden alınır.";
        cmbCinsiyet.SelectedIndex = 0;
        dtTarih.DateTime = DateTime.Today;
        dtTarih.Properties.MaxValue = DateTime.Today;

        if (onSecili != null && onSecili.Cinsiyet == Cinsiyet.Kadin)
            tcAnne.Secili = onSecili;
        else if (onSecili != null)
            tcBaba.Secili = onSecili;
    }

    public Vatandas? Sonuc { get; private set; }

    private void tcAnne_SecimDegisti(object? sender, EventArgs e)
    {
        Vatandas? anne = tcAnne.Secili;
        if (anne == null) return;
        // Annenin eşi kayıtlıysa baba olarak önerilir.
        Vatandas? es = Oturum.Mudurluk.Es(anne);
        if (tcBaba.Secili == null && es != null && es.Cinsiyet == Cinsiyet.Erkek)
            tcBaba.Secili = es;
        if (txtDogumYeri.Text.Trim().Length == 0 && !anne.Adres.BilinmiyorMu)
            txtDogumYeri.Text = anne.Adres.Il;
    }

    private void btnKaydet_Click(object? sender, EventArgs e)
    {
        Vatandas? anne = tcAnne.Secili;
        if (anne == null)
        {
            Mesaj.Uyari("Anne seçilmelidir.");
            return;
        }
        try
        {
            var islem = new DogumIslemi(txtAd.Text, cmbCinsiyet.SelectedIndex == 1 ? Cinsiyet.Kadin : Cinsiyet.Erkek,
                                        dtTarih.DateTime.Date, txtDogumYeri.Text, anne.Tc.Deger, tcBaba.Secili?.Tc.Deger);
            Oturum.Mudurluk.IslemYap(islem, Oturum.Yapan);
            Sonuc = islem.OlusanVatandas;
            Mesaj.Bilgi($"Doğum kaydı yapıldı.\n\n{Sonuc!.TamAd()}\nT.C. Kimlik No: {Sonuc.Tc}", "Doğum");
            DialogResult = DialogResult.OK;
            Close();
        }
        catch (Exception ex)
        {
            Mesaj.Hata(ex);
        }
    }
}
