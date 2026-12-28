# Sınıf ve Veri Modeli

**Grup:** G25 (Ahmet Pelin & Ömer Faruk Türk)  
**Ders:** IYZ2209 Nesne Yönelimli Programlama  
**Tesis:** Nova Halı Saha (`17:00 - 02:00`, sabit `1.200,00 ₺ / saat`)

## 1. Sınıf Diyagramı (Class Diagram)

```mermaid
classDiagram
    class Tesis {
        +int Id
        +string Ad
        +string Adres
        +string Telefon
        +TimeSpan AcilisSaati
        +TimeSpan KapanisSaati
        +bool AktifMi
        +List~Saha~ Sahalar
    }

    class Saha {
        +int Id
        +int TesisId
        +string SahaAdi
        +bool BucukluSaatDestekli
        +decimal SaatlikUcret
        +bool AktifMi
        +List~Rezervasyon~ Rezervasyonlar
        +SaatPolitikasiGetir() SaatPolitikasi
        +TarifeGetir(TimeSpan) SahaTarifesi
    }

    class Musteri {
        +int Id
        +string AdSoyad
        +string Telefon
        +string Eposta
        +DateTime KayitTarihi
        +List~Rezervasyon~ Rezervasyonlar
    }

    class Rezervasyon {
        +int Id
        +int SahaId
        +int MusteriId
        +DateTime BaslangicZamani
        +DateTime BitisZamani
        +RezervasyonDurumu Durum
        +decimal SahaUcreti
        +decimal EkipmanUcreti
        +decimal ToplamTutar
        +DateTime OlusturmaTarihi
        +IReadOnlyList~RezervasyonEkipman~ Ekipmanlar
        +Onayla() void
        +Tamamla() void
        +IptalEt() void
        +BilgileriGuncelle(...) void
    }

    class RezervasyonEkipman {
        +int Id
        +int RezervasyonId
        +int EkipmanTuruId
        +int Adet
        +decimal BirimUcret
        +decimal AraToplam
    }

    class EkipmanTuru {
        +int Id
        +string Kod
        +string Ad
        +int SahaBasinaMaxAdet
        +int YenilenmeSuresiSaat
        +decimal BirimKiraUcreti
        +bool KullaniciSecilebilirMi
        +int OtomatikAtamaAdedi
        +PolitikaGetir() EkipmanPolitikasi
    }

    class IRezervasyonRepository {
        <<interface>>
        +IdIleGetir(int) Rezervasyon
        +Filtrele(RezervasyonFiltre) List~Rezervasyon~
        +TesiseVeAraligaGoreAktifleriGetir(int, DateTime, DateTime, int?) List~Rezervasyon~
        +CakismaVarMi(int, DateTime, DateTime, int?) bool
        +Ekle(Rezervasyon) int
        +Guncelle(Rezervasyon) void
        +DurumGuncelle(int, RezervasyonDurumu) void
    }

    class IMusteriRepository {
        <<interface>>
        +TumunuGetir(string?) List~Musteri~
        +IdIleGetir(int) Musteri
        +TelefonIleGetir(string) Musteri
        +Ekle(Musteri) int
        +Guncelle(Musteri) void
        +RezervasyonuVarMi(int) bool
        +Sil(int) void
    }

    class SaatPolitikasi {
        <<abstract>>
        +string PolitikaAdi
        +SaatGecerliMi(TimeSpan, TimeSpan) bool
        +UygunBaslangicSaatleriniUret(TimeSpan, TimeSpan) List~TimeSpan~
    }
    class TamSaatPolitikasi {
        +SaatGecerliMi(TimeSpan, TimeSpan) bool
        +UygunBaslangicSaatleriniUret(TimeSpan, TimeSpan) List~TimeSpan~
    }
    class BucukluSaatPolitikasi {
        +SaatGecerliMi(TimeSpan, TimeSpan) bool
        +UygunBaslangicSaatleriniUret(TimeSpan, TimeSpan) List~TimeSpan~
    }

    class EkipmanPolitikasi {
        <<abstract>>
        +EkipmanTuruEnum Tur
        +int SahaBasinaMaxAdet
        +int YenilenmeSuresiSaat
        +decimal BirimKiraUcreti
        +bool KullaniciSecilebilirMi
        +int OtomatikAtamaAdedi
        +KiralamaTutariHesapla(int) decimal
        +EtkinBitisZamaniHesapla(DateTime, DateTime) DateTime
    }
    class TopPolitikasi {
        +bool KullaniciSecilebilirMi = false
        +int OtomatikAtamaAdedi = 2
    }
    class FormaPolitikasi {
        +bool KullaniciSecilebilirMi = false
        +int OtomatikAtamaAdedi = 9
    }
    class KramponPolitikasi {
        +bool KullaniciSecilebilirMi = true
        +int OtomatikAtamaAdedi = 0
    }
    class KaleciEldiveniPolitikasi {
        +bool KullaniciSecilebilirMi = true
        +int OtomatikAtamaAdedi = 0
    }

    class SahaTarifesi {
        <<abstract>>
        +decimal SaatlikUcret
        +string TarifeAdi
        +TutarHesapla(int) decimal
    }
    class GunduzTarifesi
    class AksamIsiklandirmaliTarife

    Tesis "1" --> "*" Saha
    Saha "1" --> "*" Rezervasyon
    Musteri "1" --> "*" Rezervasyon
    Rezervasyon "1" --> "*" RezervasyonEkipman
    EkipmanTuru "1" --> "*" RezervasyonEkipman

    SaatPolitikasi <|-- TamSaatPolitikasi
    SaatPolitikasi <|-- BucukluSaatPolitikasi

    EkipmanPolitikasi <|-- TopPolitikasi
    EkipmanPolitikasi <|-- FormaPolitikasi
    EkipmanPolitikasi <|-- KramponPolitikasi
    EkipmanPolitikasi <|-- KaleciEldiveniPolitikasi

    SahaTarifesi <|-- GunduzTarifesi
    SahaTarifesi <|-- AksamIsiklandirmaliTarife

    Saha ..> SaatPolitikasi : kullanır
    Saha ..> SahaTarifesi : kullanır
    EkipmanTuru ..> EkipmanPolitikasi : üretir
    IRezervasyonRepository ..> Rezervasyon : yönetir
    IMusteriRepository ..> Musteri : yönetir
```

