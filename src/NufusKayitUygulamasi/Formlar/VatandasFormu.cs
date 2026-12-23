using DevExpress.XtraEditors;
using Nufus;
using Nufus.Modeller;

namespace NufusKayitUygulamasi.Formlar;

/// <summary>
/// Yeni vatandaş kaydı ve kayıt düzeltme.
/// Hafta 3: iki yapıcı (constructor overloading) — biri yeni kayıt, biri düzenleme için.
/// Düzenlemede T.C., cinsiyet ve doğum tarihi değiştirilemez; adres "Adres Değişikliği" işlemiyle değişir.
/// </summary>
public partial class VatandasFormu : XtraForm
{
    private readonly Vatandas? duzenlenen;

    /// <summary>Yeni kayıt.</summary>
    public VatandasFormu()
    {
        InitializeComponent();
        foreach (KanGrubu k in Enum.GetValues<KanGrubu>())
            cmbKanGrubu.Properties.Items.Add(EnumMetinleri.Metin(k));
        Text = "Yeni Vatandaş Kaydı";
        lblTc.Text = "T.C. numarası kayıtta otomatik verilir.";
        cmbCinsiyet.SelectedIndex = 0;
        cmbKanGrubu.SelectedIndex = 0;
        dtDogum.DateTime = DateTime.Today;
    }

    /// <summary>Kayıt düzeltme.</summary>
    public VatandasFormu(Vatandas v) : this()
    {
        duzenlenen = v;
        Text = $"Kayıt Düzeltme — {v.TamAd()}";
        lblTc.Text = $"T.C. Kimlik No: {v.Tc}";
        txtAd.Text = v.Ad;
        txtSoyad.Text = v.Soyad;
        cmbCinsiyet.SelectedIndex = v.Cinsiyet == Cinsiyet.Erkek ? 0 : 1;
        dtDogum.DateTime = v.DogumTarihi;
        txtDogumYeri.Text = v.DogumYeri == Sabitler.Belirtilmedi ? "" : v.DogumYeri;
        txtMeslek.Text = v.Meslek == Sabitler.Belirtilmedi ? "" : v.Meslek;
        cmbKanGrubu.SelectedIndex = (int)v.KanGrubu;
        txtTelefon.Text = v.Telefon ?? "";
        txtEposta.Text = v.Eposta ?? "";
        adresGirisi.AdresYaz(v.Adres);

        cmbCinsiyet.Enabled = false;
        dtDogum.Enabled = false;
        adresGirisi.Enabled = false;
        lblAdresNot.Text = "Adres, İşlemler › Adres Değişikliği ile değiştirilir.";
    }

    /// <summary>Kaydedilen (yeni ya da düzeltilen) vatandaş.</summary>
    public Vatandas? Sonuc { get; private set; }

    private void btnKaydet_Click(object? sender, EventArgs e)
    {
        try
        {
            KanGrubu kan = (KanGrubu)Math.Max(0, cmbKanGrubu.SelectedIndex);
            NufusMudurlugu m = Oturum.Mudurluk;

            if (duzenlenen != null)
            {
                m.KayitDuzelt(duzenlenen.Tc.Deger, txtAd.Text, txtSoyad.Text, txtDogumYeri.Text, txtMeslek.Text,
                              kan, txtTelefon.Text, txtEposta.Text, Oturum.Yapan);
                Sonuc = duzenlenen;
            }
            else
            {
                Cinsiyet c = cmbCinsiyet.SelectedIndex == 1 ? Cinsiyet.Kadin : Cinsiyet.Erkek;
                // Önce nesne kurulur: geçersiz bir alan varsa özellikler hata fırlatır ve hiçbir şey eklenmez.
                var v = new Vatandas(m.YeniTcUret(), txtAd.Text, txtSoyad.Text, c, dtDogum.DateTime.Date,
                                     txtDogumYeri.Text, adresGirisi.AdresAl());
                v.Meslek = txtMeslek.Text;
                v.KanGrubu = kan;
                v.Telefon = txtTelefon.Text;
                v.Eposta = txtEposta.Text;
                m.VatandasEkle(v, Oturum.Yapan);
                Sonuc = v;
                Mesaj.Bilgi($"{v.TamAd()} kaydedildi.\nT.C. Kimlik No: {v.Tc}", "Yeni Kayıt");
            }
            DialogResult = DialogResult.OK;
            Close();
        }
        catch (Exception ex)
        {
            Mesaj.Hata(ex);
        }
    }
}
