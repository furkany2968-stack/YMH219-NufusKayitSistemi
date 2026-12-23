using DevExpress.XtraReports.UI;
using Nufus.Modeller;

namespace NufusKayitUygulamasi.Raporlar;

/// <summary>
/// DevExpress XtraReport: belge metnini (IYazdirilabilir) A4 sayfaya yerleştirir.
/// Önizleme penceresinden yazdırılabilir veya PDF olarak kaydedilebilir.
/// Hafta 9: rapor yalnızca IYazdirilabilir arayüzünü bilir; hangi belge olduğu önemli değildir.
/// </summary>
public class BelgeRaporu : XtraReport
{
    public BelgeRaporu(IYazdirilabilir belge)
    {
        DisplayName = belge.Baslik;
        PaperKind = DevExpress.Drawing.Printing.DXPaperKind.A4;

        var detay = new DetailBand { HeightF = 40 };
        var etiket = new XRLabel
        {
            Text = belge.MetinOlarakAl(),
            Multiline = true,
            CanGrow = true,
            WordWrap = false,
            Font = new DevExpress.Drawing.DXFont("Consolas", 9.5F),
            Padding = new DevExpress.XtraPrinting.PaddingInfo(0, 0, 0, 0),
            BoundsF = new RectangleF(0, 0, PageWidth - Margins.Left - Margins.Right, 30)
        };
        detay.Controls.Add(etiket);
        Bands.Add(detay);
    }

    /// <summary>Belgeyi önizleme penceresinde açar.</summary>
    public static void Goster(IYazdirilabilir belge)
    {
        using var rapor = new BelgeRaporu(belge);
        using var arac = new ReportPrintTool(rapor);
        arac.ShowPreviewDialog();
    }
}
