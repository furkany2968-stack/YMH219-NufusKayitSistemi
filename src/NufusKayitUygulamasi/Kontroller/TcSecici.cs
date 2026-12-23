using System.ComponentModel;
using DevExpress.XtraEditors;
using Nufus.Modeller;
using NufusKayitUygulamasi.Formlar;

namespace NufusKayitUygulamasi.Kontroller;

/// <summary>
/// Hafta 12: kendi kullanıcı kontrolümüz (UserControl). İşlem formlarında kişi seçmek için kullanılır.
/// 11 haneli T.C. girilirse doğrudan bulur; ad/soyad yazılırsa arama penceresi açar.
/// Hafta 10: seçim değişince SecimDegisti olayını (event) tetikler.
/// </summary>
public partial class TcSecici : XtraUserControl
{
    private Vatandas? secili;

    public TcSecici()
    {
        InitializeComponent();
    }

    public event EventHandler? SecimDegisti;

    [Browsable(false)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public Vatandas? Secili
    {
        get => secili;
        set
        {
            secili = value;
            txtTc.Text = value?.Tc.Deger ?? "";
            AdEtiketiniYaz();
            SecimDegisti?.Invoke(this, EventArgs.Empty);
        }
    }

    /// <summary>Boş bırakılabilir alanlar için (ör. baba) etiketteki ipucu.</summary>
    public const string VarsayilanBosMetni = "T.C. no veya ad soyad yazıp Bul'a basın.";

    [Category("Davranış")]
    [DefaultValue(VarsayilanBosMetni)]
    public string BosMetni { get; set; } = VarsayilanBosMetni;

    private void AdEtiketiniYaz()
    {
        if (secili == null)
        {
            lblAd.Text = BosMetni;
            lblAd.Appearance.ForeColor = Color.Gray;
            return;
        }
        string durum = secili.YasiyorMu ? "" : "  (vefat)";
        lblAd.Text = $"{secili.TamAd()} — {EnumMetinleri.Metin(secili.Cinsiyet)}, {secili.YasHesapla()} yaş, {EnumMetinleri.Metin(secili.MedeniHal)}{durum}";
        lblAd.Appearance.ForeColor = secili.YasiyorMu ? Color.DarkGreen : Color.Firebrick;
    }

    private void Bul()
    {
        string metin = txtTc.Text.Trim();
        if (metin.Length == 0)
        {
            Secili = null;
            return;
        }

        if (metin.Length == 11 && metin.All(char.IsDigit))
        {
            Vatandas? v = Oturum.Mudurluk.Bul(metin);
            if (v == null)
            {
                Mesaj.Uyari($"{metin} T.C. kimlik numaralı kayıt bulunamadı.");
                return;
            }
            Secili = v;
            return;
        }

        List<Vatandas> sonuc = Oturum.Mudurluk.Ara(metin);
        if (sonuc.Count == 0)
        {
            Mesaj.Uyari($"'{metin}' ile eşleşen kayıt bulunamadı.");
            return;
        }
        if (sonuc.Count == 1)
        {
            Secili = sonuc[0];
            return;
        }
        using var sec = new KisiSecFormu(sonuc);
        if (sec.ShowDialog(FindForm()) == DialogResult.OK && sec.Secilen != null)
            Secili = sec.Secilen;
    }

    private void btnBul_Click(object? sender, EventArgs e) => Bul();

    /// <summary>
    /// Kullanıcı seçili kişinin T.C.'sini değiştirip Bul'a basmazsa eski kişi seçili kalmamalı;
    /// aksi halde işlem ekrandaki numaradan farklı bir kişiye uygulanır.
    /// </summary>
    private void txtTc_TextChanged(object? sender, EventArgs e)
    {
        if (secili != null && txtTc.Text.Trim() != secili.Tc.Deger)
        {
            secili = null;
            AdEtiketiniYaz();
            SecimDegisti?.Invoke(this, EventArgs.Empty);
        }
    }

    private void txtTc_KeyDown(object? sender, KeyEventArgs e)
    {
        if (e.KeyCode == Keys.Enter)
        {
            e.Handled = true;
            e.SuppressKeyPress = true;   // formun AcceptButton'u tetiklenmesin
            Bul();
        }
    }

    private void TcSecici_Load(object? sender, EventArgs e) => AdEtiketiniYaz();
}
