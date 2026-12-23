using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Columns;
using DevExpress.XtraGrid.Views.Grid;

namespace NufusKayitUygulamasi;

/// <summary>Sütunları satır sınıfından otomatik üretilen tablolar için ortak doldurma metodu.</summary>
public static class GridYardimcisi
{
    /// <summary>
    /// Tabloyu verilen listeyle doldurur, istenen sütunları gizler ve sütun genişliklerini ayarlar.
    /// Hafta 4: params ile istenen sayıda sütun adı verilebilir.
    /// </summary>
    public static void Doldur<T>(GridControl grid, GridView gorunum, List<T> satirlar, params string[] gizliSutunlar)
    {
        grid.DataSource = satirlar;
        if (gorunum.Columns.Count == 0)
            gorunum.PopulateColumns();
        foreach (string ad in gizliSutunlar)
        {
            GridColumn? sutun = gorunum.Columns.ColumnByFieldName(ad);
            if (sutun != null) sutun.Visible = false;
        }
        gorunum.BestFitColumns();
    }

    /// <summary>Odaklı satırı T tipinde döndürür (yoksa null).</summary>
    public static T? OdakliSatir<T>(GridView gorunum) where T : class => gorunum.GetFocusedRow() as T;

    /// <summary>Fare imleci bir veri satırının üzerinde mi? (çift tıklamada başlık/boş alan tıklamalarını ayırmak için)</summary>
    public static bool SatiraTiklandi(GridControl grid, GridView gorunum)
    {
        var bilgi = gorunum.CalcHitInfo(grid.PointToClient(Control.MousePosition));
        return bilgi.InRow || bilgi.InRowCell;
    }
}
