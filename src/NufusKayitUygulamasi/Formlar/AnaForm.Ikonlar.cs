using DevExpress.Images;
using DevExpress.XtraBars;
using DevExpress.XtraBars.Ribbon;

namespace NufusKayitUygulamasi.Formlar;

public partial class AnaForm
{
    /// <summary>Ribbon düğmelerine DevExpress'in hazır SVG ikonlarını verir (DevExpress.Images paketi).</summary>
    private void IkonlariYukle()
    {
        Ikon(bbiYeni, "outlook%20inspired/newcustomer.svg");
        Ikon(bbiKart, "business%20objects/bo_person.svg");
        Ikon(bbiDuzenle, "icon%20builder/actions_edit.svg");
        Ikon(bbiSil, "icon%20builder/actions_deletecircled.svg");
        Ikon(bbiAkilliArama, "icon%20builder/actions_zoom.svg");
        Ikon(bbiAramaTemizle, "icon%20builder/actions_delete.svg");
        Ikon(bciVefat, "xaf/state_itemvisibility_show.svg", buyuk: false);
        Ikon(bbiDogum, "icon%20builder/actions_addcircled.svg");
        Ikon(bbiEvlilik, "xaf/action_linkunlink_link.svg");
        Ikon(bbiBosanma, "xaf/action_linkunlink_unlink.svg");
        Ikon(bbiOlum, "icon%20builder/actions_removecircled.svg");
        Ikon(bbiAdres, "business%20objects/bo_address.svg");
        Ikon(bbiNko, "business%20objects/bo_report.svg");
        Ikon(bbiAko, "outlook%20inspired/customercontactdirectory.svg");
        Ikon(bbiIstatistik, "chart/charttype_pie.svg");
        Ikon(bbiGunluk, "business%20objects/bo_audit_changehistory.svg");
        Ikon(bbiDisaAktar, "export/exporttocsv.svg");
        Ikon(bbiSifirla, "outlook%20inspired/reset.svg");
        Ikon(bbiCikis, "xaf/action_exit.svg");
    }

    private static void Ikon(BarItem oge, string yol, bool buyuk = true)
    {
        var resim = ImageResourceCache.Default.GetSvgImage("svgimages/" + yol);
        if (resim != null)
            oge.ImageOptions.SvgImage = resim;   // ikon bulunamazsa düğme yazıyla kalır
        oge.RibbonStyle = buyuk ? RibbonItemStyles.Large : RibbonItemStyles.SmallWithText;
    }
}
