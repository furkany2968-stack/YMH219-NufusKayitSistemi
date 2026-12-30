#if HATA_AYIKLAMA
using System.Drawing.Imaging;
using System.IO;
using System.Reflection;
using Nufus;
using Nufus.AkilliArama;
using Nufus.Belgeler;
using Nufus.Hatalar;
using Nufus.Islemler;
using Nufus.Modeller;
using Nufus.Veri;
using DevExpress.XtraEditors;
using NufusKayitUygulamasi.Formlar;
using NufusKayitUygulamasi.Raporlar;

namespace NufusKayitUygulamasi;

/// <summary>
/// Hafta 11: önişlemci — bu dosya yalnızca Debug derlemesinde (HATA_AYIKLAMA tanımlıyken) vardır.
/// "--otomatik-kontrol klasor" ile çalıştırılınca her formu açar, görüntüsünü PNG olarak kaydeder,
/// bir belgeyi PDF'e aktarır ve kapanır. Veriyi değiştirmez.
/// </summary>
internal static class OtomatikKontrol
{
    public static int Calistir(string klasor)
    {
        Directory.CreateDirectory(klasor);
        var sonuc = new List<string>();
        int hata = 0;

        void Dene(string ad, Action is_)
        {
            try { is_(); sonuc.Add("OK    " + ad); }
            catch (Exception ex) { hata++; sonuc.Add($"HATA  {ad}: {ex.GetType().Name}: {ex.Message}"); }
        }

        NufusMudurlugu m = Oturum.Mudurluk;
        Oturum.Personel = m.GirisYap(SahteVeriUretici.MemurKullaniciAdi, SahteVeriUretici.MemurSifresi)
                          ?? throw new InvalidOperationException("Demo memur girişi başarısız.");

        Vatandas aileli = m.Vatandaslar.First(v => v.YasiyorMu && m.Es(v) != null && m.Cocuklar(v).Count >= 2 && m.Anne(v) == null);
        Vatandas kadin = m.Vatandaslar.First(v => v.YasiyorMu && v.Cinsiyet == Cinsiyet.Kadin && v.MedeniHal == MedeniHal.Evli);

        Dene("giris", () => Goruntule(new GirisFormu(), klasor, "01-giris"));
        Dene("ana-form", () => Goruntule(new AnaForm(), klasor, "02-ana-form", new Size(1280, 760)));
        Dene("vatandas-karti", () =>
        {
            var kart = new VatandasKartiFormu(aileli);
            Alan<DevExpress.XtraTab.XtraTabControl>(kart, "sekmeler").SelectedTabPageIndex = 2;   // Aile sekmesi
            Goruntule(kart, klasor, "03-vatandas-karti-aile");
        });
        Dene("vatandas-formu-yeni", () => Goruntule(new VatandasFormu(), klasor, "04-yeni-kayit"));
        Dene("vatandas-formu-duzenle", () => Goruntule(new VatandasFormu(aileli), klasor, "05-duzenle"));
        Dene("dogum", () => Goruntule(new DogumFormu(kadin), klasor, "06-dogum"));
        Dene("evlilik", () => Goruntule(new EvlilikFormu(), klasor, "07-evlilik"));
        Dene("olum", () => Goruntule(new OlumFormu(aileli), klasor, "08-olum"));
        Dene("adres", () => Goruntule(new AdresFormu(aileli), klasor, "09-adres"));
        Dene("akilli-arama", () => Goruntule(new AkilliAramaFormu(), klasor, "16-akilli-arama"));
        Dene("kisi-sec", () => Goruntule(new KisiSecFormu(m.Ara("ahmet")), klasor, "10-kisi-sec"));
        Dene("istatistik", () => Goruntule(new IstatistikFormu(), klasor, "11-istatistik"));
        Dene("islem-gunlugu", () => Goruntule(new IslemGunluguFormu(), klasor, "12-islem-gunlugu"));
        Dene("sunucu-ayarlari", () => Goruntule(
            new SunucuAyarlariFormu(Oturum.Ayarlar, "Örnek: 'YANLIS-SUNUCU' sunucusuna bağlanılamadı."), klasor, "15-sunucu-ayarlari"));
        Dene("sunucu-ayarlari-baglanti-dene", () =>
        {
            using var f = new SunucuAyarlariFormu(Oturum.Ayarlar, null);
            f.Show();
            Tikla(f, "btnDene");
            string sonuc = Alan<Control>(f, "lblSonuc").Text;
            if (!sonuc.Contains("başarılı")) throw new InvalidOperationException("Bağlantı denemesi başarısız: " + sonuc);
        });
        Dene("tcsecici-metin-degisince-secim-temizlenir", () =>
        {
            using var form = new EvlilikFormu(aileli);
            var secici = Alan<Kontroller.TcSecici>(form, "tcKisi1");
            if (secici.Secili != aileli) throw new InvalidOperationException("Ön seçim yapılmadı.");
            Alan<DevExpress.XtraEditors.TextEdit>(secici, "txtTc").Text = kadin.Tc.Deger;   // Bul'a basmadan başka T.C.
            if (secici.Secili != null)
                throw new InvalidOperationException($"Metin değişti ama seçim hâlâ {secici.Secili.TamAd()}.");
        });
        Dene("belge-pdf", () =>
        {
            string yol = Path.Combine(klasor, "13-nufus-kayit-ornegi.pdf");
            using (var rapor = new BelgeRaporu(new NufusKayitOrnegi(aileli, m)))
            {
                rapor.ExportToPdf(yol);
                rapor.ExportToImage(Path.Combine(klasor, "13-nufus-kayit-ornegi.png"), IlkSayfaResmi());
            }
            if (new FileInfo(yol).Length < 1000) throw new InvalidOperationException("PDF boş görünüyor.");
        });
        Dene("aile-belgesi-pdf", () =>
        {
            using var rapor = new BelgeRaporu(new AileKayitOrnegi(aileli, m));
            rapor.ExportToPdf(Path.Combine(klasor, "14-aile-kayit-ornegi.pdf"));
            rapor.ExportToImage(Path.Combine(klasor, "14-aile-kayit-ornegi.png"), IlkSayfaResmi());
        });

        // ---------- Akış kontrolleri: formları doldurup gerçek düğmelere basar ----------
        Mesaj.Yakalanan = new List<string>();
        AkislariCalistir(m, Dene, sonuc, klasor);
        Mesaj.Yakalanan = null;

        sonuc.Add($"Kişi: {aileli.TamAd()} ({aileli.Tc})  Toplam hata: {hata}");
        File.WriteAllLines(Path.Combine(klasor, "sonuc.txt"), sonuc);
        return hata == 0 ? 0 : 1;
    }

