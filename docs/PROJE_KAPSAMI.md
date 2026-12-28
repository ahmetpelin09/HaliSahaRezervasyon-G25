# Proje Kapsamı ve Mimari Tasarım Kararları

**Grup:** G25 (Ahmet Pelin & Ömer Faruk Türk)  
**Ders:** IYZ2209 Nesne Yönelimli Programlama

## 1. Onaylı Proje Kapsamı
* Tek aktif tesis olarak **Nova Halı Saha**'nın (3 saha) tek masaüstü uygulama üzerinden yönetilmesi.
* `17:00 - 02:00` çalışma saatleri (`00:00` ve sonrası gerçek takvim tarihine göre ertesi günde listelenir).
* Saha bazlı saat kuralları (Saha 1 ve 3: sadece tam saat, Saha 2: sadece buçuklu saat).
* Zaman aralığı çakışması engelleme.
* Tesis genelinde ortak ekipman stok havuzu, otomatik ücretsiz Top/Forma ataması ve temizlik/yenilenme (cooldown) süresi kontrolü.
* Sabit saatlik ücretlendirme (**`1.200,00 ₺ / saat`**; gündüz/akşam tarife farkı yoktur).
* Rezervasyon durum iş akışı (`Bekliyor`, `Onaylandi`, `Tamamlandi`, `IptalEdildi`).
* Satır içi (inline) müşteri girişi ile otomatik kayıt/yeniden kullanım, listeleme, arama, güncelleme ve rezervasyon bağı kontrolü ile güvenli silme (pasife alma yoktur).
* Başlangıç (seed) verisinde kurgusal müşteri veya örnek rezervasyon yer almaması.

## 2. Katman Sorumlulukları ve Bağımlılık Yönü
```
HaliSaha.UI  --->  HaliSaha.BLL  --->  HaliSaha.Entities
     |                                        ^
     +---- (Composition Root) ----> HaliSaha.DAL ----+
```
* **`HaliSaha.Entities`:** Hiçbir projeye bağımlı değildir. Domain varlıklarını, enumları, soyut politika/tarife sınıflarını, transfer modellerini ve repository arayüzlerini içerir.
* **`HaliSaha.DAL`:** Yalnızca `HaliSaha.Entities` projesine bağımlıdır. `MySqlConnector` ve `DbConnectionFactory` ile tüm SQL işlemlerini parametreli (`@param`) olarak yürütür. Transaction gereken rezervasyon ekleme/güncelleme işlemleri atomiktir.
* **`HaliSaha.BLL`:** Yalnızca `HaliSaha.Entities` projesine bağımlıdır. Repository arayüzleri üzerinden DAL ile iletişim kurar. Doğrulama, çakışma kontrolü, tesis havuzu bazlı ekipman cooldown algoritması ve sabit ücret hesabı bu katmandadır.
* **`HaliSaha.UI`:** `HaliSaha.DAL` yalnızca `Program.cs` içinde bağımlılıkların bağlanması (Composition Root) için kullanılır. Uygulama doğrudan **Nova Halı Saha** ana paneli (`FrmAnaPanel`) ile açılır; formlarda SQL sorgusu veya iş kuralı bulunmaz.

## 3. Kesin İş Kuralları
### Tesis, Sahalar ve Çalışma Saatleri
| Tesis | Saha | Saat Politikası | Çalışma Saatleri | Saatlik Ücret |
| --- | --- | --- | --- | --- |
| Nova Halı Saha | Saha 1 | Sadece Tam Saatler (`00:00-01:00`, `01:00-02:00`, `17:00-18:00` ... `23:00-00:00`) | `17:00 - 02:00` | `1.200,00 ₺` |
| Nova Halı Saha | Saha 2 | Sadece Buçuklu Saatler (`00:30-01:30`, `17:30-18:30` ... `23:30-00:30`) | `17:00 - 02:00` | `1.200,00 ₺` |
| Nova Halı Saha | Saha 3 | Sadece Tam Saatler (`00:00-01:00`, `01:00-02:00`, `17:00-18:00` ... `23:00-00:00`) | `17:00 - 02:00` | `1.200,00 ₺` |

* Gece `00:00` ve sonrasındaki saat dilimleri bir önceki günün listesinde değil, gerçek takvim tarihine göre **ertesi günün** altında gösterilir ve kaydedilir (ör. `23:30-00:30` seçili gün `23:30` başlangıç / ertesi gün `00:30` bitiş; `00:00-01:00`, `00:30-01:30`, `01:00-02:00` ise ertesi takvim gününde listelenir).

### Fiyatlandırma Kuralı
* Tüm sahalarda ve `17:00 - 02:00` arasındaki tüm saat dilimlerinde sabit **`1.200,00 ₺ / saat`** ücreti uygulanır.
* Gündüz/akşam ışıklandırmalı fiyat farkı yoktur.
* Top ve Forma ücretsiz (`0,00 ₺`) olarak otomatik atanır; toplam tutara yalnızca saha ücreti (`1.200,00 ₺`) ile kullanıcının seçtiği **Krampon** ve **Kaleci Eldiveni** tutarları (`50,00 ₺ / adet`) eklenir.

