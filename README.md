# Halı Saha Rezervasyon ve Kiralama Sistemi

**Bursa Uludağ Üniversitesi — Yönetim Bilişim Sistemleri**  
**Ders:** IYZ2209 Nesne Yönelimli Programlama  
**Grup:** G25  
**Ekip Üyeleri:** Ahmet Pelin, Ömer Faruk Türk  
**GitHub Projects Pano Bağlantısı:** `[BURAYA_GITHUB_PROJECTS_URL_EKLENECEK]`

---

## Proje Amacı
**Nova Halı Saha** tesisini (3 saha) tek bir masaüstü uygulama üzerinden yönetmeyi sağlayan; saha bazlı saat politikalarını, gece yarısı devri (`17:00 - 02:00`) destekli zaman çakışması denetimini, tesis genelindeki ortak ekipman stok havuzu ve yenilenme (cooldown) sürelerini, sabit saatlik ücretlendirmeyi ve durum iş akışlarını katmanlı Nesne Yönelimli Programlama (NYP) mimarisiyle uygulayan sistemdir.

## Temel İş Kuralları (Özet)
* **Tek Tesis:** **Nova Halı Saha** (`Saha 1`: sadece tam saat, `Saha 2`: sadece buçuklu saat, `Saha 3`: sadece tam saat).
* **Çalışma Saatleri:** `17:00 - 02:00` (gece `00:00` ve sonrası gerçek takvim tarihine göre ertesi günün altında gösterilir: Saha 1/3 için `00:00-01:00`, `01:00-02:00`, `17:00-18:00`..`23:00-00:00`; Saha 2 için `00:30-01:30`, `17:30-18:30`..`23:30-00:30`).
* **Fiyatlandırma:** Tüm sahalarda ve tüm saat dilimlerinde sabit **`1.200,00 ₺ / saat`** (gündüz/akşam fiyat farkı yoktur).
* **Ekipman Havuzu (Tesis Geneli Ortak Stok):**
  * **Top:** Toplam **9** adet, yenilenme **0 saat**, saha başına otomatik **2** adet, **0,00 ₺** (kullanıcı seçemez).
  * **Forma:** Toplam **81** adet, yenilenme **3 saat**, saha başına otomatik **9** adet, **0,00 ₺** (kullanıcı seçemez).
  * **Krampon:** Toplam **45** adet, yenilenme **2 saat**, kullanıcı seçilebilir, **50,00 ₺ / adet**.
  * **Kaleci Eldiveni:** Toplam **10** adet, yenilenme **2 saat**, kullanıcı seçilebilir, **50,00 ₺ / adet**.
* **Müşteri Yönetimi:** Müşteri bilgileri (`Ad Soyad`, `Telefon`, `E-posta`) doğrudan **Yeni Rezervasyon** sekmesinde satır içi (inline) girilir; müşteri açılır listesi (dropdown) veya ayrı hızlı ekleme penceresi yoktur. Pasife alma (`PasifeAl`) işlemi bulunmaz ve veritabanı başlangıç verisinde kurgusal müşteri veya örnek rezervasyon yer almaz.

## Teknoloji Yığını
* **Dil & Çatı:** C#, .NET 8.0 (`net8.0` / `net8.0-windows`), Windows Forms
* **Veritabanı:** MySQL 8.0+ (`MySqlConnector` 2.6.2)
* **Yapılandırma:** `Microsoft.Extensions.Configuration` & `Microsoft.Extensions.Configuration.Json` (8.0.0)

## Çözüm (Solution) Mimarisi
1. `HaliSaha.Entities`: Varlıklar, enumlar, soyut politika/tarife sınıfları, modeller ve repository arayüzleri.
2. `HaliSaha.DAL`: `DbConnectionFactory` ve parametreli SQL (`@param`) kullanan MySQL repository implementasyonları.
3. `HaliSaha.BLL`: İş kuralları, doğrulamalar, çakışma denetimi, 30 dakikalık dilim tabanlı tesis havuzu ekipman yenilenme algoritması ve sabit ücretlendirme servisleri.
4. `HaliSaha.UI`: Windows Forms ekranları (`FrmAnaPanel`, `FrmRezervasyonGuncelle`) ve Composition Root (`Program.cs`).

## Kurulum Adımları
1. **Veritabanını Oluşturun:**
   MySQL Workbench veya MySQL CLI üzerinden aşağıdaki betikleri sırasıyla çalıştırın:
   ```sql
   SOURCE database/01_schema.sql;
   SOURCE database/02_seed.sql;
   ```
   > `02_seed.sql` yalnızca **Nova Halı Saha**, 3 sahasını ve 4 ekipman türünü ekler; kurgusal müşteri veya örnek rezervasyon içermez.
2. **Bağlantı Dizesini Yapılandırın:**
   `HaliSaha.UI/appsettings.example.json` dosyasını referans alarak `HaliSaha.UI/appsettings.json` dosyasındaki `Uid` ve `Pwd` alanlarını yerel MySQL bilgilerinize göre güncelleyin:
   ```json
   {
     "ConnectionStrings": {
       "HaliSahaDb": "Server=localhost;Port=3306;Database=hali_saha_db;Uid=KULLANICI_ADI;Pwd=PAROLA;"
     }
   }
   ```
   > `appsettings.json` güvenlik amacıyla `.gitignore` içinde hariç tutulmuştur.
3. **Derleyin ve Çalıştırın:**
   ```powershell
   dotnet restore HaliSahaRezervasyon.sln
   dotnet build HaliSahaRezervasyon.sln
   dotnet run --project HaliSaha.UI/HaliSaha.UI.csproj
   ```

## Kullanım Özeti
Uygulama doğrudan **Nova Halı Saha** ana paneli (`FrmAnaPanel`) ile açılır:
1. **Yeni Rezervasyon Sekmesi:** Saha ve tarih seçildiğinde sahanın `SaatPolitikasi`'na uygun `17:00 - 02:00` saat dilimleri (gece yarısı devri dahil) `[DOLU]`, `[ÇAKIŞIYOR]`, `[GEÇMİŞ]` veya `Müsait` olarak listelenir. Müşteri bilgileri (`Ad Soyad`, `Telefon`, `E-posta`) doğrudan bu sekmede satır içi girilir; telefon numarası sistemde kayıtlıysa mevcut müşteri otomatik olarak kullanılır, değilse yeni müşteri oluşturulur. Top (2 adet) ve Forma (9 adet) her rezervasyona otomatik ve ücretsiz eklenir; Krampon ve Kaleci Eldiveni için tesis havuzu kalan stokları ve toplam ücret (`1.200,00 ₺` + seçilen ekipmanlar) canlı olarak hesaplanır.
2. **Rezervasyon Yönetimi Sekmesi:** Saha, tarih aralığı, durum ve müşteri adına/telefonuna göre filtreleme yapılır. Seçili kaydın ekipmanları görüntülenir; `Onayla`, `Tamamla`, `İptal Et` ve `Güncelle` işlemleri durum kurallarına uygun olarak çalıştırılır.
3. **Müşteriler Sekmesi:** Müşteri listeleme, arama, güncelleme ve onaylı silme işlemleri gerçekleştirilir (bağlı rezervasyonu olan müşterilerin silinmesi BLL tarafından engellenir; pasife alma özelliği yoktur).

## Dokümantasyon
* [docs/PROJE_KAPSAMI.md](docs/PROJE_KAPSAMI.md)
* [docs/SINIF_VE_VERI_MODELI.md](docs/SINIF_VE_VERI_MODELI.md)
* [docs/TEST_SENARYOLARI.md](docs/TEST_SENARYOLARI.md)