    private static void AkislariCalistir(NufusMudurlugu m, Action<string, Action> Dene, List<string> sonuc, string klasor)
    {
        List<string> mesajlar = Mesaj.Yakalanan!;
        string SonMesaj() => mesajlar.Count == 0 ? "(mesaj yok)" : mesajlar[^1];
        void Bekle(bool kosul, string aciklama)
        {
            if (!kosul) throw new InvalidOperationException(aciklama + "  Son mesaj: " + SonMesaj());
        }
        // Diskteki son hali: kaydın gerçekten dosyaya yazıldığını kontrol etmek için yeniden yüklenir.
        // Diskteki (veritabanındaki) son hali: ayrı bir depo nesnesiyle yeniden okunur.
        var sql = (SqlVeriDeposu)Oturum.Depo;
        NufusMudurlugu Disk() => new SqlVeriDeposu(sql.Sunucu, sql.Veritabani).Yukle();

        Dene("akis-giris-hatali-sonra-dogru", () =>
        {
            using var f = new GirisFormu();
            f.Show();
            Alan<TextEdit>(f, "txtKullanici").Text = SahteVeriUretici.MemurKullaniciAdi;
            Alan<TextEdit>(f, "txtSifre").Text = "yanlis";
            Tikla(f, "btnGiris");
            Bekle(Alan<LabelControl>(f, "lblHata").Text.Contains("2"), "Hatalı şifrede kalan hak (2) yazılmadı.");
            Bekle(Alan<TextEdit>(f, "txtSifre").Text == "", "Hatalı şifreden sonra şifre kutusu temizlenmedi.");
            Alan<TextEdit>(f, "txtSifre").Text = SahteVeriUretici.MemurSifresi;
            Tikla(f, "btnGiris");
            Bekle(f.DialogResult == DialogResult.OK, "Doğru şifreyle giriş olmadı.");
            Bekle(Oturum.Personel?.KullaniciAdi == SahteVeriUretici.MemurKullaniciAdi, "Oturum personeli ayarlanmadı.");
        });
        Dene("akis-giris-uc-hata-kapanir", () =>
        {
            using var f = new GirisFormu();
            f.Show();
            for (int i = 0; i < 3; i++)
            {
                Alan<TextEdit>(f, "txtKullanici").Text = "kimse";
                Alan<TextEdit>(f, "txtSifre").Text = "yanlis";
                Tikla(f, "btnGiris");
            }
            Bekle(f.DialogResult == DialogResult.Cancel, "3 hatadan sonra form kapanmadı.");
            Bekle(SonMesaj().Contains("3 kez"), "3 hata uyarısı gösterilmedi.");
            Oturum.Personel = m.GirisYap(SahteVeriUretici.MemurKullaniciAdi, SahteVeriUretici.MemurSifresi);
        });

        // Ana pencere açık kalır: gerçek kullanımdaki gibi her işlemden sonra kaydeder ve listeyi yeniler.
        var ana = new AnaForm { StartPosition = FormStartPosition.Manual, Location = Point.Empty, ShowInTaskbar = false };
        ana.Show();
        var view = Alan<DevExpress.XtraGrid.Views.Grid.GridView>(ana, "gridViewVatandaslar");
        int Satir() { Application.DoEvents(); return view.RowCount; }

        Vatandas aileli = m.Vatandaslar.First(v => v.YasiyorMu && m.Es(v) != null && m.Cocuklar(v).Count >= 2 && m.Anne(v) == null);

        Dene("akis-arama", () =>
        {
            int hepsi = Satir();
            view.FindFilterText = aileli.Tc.Deger;
            Bekle(Satir() == 1, $"T.C. ile aramada 1 satır beklenirken {view.RowCount}.");
            view.FindFilterText = aileli.Ad.ToLower(new System.Globalization.CultureInfo("tr-TR"));
            Bekle(Satir() > 0 && view.RowCount < hepsi, "Küçük harfle ad aramasında sonuç yok ya da filtrelenmedi.");
            view.FindFilterText = "";
            Bekle(Satir() == hepsi, "Arama temizlenince tüm liste geri gelmedi.");
        });

        Dene("akis-akilli-arama", () =>
        {
            int hepsi = Satir();
            var sahte = new SahteCevirici();
            Oturum.AramaCevirici = sahte;
            using (var f = new AkilliAramaFormu())
            {
                f.Show();
                sahte.Hata = new YapayZekaHatasi("Deneme: anahtar yok.");
                Alan<TextEdit>(f, "txtCumle").Text = "evli kadınlar";
                Tikla(f, "btnAra");
                Bekle(f.Visible && Alan<Control>(f, "lblDurum").Text.Contains("anahtar yok") && Alan<SimpleButton>(f, "btnAra").Enabled,
                      "Hata formda gösterilmedi ya da form kullanılamaz kaldı.");
                sahte.Hata = null;
                sahte.Filtre = new AramaFiltresi { Anlasilmayan = "en zengin" };
                Tikla(f, "btnAra");
                Bekle(f.Visible && Alan<Control>(f, "lblDurum").Text.Contains("en zengin"), "Boş filtre tüm listeyi sonuç gibi gösterdi.");
                sahte.Filtre = new AramaFiltresi { Cinsiyet = Cinsiyet.Kadin, MedeniHaller = [MedeniHal.Evli], EnAzYas = 40, Anlasilmayan = "sıralama" };
                Tikla(f, "btnAra");
                Bekle(f.DialogResult == DialogResult.OK && f.Sonuc == sahte.Filtre, "Arama sonucu dönmedi.");
                ana.AkilliFiltreUygula(f.Sonuc);
            }
            int beklenen = m.Vatandaslar.Count(v => v.YasiyorMu && v.Cinsiyet == Cinsiyet.Kadin && v.MedeniHal == MedeniHal.Evli && v.YasHesapla() >= 40);
            Bekle(beklenen > 0 && Satir() == beklenen, $"Akıllı aramada {beklenen} satır beklenirken {view.RowCount}.");
            Bekle(view.ViewCaption.Contains("40 ve üzeri") && view.ViewCaption.Contains("sıralama"), "Uygulanan ölçütler listede yazmıyor.");
            // Rapordaki görüntü: "Elazığ'da yaşayan 60 yaş üstü evli kadınlar"
            ana.AkilliFiltreUygula(new AramaFiltresi { Il = "Elazığ", Cinsiyet = Cinsiyet.Kadin, MedeniHaller = [MedeniHal.Evli], EnAzYas = 60 });
            ana.Size = new Size(1280, 760);
            for (int i = 0; i < 5; i++) { Application.DoEvents(); Thread.Sleep(60); }
            using (var resim = new Bitmap(ana.Width, ana.Height))
            {
                ana.DrawToBitmap(resim, new Rectangle(Point.Empty, ana.Size));
                resim.Save(Path.Combine(klasor, "17-akilli-arama-sonuc.png"), ImageFormat.Png);
            }
            ana.AkilliFiltreUygula(null);
            Bekle(Satir() == hepsi && !view.OptionsView.ShowViewCaption, "Arama temizlenince tüm liste geri gelmedi.");

            // Beklerken pencere kapatılırsa istek iptal edilir.
            sahte.Beklet = true;
            var kapanan = new AkilliAramaFormu();
            kapanan.Show();
            Alan<TextEdit>(kapanan, "txtCumle").Text = "kadınlar";
            Tikla(kapanan, "btnAra");
            Bekle(!Alan<SimpleButton>(kapanan, "btnAra").Enabled, "Beklerken Ara düğmesi açık kaldı.");
            kapanan.Close();
            kapanan.Dispose();
            Application.DoEvents();
            Bekle(sahte.IptalEdildi, "Pencere kapanınca istek iptal edilmedi.");
        });

        Dene("akis-dogum", () =>
        {
            Vatandas anne = m.Vatandaslar.First(v => v.YasiyorMu && v.Cinsiyet == Cinsiyet.Kadin && v.YasHesapla() >= 20 && v.YasHesapla() <= 40
                                                     && m.Es(v) is { YasiyorMu: true });
            Vatandas baba = m.Es(anne)!;
            int once = m.VatandasSayisi;
            using var f = new DogumFormu(anne);
            f.Show();
            Bekle(Alan<Kontroller.TcSecici>(f, "tcBaba").Secili == baba, "Annenin eşi baba olarak önerilmedi.");

            Tikla(f, "btnKaydet");   // ad boş
            Bekle(m.VatandasSayisi == once && f.Visible, "Ad boşken kayıt yapıldı ya da form kapandı.");

            Alan<TextEdit>(f, "txtAd").Text = "Deniz";
            Tikla(f, "btnKaydet");
            Vatandas? bebek = f.Sonuc;
            Bekle(bebek != null && m.VatandasSayisi == once + 1, "Bebek eklenmedi.");
            Bekle(bebek!.Soyad == baba.Soyad && bebek.AnneTc == anne.Tc.Deger && bebek.Adres.Anahtar == anne.Adres.Anahtar,
                  "Bebeğin soyadı/annesi/adresi yanlış.");
            Bekle(SonMesaj().Contains(bebek.Tc.Deger), "Doğum mesajında yeni T.C. yok.");
            Bekle(Disk().Bul(bebek.Tc.Deger) != null, "Bebek dosyaya kaydedilmedi.");
            Bekle(Satir() > 0 && ana.Text.Length > 0, "Ana liste yenilenemedi.");
        });

        Dene("akis-evlilik-akraba-reddedilir", () =>
        {
            Vatandas a = m.Vatandaslar.First(v => v.YasiyorMu && v.YasHesapla() >= 18 && v.MedeniHal == MedeniHal.Bekar
                && m.Kardesler(v).Any(k => k.YasiyorMu && k.YasHesapla() >= 18 && k.Cinsiyet != v.Cinsiyet && k.MedeniHal == MedeniHal.Bekar));
            Vatandas b = m.Kardesler(a).First(k => k.YasiyorMu && k.YasHesapla() >= 18 && k.Cinsiyet != a.Cinsiyet && k.MedeniHal == MedeniHal.Bekar);
            using var f = new EvlilikFormu(a);
            f.Show();
            Alan<Kontroller.TcSecici>(f, "tcKisi2").Secili = b;
            Tikla(f, "btnKaydet");
            Bekle(a.MedeniHal == MedeniHal.Bekar && b.MedeniHal == MedeniHal.Bekar && f.Visible, "Kardeşler evlendirildi.");
            Bekle(SonMesaj().Contains("İşlem yapılamadı"), "Akraba evliliğinde uyarı gösterilmedi.");
        });

        Dene("akis-evlilik", () =>
        {
            Vatandas erkek = m.Vatandaslar.First(v => v.YasiyorMu && v.Cinsiyet == Cinsiyet.Erkek && v.YasHesapla() is >= 22 and <= 40 && v.MedeniHal == MedeniHal.Bekar);
            Vatandas kadin = m.Vatandaslar.First(v => v.YasiyorMu && v.Cinsiyet == Cinsiyet.Kadin && v.YasHesapla() is >= 22 and <= 40
                                                      && v.MedeniHal == MedeniHal.Bekar && !m.YakinAkrabaMi(v, erkek));
            string eskiSoyad = kadin.Soyad;
            using var f = new EvlilikFormu(kadin);
            f.Show();
            Alan<Kontroller.TcSecici>(f, "tcKisi2").Secili = erkek;
            Bekle(Alan<LabelControl>(f, "lblOnizleme").Text.Contains(erkek.Soyad), "Soyadı önizlemesi gösterilmedi.");
            Tikla(f, "btnKaydet");
            Bekle(erkek.MedeniHal == MedeniHal.Evli && kadin.MedeniHal == MedeniHal.Evli, "Evlilik yapılmadı.");
            Bekle(kadin.Soyad == erkek.Soyad && m.Es(kadin) == erkek, "Kadın eşinin soyadını almadı ya da eş bağlanmadı.");
            NufusMudurlugu d = Disk();
            Bekle(d.Bul(kadin.Tc.Deger)!.Soyad == erkek.Soyad && d.Es(d.Bul(kadin.Tc.Deger)!)?.Tc == erkek.Tc,
                  $"Evlilik dosyaya yazılmadı (eski soyad {eskiSoyad}).");
        });

        Dene("akis-adres-hane", () =>
        {
            var hane = m.HaneGetir(aileli).Uyeler.ToList();
            Bekle(hane.Count >= 2, "Örnek kişinin hanesinde tek kişi var.");
            string yeniIl = aileli.Adres.Il == "İzmir" ? "Bursa" : "İzmir";
            using var f = new AdresFormu(aileli);
            f.Show();
            var giris = Alan<Kontroller.AdresGirisi>(f, "adresGirisi");
            var cmbIl = Alan<ComboBoxEdit>(giris, "cmbIl");
            cmbIl.Text = yeniIl;
            var cmbIlce = Alan<ComboBoxEdit>(giris, "cmbIlce");
            Bekle(cmbIlce.Properties.Items.Count > 0, "İl seçilince ilçe listesi dolmadı.");
            cmbIlce.Text = cmbIlce.Properties.Items[0]!.ToString();
            Alan<ComboBoxEdit>(giris, "cmbMahalle").Text = SahteVeriKaynaklari.Mahalleler[0];
            Alan<TextEdit>(giris, "txtDetay").Text = "Deneme Sok. No: 7";
            Bekle(Alan<CheckEdit>(f, "chkHane").Checked, "'Hanedeki herkesi taşı' varsayılan olarak işaretli değil.");
            Tikla(f, "btnKaydet");
            Bekle(hane.All(k => k.Adres.Il == yeniIl && k.Adres.Detay == "Deneme Sok. No: 7"), "Hanedeki herkes taşınmadı.");
            Bekle(SonMesaj().Contains($"{hane.Count} kişinin"), "Adres mesajı kişi sayısını göstermedi.");
            Bekle(Disk().Bul(hane[^1].Tc.Deger)!.Adres.Il == yeniIl, "Yeni adres dosyaya yazılmadı.");
        });

        Dene("akis-olum-onay-ve-dul", () =>
        {
            Vatandas olen = m.Vatandaslar.First(v => v.YasiyorMu && v.Cinsiyet == Cinsiyet.Erkek && v.YasHesapla() >= 60 && m.Es(v) is { YasiyorMu: true });
            Vatandas es = m.Es(olen)!;
            using var f = new OlumFormu(olen);
            f.Show();
            Mesaj.OnayCevabi = false;
            Tikla(f, "btnKaydet");
            Mesaj.OnayCevabi = true;
            Bekle(olen.YasiyorMu && f.Visible, "Onay 'Hayır' iken ölüm kaydı yapıldı.");
            Tikla(f, "btnKaydet");
            Bekle(!olen.YasiyorMu && es.MedeniHal == MedeniHal.Dul, "Ölüm kaydı yapılmadı ya da eş dul olmadı.");
            Bekle(Disk().Bul(olen.Tc.Deger)!.YasiyorMu == false, "Ölüm dosyaya yazılmadı.");
            Bekle(view.LocateByValue(nameof(VatandasSatiri.Tc), olen.Tc.Deger) == DevExpress.XtraGrid.GridControl.InvalidRowHandle,
                  "Vefat eden kişi listede görünmeye devam ediyor.");
        });

        Dene("akis-yeni-kayit-ve-duzeltme", () =>
        {
            int once = m.VatandasSayisi;
            Vatandas? v;
            using (var f = new VatandasFormu())
            {
                f.Show();
                Alan<TextEdit>(f, "txtAd").Text = "ışıl";
                Alan<TextEdit>(f, "txtSoyad").Text = "çiğdem";
                Alan<DateEdit>(f, "dtDogum").DateTime = new DateTime(2000, 5, 5);
                Alan<TextEdit>(f, "txtDogumYeri").Text = "Elazığ";
                var g = Alan<Kontroller.AdresGirisi>(f, "adresGirisi");
                g.AdresYaz(new Adres("Elazığ", SahteVeriKaynaklari.Ilceler[Array.IndexOf(SahteVeriKaynaklari.Iller, "Elazığ")][0],
                                     SahteVeriKaynaklari.Mahalleler[1], "Yeni; Sok. No: 3"));
                Tikla(f, "btnKaydet");
                v = f.Sonuc;
            }
            Bekle(v != null && m.VatandasSayisi == once + 1, "Yeni kayıt eklenmedi.");
            Bekle(v!.Ad == "Işıl" && v.Soyad == "ÇİĞDEM", $"Türkçe harf düzeltmesi yanlış: {v.Ad} {v.Soyad}.");
            Bekle(Disk().Bul(v.Tc.Deger) != null, "Yeni kayıt dosyaya yazılmadı.");

            using (var f = new VatandasFormu(v))
            {
                f.Show();
                Alan<TextEdit>(f, "txtMeslek").Text = "Öğretmen";
                Alan<TextEdit>(f, "txtTelefon").Text = "abc";
                Tikla(f, "btnKaydet");
                Bekle(v.Meslek != "Öğretmen" && f.Visible, "Geçersiz telefonla kayıt düzeltildi (yarım güncelleme).");
                Alan<TextEdit>(f, "txtTelefon").Text = "";
                Tikla(f, "btnKaydet");
            }
            Bekle(v.Meslek == "Öğretmen" && Disk().Bul(v.Tc.Deger)!.Meslek == "Öğretmen", "Kayıt düzeltmesi kaydedilmedi.");
        });

        Dene("akis-islem-gunlugu", () =>
        {
            Bekle(m.IslemKayitlari.Count >= 6, $"İşlem kaydı sayısı az: {m.IslemKayitlari.Count}.");
            Bekle(Disk().IslemKayitlari.Count == m.IslemKayitlari.Count, "İşlem kayıtları dosyaya eksik yazıldı.");
            Bekle(File.ReadAllText(Oturum.Gunluk.Dosya).Contains("Doğum"), "sistem.log'da doğum yok.");
        });

        Dene("akis-csv-disa-aktar", () =>
        {
            string hedef = Path.Combine(Path.GetTempPath(), "NufusDisaAktar_" + Guid.NewGuid().ToString("N"));
            try
            {
                ana.CsvDisaAktar(hedef);
                int satir = File.ReadAllLines(Path.Combine(hedef, CsvVeriDeposu.VatandasDosyasi)).Length;
                Bekle(satir == m.VatandasSayisi + 1, $"CSV'de {satir} satır var, {m.VatandasSayisi + 1} bekleniyordu.");
                Bekle(SonMesaj().Contains("aktarıldı"), "Dışa aktarma mesajı gösterilmedi.");
                string personel = File.ReadAllText(Path.Combine(hedef, CsvVeriDeposu.PersonelDosyasi));
                Bekle(m.Personeller.All(p => personel.Contains(p.KullaniciAdi) && !personel.Contains(p.SifreOzeti)),
                      "Dışa aktarılan personel dosyasında şifre özeti var.");
            }
            finally
            {
                if (Directory.Exists(hedef)) Directory.Delete(hedef, true);
            }
        });

        // Sunucu düşmüş gibi: her kayıt denemesi VeritabaniHatasi verir.
        IVeriDeposu gercekDepo = Oturum.Depo;
        Dene("akis-kayit-hatasi-mesaji", () =>
        {
            Oturum.Baslat(m, new BozukDepo(), Oturum.Gunluk);
            try
            {
                Vatandas v = m.Vatandaslar.First(x => x.YasiyorMu && x != aileli);
                int once = m.IslemKayitlari.Count;
                m.IslemYap(new AdresDegisikligiIslemi(v.Tc.Deger, new Adres("Bursa", "Nilüfer", "Merkez", "Kayıt Hatası Sok. 1")), Oturum.Yapan);
                Bekle(m.IslemKayitlari.Count == once + 1, "İşlem bellekte yapılmadı.");
                Bekle(!SonMesaj().Contains("İşlem yapılamadı"), "Kayıt hatası 'İşlem yapılamadı' olarak gösterildi (işlem aslında yapıldı).");
                Bekle(SonMesaj().Contains("Kaydedilemedi") && SonMesaj().Contains("tekrarlamayın"), "Kayıt hatası mesajı açık değil.");
            }
            finally
            {
                Oturum.Baslat(m, gercekDepo, Oturum.Gunluk);
            }
        });
        Dene("akis-kapanis-kayit-hatasi-sorar", () =>
        {
            Oturum.Baslat(m, new BozukDepo(), Oturum.Gunluk);
            Mesaj.OnayCevabi = false;   // "Yine de çıkılsın mı?" → Hayır
            try
            {
                var olay = new FormClosingEventArgs(CloseReason.None, false);
                typeof(AnaForm).GetMethod("AnaForm_FormClosing", BindingFlags.NonPublic | BindingFlags.Instance)!
                    .Invoke(ana, new object?[] { ana, olay });
                Bekle(olay.Cancel, "Kaydedilemeyen veri varken program sormadan kapanıyor.");
                Bekle(SonMesaj().Contains("kaybolur"), "Kapanışta veri kaybı uyarısı gösterilmedi.");
            }
            finally
            {
                Mesaj.OnayCevabi = true;
                Oturum.Baslat(m, gercekDepo, Oturum.Gunluk);
            }
        });
        Dene("akis-kayit-hatasi-sonra-yazilir", () =>
        {
            Oturum.Kaydet();
            Bekle(Disk().Vatandaslar.Any(x => x.Adres.Detay == "Kayıt Hatası Sok. 1"), "Sunucu dönünce kaçan değişiklik yazılmadı.");
        });

        ana.Hide();
        ana.Dispose();
        Dene("akis-kapali-ana-pencere-olay-almaz", () =>
        {
            int once = mesajlar.Count;
            m.VatandasEkle("Son", "Deneme", Cinsiyet.Erkek, new DateTime(1990, 1, 1), aileli.Adres, Oturum.Yapan);
            Bekle(mesajlar.Count == once, "Kapatılmış ana pencere hâlâ olay alıyor: " + SonMesaj());
        });

        sonuc.Add("--- Yakalanan mesajlar ---");
        sonuc.AddRange(mesajlar.Select(x => "  " + x.Replace("\n", " ")));
    }

