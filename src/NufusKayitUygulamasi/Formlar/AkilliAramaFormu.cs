using DevExpress.XtraEditors;
using Nufus.AkilliArama;
using Nufus.Hatalar;

namespace NufusKayitUygulamasi.Formlar;

/// <summary>
/// Yapay zekâ ile arama: Türkçe cümle filtreye çevrilir. Aramayı program yapar;
/// yapay zekâ kayıtları görmez ve değiştiremez.
/// </summary>
public partial class AkilliAramaFormu : XtraForm
{
    private CancellationTokenSource? iptal;

    public AkilliAramaFormu()
    {
        InitializeComponent();
        txtCumle.Properties.MaxLength = GeminiAramaCevirici.EnUzunCumle;
    }

    /// <summary>Arama başarılıysa uygulanacak filtre.</summary>
    public AramaFiltresi? Sonuc { get; private set; }

    private async void btnAra_Click(object? sender, EventArgs e)
    {
        // Beklerken pencere donmasın diye async; Vazgeç isteği iptal eder.
        using var kaynak = new CancellationTokenSource();
        iptal = kaynak;
        Bekliyor(true);
        try
        {
            AramaFiltresi filtre = await Oturum.AramaCevirici.CevirAsync(txtCumle.Text, kaynak.Token);
            if (IsDisposed || kaynak.IsCancellationRequested) return;
            if (filtre.BosMu)
            {
                HataYaz(filtre.Anlasilmayan == null
                    ? "Cümlede aranacak bir ölçüt bulunamadı."
                    : $"Bu ölçütle arama yapılamıyor: {filtre.Anlasilmayan}");
                return;
            }
            Sonuc = filtre;
            DialogResult = DialogResult.OK;
            Close();
        }
        catch (OperationCanceledException)
        {
            // kullanıcı vazgeçti
        }
        catch (YapayZekaHatasi ex)
        {
            if (!IsDisposed) HataYaz(ex.Message);
        }
        catch (Exception ex)
        {
            if (!IsDisposed) Mesaj.Hata(ex);
        }
        finally
        {
            iptal = null;
            if (!IsDisposed) Bekliyor(false);
        }
    }

    private void Bekliyor(bool evet)
    {
        btnAra.Enabled = !evet;
        txtCumle.Enabled = !evet;
        if (!evet)
        {
            txtCumle.Focus();
            return;
        }
        lblDurum.ForeColor = Color.Gray;
        lblDurum.Text = "Yapay zekâ cümleyi okuyor...";
    }

    private void HataYaz(string metin)
    {
        lblDurum.ForeColor = Color.Firebrick;
        lblDurum.Text = metin;
    }

    protected override void OnFormClosing(FormClosingEventArgs e)
    {
        iptal?.Cancel();
        base.OnFormClosing(e);
    }
}
