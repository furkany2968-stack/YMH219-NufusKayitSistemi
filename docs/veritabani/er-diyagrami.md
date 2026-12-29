# Veritabanı — ER diyagramı

Veritabanı: **NufusKayitDemo** (SQL Server Express, harmanlama `Turkish_CI_AS`).
Tabloları oluşturan betik: [sema.sql](sema.sql). Program da açılışta aynı betiği çalıştırır (`SqlVeriDeposu.TabloSemasi`).

```mermaid
erDiagram
    VATANDASLAR {
        char(11) Tc PK
        nvarchar(40) Ad
        nvarchar(40) Soyad
        nvarchar(10) Cinsiyet
        date DogumTarihi
        nvarchar(60) DogumYeri
        char(11) AnneTc FK "NULL olabilir"
        char(11) BabaTc FK "NULL olabilir"
        char(11) EsTc FK "NULL olabilir"
        nvarchar(20) MedeniHal
        nvarchar(20) KanGrubu
        nvarchar(100) Meslek
        nvarchar(40) KizlikSoyadi "NULL olabilir"
        nvarchar(40) Il
        nvarchar(40) Ilce
        nvarchar(60) Mahalle
        nvarchar(250) AdresDetay
        date OlumTarihi "NULL: yaşıyor"
        varchar(20) Telefon "NULL olabilir"
        nvarchar(100) Eposta "NULL olabilir"
    }
    PERSONELLER {
        nvarchar(40) KullaniciAdi PK
        nvarchar(40) Ad
        nvarchar(40) Soyad
        nvarchar(20) Yetki
        varchar(200) SifreOzeti "PBKDF2"
    }
    ISLEMKAYITLARI {
        int Id PK "IDENTITY"
        datetime2 Tarih
        nvarchar(30) Tur
        varchar(11) Tc "FK değil: silinen kişinin geçmişi kalır"
        nvarchar(1000) Aciklama
        nvarchar(40) Personel FK
    }

    VATANDASLAR |o--o{ VATANDASLAR : "anne (AnneTc)"
    VATANDASLAR |o--o{ VATANDASLAR : "baba (BabaTc)"
    VATANDASLAR |o--o| VATANDASLAR : "eş (EsTc)"
    PERSONELLER ||--o{ ISLEMKAYITLARI : "yapar"
    VATANDASLAR |o..o{ ISLEMKAYITLARI : "ilgili kişi (Tc, mantıksal)"
```

## Tablolar

| Tablo | Anahtar | Açıklama |
|---|---|---|
| `Vatandaslar` | `Tc` | Kişi bilgileri ve adres. Anne, baba ve eş aynı tablodaki başka satırları gösterir (öz-ilişki, foreign key). |
| `Personeller` | `KullaniciAdi` | Sisteme giriş yapan memur ve müdür. Şifre açık değil, tuzlu PBKDF2 özeti olarak saklanır. |
| `IslemKayitlari` | `Id` (otomatik artan) | Yapılan her nüfus işlemi. Yalnız eklenir, değiştirilmez. `Personel` foreign key'dir; `Tc` bilerek foreign key yapılmamıştır, böylece silinen kaydın işlem geçmişi korunur. |

## Kurallar

- Bir kişi silinmeden önce, onu anne/baba/eş olarak gösteren bağlantılar boşaltılır (program ayrıca bağlı kişisi olanın silinmesine izin vermez).
- Her kaydetme tek bir transaction'dır: bir satırda hata olursa hiçbir değişiklik yazılmaz.
- Kaydetmede yalnız değişen satırlar yazılır (son yüklenen/yazılan halle karşılaştırılarak).
