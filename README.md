# Halı Saha Rezervasyon ve Kiralama Sistemi

Bursa Uludağ Üniversitesi Yönetim Bilişim Sistemleri bölümü **IYZ2209 Nesne Yönelimli Programlama** dersi dönem projesi.

**Grup:** G25  
**Üyeler:** Ahmet Pelin, Ömer Faruk Türk  
**İş Takip Panosu:** https://github.com/ahmetpelin09/HaliSahaRezervasyon-G25

## Proje Hakkında
Gençlergücü, Kafkas Spor ve Nova halı saha tesisleri için saha rezervasyonu, saat çakışma kontrolü, ekipman kiralama (top, forma, krampon, kaleci eldiveni) ve müşteri kayıtlarını takip eden C# Windows Forms masaüstü uygulamasıdır.

## Kullanılan Teknolojiler
* C# ve .NET 8.0 (Windows Forms)
* MySQL (`MySqlConnector`)
* Katmanlı Mimari (Entities, DAL, BLL, UI)

## Proje Yapısı
* **HaliSaha.Entities:** Temel model sınıfları, enumlar, tarife/politika sınıfları ve arayüzler.
* **HaliSaha.DAL:** MySQL veritabanı bağlantısı ve parametreli SQL sorguları.
* **HaliSaha.BLL:** Rezervasyon çakışma kontrolü, ekipman stok ve yenilenme kuralları.
* **HaliSaha.UI:** Windows Forms ekranları.

## Kurulum ve Ayarlar
Veritabanı şifreleri depoya eklenmemiştir. Projeyi kendi bilgisayarınızda çalıştırmadan önce:
1. `HaliSaha.UI/appsettings.example.json` dosyasını kopyalayıp aynı yere `appsettings.json` adıyla kaydedin.
2. Dosyanın içine kendi yerel MySQL sunucu, kullanıcı adı ve şifre bilgilerinizi yazın.
3. `HaliSahaRezervasyon.sln` dosyasını Visual Studio ile açıp `HaliSaha.UI` projesini başlangıç projesi yaparak çalıştırın.
