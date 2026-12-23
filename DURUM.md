# Çalışma durumu — 2026-12-20 (SQL Server'a geçiş) — TAMAMLANDI

Plan: `docs/superpowers/plans/2026-12-20-sql-sunucu.md` · Tasarım: `docs/superpowers/specs/2026-12-20-sql-sunucu-design.md`
Ayrıntılı kayıt (tüm kararlar, ertelenen küçük bulgular): `.superpowers/sdd/2026-12-20-sql-sunucu/progress.md`

## Bitenler (hepsi doğrulandı)

- Plan görevleri 1–5: SQL deposu, CSV → SQL aktarım, uygulama bağlantısı (Sunucu Ayarları, CSV'ye Dışa Aktar), şema + ER diyagramı + README.
- Son gözden geçirmenin 3 önemli bulgusu düzeltildi (önce başarısız olan testlerle):
  1. Sütuna sığmayan alan artık girişte reddediliyor (model + arayüz sınırı); eski CSV'deki uzun satır atlanıyor.
  2. Kaydedilemeyen veri varken kapanışta "Yine de çıkılsın mı?" soruluyor.
  3. Kayıt hatası "Kaydedilemedi … Aynı işlemi tekrarlamayın" olarak gösteriliyor.
- Son durum: 135 test geçiyor, otomatik arayüz kontrolü 32/32, çözüm 0 hata (tek uyarı DevExpress deneme sürümü).

## Ertelenen küçük bulgular (istenirse yapılır)

1. CSV aktarımında dosya (IO) hatası açılışta programı çökertebilir.
2. Bazı parametreler (Aciklama 1000, personel adı 40) sınırı aşarsa sessizce kesilir.
3. Commit onayı koparsa işlem kaydı iki kez yazılabilir (çok nadir).
4. Otomatik kontrol, açılışta hata olursa geçici veritabanını silmeyebilir.
5. Sunucu dönünce bağlantı havuzu birkaç saniye eski hatayı verebilir.
6. ayarlar.json yazılamazsa giriş ekranında yeni ayar kaybolur.
7. Kaydet'teki InvalidOperationException yakalaması fazla geniş.
8. "Bağlantıyı Dene" arayüzü birkaç saniye dondurur.
9. Veritabanı silme başarısız olursa SINGLE_USER modunda kalabilir.

## Sıradaki olası iş (kullanıcı isterse)

- Ders raporu (UML, GANT, ER, form görüntüleri, PDF çıktısı, Kaynaklar'da Claude).

## Proje raporu (2026-12-20)
- `docs/rapor/Nufus-Kayit-Sistemi-Rapor.docx` ve `.pdf` (25 sayfa, 20 şekil, 5 tablo), şablon: NTP-ÖrnekRapor Dosyası.pdf.
- Yeniden üretmek: `docs/rapor/rapor-olustur.ps1` (Word gerekir). Diyagramlar: `docs/rapor/diyagramlar/ciz.ps1`.
- Kullanıcının dolduracakları: kapakta ad/soyad/no ve logo, önsözde imza, GANT tarihleri.
- Claude adı yalnızca Sonuç'ta bir cümle ve Kaynaklar [12].