    private static void Tikla(Control form, string dugme)
    {
        Alan<SimpleButton>(form, dugme).PerformClick();
        Application.DoEvents();
    }

    /// <summary>Belgenin ilk sayfasını PNG olarak verir (rapordaki çıktı görselleri için).</summary>
    private static DevExpress.XtraPrinting.ImageExportOptions IlkSayfaResmi() => new()
    {
        Format = ImageFormat.Png,
        PageRange = "1",
        Resolution = 150,
        ExportMode = DevExpress.XtraPrinting.ImageExportMode.SingleFilePageByPage
    };

    private static void Goruntule(Form form, string klasor, string ad, Size? boyut = null)
    {
        using (form)
        {
            form.StartPosition = FormStartPosition.Manual;
            form.Location = new Point(0, 0);
            form.WindowState = FormWindowState.Normal;
            form.ShowInTaskbar = false;
            if (boyut.HasValue) form.Size = boyut.Value;
            form.Show();
            for (int i = 0; i < 5; i++) { Application.DoEvents(); Thread.Sleep(60); }
            using var resim = new Bitmap(form.Width, form.Height);
            form.DrawToBitmap(resim, new Rectangle(Point.Empty, form.Size));
            resim.Save(Path.Combine(klasor, ad + ".png"), ImageFormat.Png);
            form.Hide();
        }
    }