> **Not:** `IMusteriRepository` arayüzünden `PasifeAl` metodu kaldırılmış; bağlı rezervasyon kontrolü ve güvenli silme için `RezervasyonuVarMi` ve `Sil` metotları eklenmiştir. Müşteriler `Yeni Rezervasyon` sekmesinden satır içi girilerek `TelefonIleGetir` ile kontrol edilir; kayıt yoksa `Ekle`, mevcutsa doğrudan var olan kayıt kullanılır. Ekipman stok kontrolünde ise tesis genelindeki havuzu taramak için `IRezervasyonRepository.TesiseVeAraligaGoreAktifleriGetir` metodu kullanılır.

## 2. Veritabanı ER Diyagramı

```mermaid
erDiagram
    tesisler ||--o{ sahalar : "sahiptir"
    sahalar ||--o{ rezervasyonlar : "alır"
    musteriler ||--o{ rezervasyonlar : "oluşturur"
    rezervasyonlar ||--o{ rezervasyon_ekipmanlari : "içerir"
    ekipman_turleri ||--o{ rezervasyon_ekipmanlari : "tanımlar"

    tesisler {
        int id PK
        varchar ad UK
        varchar adres
        varchar telefon
        time acilis_saati "DEFAULT '17:00:00'"
        time kapanis_saati "DEFAULT '02:00:00'"
        tinyint aktif_mi "DEFAULT 1"
    }

    sahalar {
        int id PK
        int tesis_id FK
        varchar saha_adi
        tinyint bucuklu_saat_destekli "DEFAULT 0"
        decimal gunduz_saatlik_ucret "1200.00"
        decimal aksam_saatlik_ucret "1200.00"
        tinyint aktif_mi "DEFAULT 1"
    }

    musteriler {
        int id PK
        varchar ad_soyad
        varchar telefon UK
        varchar eposta
        tinyint aktif_mi "DEFAULT 1"
        datetime kayit_tarihi "DEFAULT CURRENT_TIMESTAMP"
    }

    ekipman_turleri {
        int id PK
        varchar kod UK
        varchar ad
        int saha_basina_max_adet
        int yenilenme_suresi_saat
        decimal birim_kira_ucreti
    }

    rezervasyonlar {
        int id PK
        int saha_id FK
        int musteri_id FK
        datetime baslangic_zamani
        datetime bitis_zamani
        enum durum "DEFAULT 'Bekliyor'"
        decimal saha_ucreti
        decimal ekipman_ucreti "DEFAULT 0.00"
        decimal toplam_tutar
        varchar notlar
        datetime olusturma_tarihi "DEFAULT CURRENT_TIMESTAMP"
    }

    rezervasyon_ekipmanlari {
        int id PK
        int rezervasyon_id FK
        int ekipman_turu_id FK
        int adet
        decimal birim_ucret
        decimal ara_toplam
    }
```

## 3. Başlangıç (Seed) Verisi Özeti

| Tablo | Kayıt Özeti |
| --- | --- |
| `tesisler` | Tek kayıt: **Nova Halı Saha** (`acilis_saati = '17:00:00'`, `kapanis_saati = '02:00:00'`). |
| `sahalar` | **Saha 1** (tam saat), **Saha 2** (tam ve buçuklu saat), **Saha 3** (tam saat). Tüm sahalarda sabit `1.200,00 ₺ / saat`. |
| `ekipman_turleri` | **Top** (`9` adet, `0` sa, oto `2`, `0,00 ₺`, seçilemez), **Forma** (`81` adet, `3` sa, oto `9`, `0,00 ₺`, seçilemez), **Krampon** (`45` adet, `2` sa, seçilebilir, `50,00 ₺`), **Kaleci Eldiveni** (`10` adet, `2` sa, seçilebilir, `50,00 ₺`). |
| `musteriler` | Başlangıç kaydı yok (kurgusal müşteri eklenmez). |
| `rezervasyonlar` | Başlangıç kaydı yok (örnek rezervasyon eklenmez). |