### Zaman Çakışması Kuralı
* Her rezervasyon tam 1 saatliktir (`bitis == baslangic.AddHours(1)`).
* Geçmiş tarih/saate yeni rezervasyon açılamaz.
* Aynı sahada aktif (`IptalEdildi` olmayan) bir kayıtla `yeniBaslangic < mevcutBitis && yeniBitis > mevcutBaslangic` kesişimi varsa kayıt reddedilir.

### Ekipman Havuzu ve Yenilenme (Cooldown) Algoritması
Ekipman stokları saha bazında ayrı değil, **Nova Halı Saha genelinde ortak bir stok havuzu** olarak yönetilir:

| Ekipman | Tesis Havuzu (Toplam Stok) | Yenilenme Süresi | Seçim / Atama Kuralı | Birim Ücret | Etkin Aralık |
| --- | --- | --- | --- | --- | --- |
| Top | 9 | 0 saat | Otomatik (`2` adet / saha), kullanıcı seçemez | `0,00 ₺` | `[macBaslangic, macBitis)` |
| Forma | 81 | 3 saat | Otomatik (`9` adet / saha), kullanıcı seçemez | `0,00 ₺` | `[macBaslangic, macBaslangic + 3 saat)` |
| Krampon | 45 | 2 saat | Kullanıcı seçebilir | `50,00 ₺` | `[macBaslangic, macBaslangic + 2 saat)` |
| Kaleci Eldiveni | 10 | 2 saat | Kullanıcı seçebilir | `50,00 ₺` | `[macBaslangic, macBaslangic + 2 saat)` |

`EkipmanServisi`, `IRezervasyonRepository.TesiseVeAraligaGoreAktifleriGetir` metoduyla **tesisteki tüm sahalara ait** ilgili aralıktaki aktif rezervasyonları çeker. Çift yönlü (ileriye ve geriye dönük) stok aşımını önlemek için yeni rezervasyonun etkin aralığı `[yeniBaslangic, yeniEtkinBitis)` içindeki tüm **30 dakikalık alt dilimleri** tarar. Her `t` dilimi için `mevcutBaslangic <= t && t < mevcutEtkinBitis` koşulunu sağlayan iptal edilmemiş rezervasyonların ekipman adetlerini toplar. Bulunan maksimum kullanım `maxKullanim` değerine göre kalan stok `Math.Max(0, ToplamStok - maxKullanim)` olarak belirlenir. Güncelleme sırasında düzenlenen rezervasyonun kendi eski kaydı hesaptan hariç tutulur.

### Müşteri Girişi Kuralı
* **Yeni Rezervasyon** sekmesinde müşteri seçimi için açılır liste (dropdown) veya ayrı hızlı müşteri ekleme penceresi bulunmaz.
* `Ad Soyad`, `Telefon` ve `E-posta` bilgileri doğrudan satır içi (inline) girilir.
* Telefon numarası benzersiz kabul edilir; sistemde mevcut bir kayıt varsa o müşteri rezervasyona bağlanır, yoksa yeni müşteri kaydı oluşturulur.
* Müşteriler için pasife alma akışı kaldırılmıştır; kayıtlar aktif olarak yönetilir, güncellenir ve bağlı rezervasyonu yoksa silinebilir (`RezervasyonuVarMi` kontrolü ile).

## 4. NYP Tasarım Kararları ve Gerekçeleri
* **Kapsülleme (`Rezervasyon`):** `Durum`, `ToplamTutar`, `SahaUcreti`, `EkipmanUcreti`, `OlusturmaTarihi` özellikleri `private set` ile korunmuştur. Durum geçişleri yalnızca `Onayla()`, `Tamamla()` ve `IptalEt()` metotlarıyla yapılır; geçersiz geçişlerde açıklayıcı `InvalidOperationException` fırlatılır.
* **Soyutlama (`Interfaces`):** `ITesisRepository`, `ISahaRepository`, `IMusteriRepository`, `IEkipmanRepository` ve `IRezervasyonRepository` arayüzleri sayesinde BLL katmanı MySQL teknolojisinden tamamen izole edilmiştir.
* **Kalıtım & Çok Biçimlilik:**
  * `SaatPolitikasi` -> `TamSaatPolitikasi`, `BucukluSaatPolitikasi`
  * `EkipmanPolitikasi` -> `TopPolitikasi`, `FormaPolitikasi`, `KramponPolitikasi`, `KaleciEldiveniPolitikasi` (`KullaniciSecilebilirMi`, `OtomatikAtamaAdedi` özellikleriyle otomatik ücretsiz ekipmanlar ve ücretli seçilebilir ekipmanlar politikadan yönetilir.)
  * `SahaTarifesi` -> Sabit `1.200,00 ₺ / saat` ücretlendirme yapısı alt sınıf üzerinden değiştirilmeden genişletilebilir.
  Yeni bir saat kuralı, ekipman politikası veya fiyat tarifesi eklendiğinde mevcut servis kodu değiştirilmeden yalnızca yeni alt sınıf eklenmesi yeterlidir.
