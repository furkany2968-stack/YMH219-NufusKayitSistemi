using System.IO;
using DevExpress.XtraEditors;
using Nufus.Hatalar;
using Nufus.Modeller;

namespace NufusKayitUygulamasi.Formlar;

/// <summary>
/// Hafta 12: giriş ekranı. AcceptButton (Enter = Giriş), CancelButton (Esc = Çıkış),
/// şifre kutusunda gizli karakter. 3 hatalı denemede program kapanır.
/// </summary>
public partial class GirisFormu : XtraForm
{
    private const int EnFazlaDeneme = 3;
    private int kalanHak = EnFazlaDeneme;

    public GirisFormu()
    {
        InitializeComponent();
        // Yer dar: yalnız sunucu adı yazılır, veritabanıyla birlikte tamamı ipucunda.
        lblSunucu.Text = "Sunucu: " + Oturum.Ayarlar.Sunucu;
        lblSunucu.ToolTip = "Sunucu: " + Oturum.Ayarlar;
    }

    /// <summary>
    /// Sunucu ayarları değiştirilirse ayar dosyaya yazılır ve form DialogResult.Retry ile kapanır;
    /// Program yeni sunucuya bağlanıp giriş ekranını yeniden açar.
    /// </summary>
    private void btnSunucu_Click(object? sender, EventArgs e)
    {
        using var f = new SunucuAyarlariFormu(Oturum.Ayarlar, null);
        if (f.ShowDialog(this) != DialogResult.OK || f.Sonuc == null)
            return;
        try
        {
            f.Sonuc.Kaydet(Ayarlar.VarsayilanYol);
        }
        catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
        {
            Mesaj.Hata(ex);
            return;
        }
        Oturum.Ayarlar = f.Sonuc;
        DialogResult = DialogResult.Retry;
        Close();
    }

    private void btnGiris_Click(object? sender, EventArgs e)
    {
        string kullanici = txtKullanici.Text.Trim();
        if (kullanici.Length == 0 || txtSifre.Text.Length == 0)
        {
            lblHata.Text = "Kullanıcı adı ve şifre boş bırakılamaz.";
            return;
        }

        Personel? p = Oturum.Mudurluk.GirisYap(kullanici, txtSifre.Text);
        if (p != null)
        {
            Oturum.Personel = p;
            try
            {
                Oturum.Kaydet();   // şifre özeti yenilendiyse yazılır; değişiklik yoksa hiçbir satır yazılmaz
            }
            catch (VeritabaniHatasi ex)
            {
                Oturum.Gunluk.Uyari("Girişte kayıt yapılamadı, sonraki kayıtta yeniden denenecek: " + ex.Message);
            }
            Oturum.Gunluk.Bilgi($"{p.KullaniciAdi} ({p.Tanim()}) oturum açtı.");
            DialogResult = DialogResult.OK;
            Close();
            return;
        }

        kalanHak--;
        Oturum.Gunluk.Uyari($"Hatalı giriş denemesi: '{kullanici}'. Kalan hak: {kalanHak}");
        if (kalanHak == 0)
        {
            Mesaj.Uyari("3 kez hatalı giriş yapıldı. Program kapanacak.", "Giriş");
            DialogResult = DialogResult.Cancel;
            Close();
            return;
        }
        lblHata.Text = $"Kullanıcı adı veya şifre hatalı. Kalan deneme hakkı: {kalanHak}";
        txtSifre.Text = "";
        txtSifre.Focus();
    }

    private void btnCikis_Click(object? sender, EventArgs e)
    {
        DialogResult = DialogResult.Cancel;
        Close();
    }
}
