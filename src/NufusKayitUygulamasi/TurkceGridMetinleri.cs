using DevExpress.XtraGrid.Localization;

namespace NufusKayitUygulamasi;

/// <summary>
/// DevExpress'in Türkçe dil paketi olmadığı için tablodaki sık görülen metinler burada Türkçeleştirilir.
/// Hafta 9: GridLocalizer sınıfından türetip GetLocalizedString metodunu override ediyoruz.
/// </summary>
public class TurkceGridMetinleri : GridLocalizer
{
    public override string GetLocalizedString(GridStringId id) => id switch
    {
        GridStringId.GridGroupPanelText => "Gruplamak için bir sütun başlığını buraya sürükleyin",
        GridStringId.FindControlFindButton => "Bul",
        GridStringId.FindControlClearButton => "Temizle",
        GridStringId.FindNullPrompt => "Aramak için yazın...",
        GridStringId.MenuColumnSortAscending => "Artan Sırala",
        GridStringId.MenuColumnSortDescending => "Azalan Sırala",
        GridStringId.MenuColumnClearSorting => "Sıralamayı Kaldır",
        GridStringId.MenuColumnGroup => "Bu Sütuna Göre Grupla",
        GridStringId.MenuColumnUnGroup => "Gruplamayı Kaldır",
        GridStringId.MenuColumnRemoveColumn => "Sütunu Gizle",
        GridStringId.MenuColumnBestFit => "En Uygun Genişlik",
        GridStringId.MenuColumnBestFitAllColumns => "Tüm Sütunlar İçin En Uygun Genişlik",
        GridStringId.MenuColumnFilterEditor => "Filtre Düzenleyici...",
        GridStringId.MenuColumnFindFilterShow => "Arama Panelini Göster",
        GridStringId.MenuColumnFindFilterHide => "Arama Panelini Gizle",
        GridStringId.MenuGroupPanelShow => "Gruplama Panelini Göster",
        GridStringId.MenuGroupPanelHide => "Gruplama Panelini Gizle",
        GridStringId.MenuGroupPanelFullExpand => "Tümünü Aç",
        GridStringId.MenuGroupPanelFullCollapse => "Tümünü Kapat",
        GridStringId.MenuGroupPanelClearGrouping => "Gruplamayı Temizle",
        GridStringId.GridNewRowText => "Yeni satır eklemek için tıklayın",
        _ => base.GetLocalizedString(id)
    };
}
