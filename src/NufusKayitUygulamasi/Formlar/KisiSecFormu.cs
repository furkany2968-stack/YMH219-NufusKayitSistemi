using DevExpress.XtraEditors;
using DevExpress.XtraGrid.Views.Grid.ViewInfo;
using Nufus.Modeller;

namespace NufusKayitUygulamasi.Formlar;

/// <summary>Aramada birden çok kişi çıktığında seçim yapılan küçük pencere.</summary>
public partial class KisiSecFormu : XtraForm
{
    public KisiSecFormu(List<Vatandas> adaylar)
    {
        InitializeComponent();
        GridYardimcisi.Doldur(gridKisiler, gridViewKisiler, adaylar.ConvertAll(v => new VatandasSatiri(v)),
                              nameof(VatandasSatiri.Yakinlik));
        lblBilgi.Text = $"{adaylar.Count} kişi bulundu. Seçmek için çift tıklayın veya Seç'e basın.";
    }

    public Vatandas? Secilen { get; private set; }

    private void Sec()
    {
        if (gridViewKisiler.GetFocusedRow() is VatandasSatiri s)
        {
            Secilen = s.Vatandas;
            DialogResult = DialogResult.OK;
            Close();
        }
    }

    private void btnSec_Click(object? sender, EventArgs e) => Sec();

    private void gridViewKisiler_DoubleClick(object? sender, EventArgs e)
    {
        if (GridYardimcisi.SatiraTiklandi(gridKisiler, gridViewKisiler)) Sec();
    }
}
