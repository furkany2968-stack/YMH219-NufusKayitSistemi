using DevExpress.Utils;
using DevExpress.XtraCharts;
using DevExpress.XtraEditors;
using Nufus;
using Nufus.Modeller;

namespace NufusKayitUygulamasi.Formlar;

/// <summary>Yaşayan nüfusun özet istatistikleri ve üç grafik (DevExpress ChartControl).</summary>
public partial class IstatistikFormu : XtraForm
{
    public IstatistikFormu()
    {
        InitializeComponent();
        Doldur();
    }

    private void Doldur()
    {
        IstatistikRaporu r = Oturum.Mudurluk.IstatistikHesapla();

        string enYasli = r.EnYasli != null ? $"{r.EnYasli.TamAd()} ({r.EnYasli.YasHesapla()})" : "-";
        string enGenc = r.EnGenc != null ? $"{r.EnGenc.TamAd()} ({r.EnGenc.DogumTarihi:dd.MM.yyyy})" : "-";
        lblOzet.Text =
            $"Yaşayan nüfus: {r.ToplamNufus:N0}     Erkek: {r.Erkek:N0}     Kadın: {r.Kadin:N0}     Vefat eden: {r.VefatEden:N0}\n" +
            $"Ortalama yaş: {r.OrtalamaYas:F1}     Ortanca (medyan) yaş: {r.MedyanYas:F1}\n" +
            $"En yaşlı: {enYasli}     En genç: {enGenc}";

        // Cinsiyet — pasta grafik
        var cinsiyet = new Series("Cinsiyet", ViewType.Pie);
        cinsiyet.Points.Add(new SeriesPoint("Erkek", r.Erkek));
        cinsiyet.Points.Add(new SeriesPoint("Kadın", r.Kadin));
        cinsiyet.Label.TextPattern = "{A}: {V} ({VP:P0})";
        GrafikKur(chartCinsiyet, "Cinsiyet Dağılımı", cinsiyet, gosterLejant: false);

        // Yaş grupları — sütun grafik
        var yas = new Series("Kişi", ViewType.Bar);
        foreach (KeyValuePair<string, int> g in r.YasGrubuDagilimi)
            yas.Points.Add(new SeriesPoint(g.Key, g.Value));
        yas.LabelsVisibility = DefaultBoolean.True;
        GrafikKur(chartYas, "Yaş Grupları", yas, gosterLejant: false);

        // İllere göre — sütun grafik (çoktan aza)
        var il = new Series("Kişi", ViewType.Bar);
        foreach (KeyValuePair<string, int> g in r.IlDagilimi.OrderByDescending(x => x.Value))
            il.Points.Add(new SeriesPoint(g.Key, g.Value));
        il.LabelsVisibility = DefaultBoolean.True;
        GrafikKur(chartIl, "İllere Göre Nüfus", il, gosterLejant: false);
        if (chartIl.Diagram is XYDiagram d)
        {
            d.AxisX.QualitativeScaleOptions.AutoGrid = false;   // her sütunun altında il adı
            d.AxisX.Label.Angle = -35;
            d.AxisX.Label.ResolveOverlappingOptions.AllowHide = false;   // hiçbir il adı gizlenmesin
        }

        // Medeni hal — metin olarak alt bilgiye
        var parcalar = new List<string>();
        foreach (MedeniHal mh in Enum.GetValues<MedeniHal>())
            parcalar.Add($"{EnumMetinleri.Metin(mh)}: {r.MedeniHalDagilimi.GetValueOrDefault(mh)}");
        lblOzet.Text += "\nMedeni hal — " + string.Join("     ", parcalar);
    }

    private static void GrafikKur(ChartControl grafik, string baslik, Series seri, bool gosterLejant)
    {
        grafik.Series.Clear();
        grafik.Titles.Clear();
        grafik.Series.Add(seri);
        grafik.Titles.Add(new ChartTitle { Text = baslik });
        grafik.Legend.Visibility = gosterLejant ? DefaultBoolean.True : DefaultBoolean.False;
    }
}
