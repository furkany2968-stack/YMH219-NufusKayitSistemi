using DevExpress.XtraEditors;
using Nufus.Hatalar;
using Nufus.Veri;

namespace NufusKayitUygulamasi.Formlar;

/// <summary>
/// SQL Server bağlantı ayarları. Açılışta sunucuya bağlanılamazsa ya da giriş ekranından istenirse açılır.
/// "Bağlantıyı Dene" ayarı kaydetmeden sunucuyu dener.
/// </summary>
public partial class SunucuAyarlariFormu : XtraForm
{
    public SunucuAyarlariFormu(Ayarlar mevcut, string? hataMesaji)
    {
        InitializeComponent();
        txtSunucu.Text = mevcut.Sunucu;
        txtVeritabani.Text = mevcut.Veritabani;
        lblHata.Text = hataMesaji ?? "";
        lblHata.Visible = hataMesaji != null;
    }

    /// <summary>Kaydet'e basıldıysa yeni ayarlar.</summary>
    public Ayarlar? Sonuc { get; private set; }

    private bool AlanlarDoluMu()
    {
        if (txtSunucu.Text.Trim().Length > 0 && txtVeritabani.Text.Trim().Length > 0)
            return true;
        lblSonuc.ForeColor = Color.Firebrick;
        lblSonuc.Text = "Sunucu ve veritabanı adı boş bırakılamaz.";
        return false;
    }

    private void btnDene_Click(object? sender, EventArgs e)
    {
        if (!AlanlarDoluMu()) return;
        Cursor = Cursors.WaitCursor;
        try
        {
            new SqlVeriDeposu(txtSunucu.Text.Trim(), txtVeritabani.Text.Trim()).BaglantiyiDene();
            lblSonuc.ForeColor = Color.ForestGreen;
            lblSonuc.Text = "Bağlantı başarılı.";
        }
        catch (VeritabaniHatasi ex)
        {
            lblSonuc.ForeColor = Color.Firebrick;
            lblSonuc.Text = ex.Message;
        }
        finally
        {
            Cursor = Cursors.Default;
        }
    }

    private void btnKaydet_Click(object? sender, EventArgs e)
    {
        if (!AlanlarDoluMu()) return;
        Sonuc = new Ayarlar { Sunucu = txtSunucu.Text.Trim(), Veritabani = txtVeritabani.Text.Trim() };
        DialogResult = DialogResult.OK;
        Close();
    }
}
