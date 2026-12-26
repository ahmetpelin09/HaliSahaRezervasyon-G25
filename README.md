# Halı Saha Rezervasyon ve Kiralama Sistemi

**Grup:** G25 — Ahmet Pelin & Ömer Faruk Türk  
**Ders:** IYZ2209 Nesne Yönelimli Programlama

## Proje Amacı
Halı saha rezervasyonlarını, ekipman kiralama ve müşteri kayıtlarını katmanlı Nesne Yönelimli Programlama (NYP) mimarisiyle yöneten masaüstü uygulamasıdır. Bu sürüm projenin **1. Adım (Başlangıç / Proje İskeleti)** halini içerir.

## Kullanılan Teknolojiler
* **Dil & Çatı:** C#, .NET 8.0 (`net8.0` / `net8.0-windows`), Windows Forms
* **Veritabanı:** MySQL (`MySqlConnector` 2.6.2)
* **Yapılandırma:** `Microsoft.Extensions.Configuration` & `Microsoft.Extensions.Configuration.Json` (8.0.0)

## Katmanlı Mimari Özeti
1. **`HaliSaha.Entities`:** Varlıklar, enumlar, politika/tarife sınıfları, modeller ve repository arayüzleri.
2. **`HaliSaha.DAL`:** MySQL veri erişim katmanı (`MySqlConnector` ve `HaliSaha.Entities` bağımlı).
3. **`HaliSaha.BLL`:** İş kuralları ve servis katmanı (yalnızca `HaliSaha.Entities` bağımlı).
4. **`HaliSaha.UI`:** Windows Forms kullanıcı arayüzü (Composition Root için `Entities`, `BLL` ve `DAL` referansları).

## Yerel Yapılandırma
Gerçek bağlantı bilgileri güvenlik nedeniyle depoda tutulmaz. Çalıştırmadan önce `HaliSaha.UI/appsettings.example.json` dosyasını `HaliSaha.UI/appsettings.json` olarak kopyalayıp kendi MySQL bilgilerinizi giriniz.