    private static T Alan<T>(object nesne, string ad) =>
        (T)(nesne.GetType().GetField(ad, BindingFlags.Instance | BindingFlags.NonPublic)?.GetValue(nesne)
            ?? throw new MissingFieldException(nesne.GetType().Name, ad));

    /// <summary>İnternete çıkmadan istenen cevabı veren arama çeviricisi.</summary>
    private sealed class SahteCevirici : IAramaCevirici
    {
        public AramaFiltresi Filtre = new();
        public Exception? Hata;
        public bool Beklet, IptalEdildi;

        public async Task<AramaFiltresi> CevirAsync(string cumle, CancellationToken iptal = default)
        {
            if (Beklet)
            {
                iptal.Register(() => IptalEdildi = true);
                await Task.Delay(Timeout.Infinite, iptal);
            }
            return Hata == null ? Filtre : throw Hata;
        }
    }

    /// <summary>Kayıt denemesinde hep veritabanı hatası veren depo (sunucunun düştüğü durumu denemek için).</summary>
    private sealed class BozukDepo : IVeriDeposu
    {
        public bool VeriVarMi() => true;
        public NufusMudurlugu Yukle(Nufus.Gunluk.Gunlukcu? gunluk = null) => throw new VeritabaniHatasi("Deneme: sunucuya ulaşılamıyor.");
        public void Kaydet(NufusMudurlugu m) => throw new VeritabaniHatasi("Deneme: sunucuya ulaşılamıyor.");
    }
}

#endif
