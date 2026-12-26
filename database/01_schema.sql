CREATE DATABASE IF NOT EXISTS hali_saha_db
    CHARACTER SET utf8mb4
    COLLATE utf8mb4_turkish_ci;

USE hali_saha_db;

CREATE TABLE IF NOT EXISTS tesisler (
    id INT AUTO_INCREMENT PRIMARY KEY,
    ad VARCHAR(120) NOT NULL,
    adres VARCHAR(255) NOT NULL,
    telefon VARCHAR(25) NOT NULL,
    acilis_saati TIME NOT NULL DEFAULT '17:00:00',
    kapanis_saati TIME NOT NULL DEFAULT '02:00:00',
    aktif_mi TINYINT(1) NOT NULL DEFAULT 1,
    UNIQUE KEY uq_tesisler_ad (ad)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_turkish_ci;

CREATE TABLE IF NOT EXISTS sahalar (
    id INT AUTO_INCREMENT PRIMARY KEY,
    tesis_id INT NOT NULL,
    saha_adi VARCHAR(80) NOT NULL,
    bucuklu_saat_destekli TINYINT(1) NOT NULL DEFAULT 0,
    gunduz_saatlik_ucret DECIMAL(10, 2) NOT NULL,
    aksam_saatlik_ucret DECIMAL(10, 2) NOT NULL,
    aktif_mi TINYINT(1) NOT NULL DEFAULT 1,
    CONSTRAINT fk_sahalar_tesis FOREIGN KEY (tesis_id) REFERENCES tesisler(id),
    CONSTRAINT chk_sahalar_gunduz_ucret CHECK (gunduz_saatlik_ucret >= 0),
    CONSTRAINT chk_sahalar_aksam_ucret CHECK (aksam_saatlik_ucret >= 0),
    UNIQUE KEY uq_sahalar_tesis_ad (tesis_id, saha_adi),
    KEY idx_sahalar_tesis_id (tesis_id)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_turkish_ci;

CREATE TABLE IF NOT EXISTS musteriler (
    id INT AUTO_INCREMENT PRIMARY KEY,
    ad_soyad VARCHAR(120) NOT NULL,
    telefon VARCHAR(25) NOT NULL,
    eposta VARCHAR(150) NULL,
    aktif_mi TINYINT(1) NOT NULL DEFAULT 1,
    kayit_tarihi DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    UNIQUE KEY uq_musteriler_telefon (telefon),
    KEY idx_musteriler_ad_soyad (ad_soyad)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_turkish_ci;

CREATE TABLE IF NOT EXISTS ekipman_turleri (
    id INT AUTO_INCREMENT PRIMARY KEY,
    kod VARCHAR(30) NOT NULL,
    ad VARCHAR(80) NOT NULL,
    saha_basina_max_adet INT NOT NULL,
    yenilenme_suresi_saat INT NOT NULL,
    birim_kira_ucreti DECIMAL(10, 2) NOT NULL,
    UNIQUE KEY uq_ekipman_turleri_kod (kod),
    CONSTRAINT chk_ekipman_max_adet CHECK (saha_basina_max_adet > 0),
    CONSTRAINT chk_ekipman_yenilenme CHECK (yenilenme_suresi_saat >= 0),
    CONSTRAINT chk_ekipman_ucret CHECK (birim_kira_ucreti >= 0)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_turkish_ci;

CREATE TABLE IF NOT EXISTS rezervasyonlar (
    id INT AUTO_INCREMENT PRIMARY KEY,
    saha_id INT NOT NULL,
    musteri_id INT NOT NULL,
    baslangic_zamani DATETIME NOT NULL,
    bitis_zamani DATETIME NOT NULL,
    durum ENUM('Bekliyor', 'Onaylandi', 'Tamamlandi', 'IptalEdildi') NOT NULL DEFAULT 'Bekliyor',
    saha_ucreti DECIMAL(10, 2) NOT NULL,
    ekipman_ucreti DECIMAL(10, 2) NOT NULL DEFAULT 0.00,
    toplam_tutar DECIMAL(10, 2) NOT NULL,
    notlar VARCHAR(500) NULL,
    olusturma_tarihi DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    CONSTRAINT fk_rezervasyonlar_saha FOREIGN KEY (saha_id) REFERENCES sahalar(id),
    CONSTRAINT fk_rezervasyonlar_musteri FOREIGN KEY (musteri_id) REFERENCES musteriler(id),
    CONSTRAINT chk_rezervasyon_zaman CHECK (bitis_zamani > baslangic_zamani),
    CONSTRAINT chk_rezervasyon_ucret CHECK (saha_ucreti >= 0 AND ekipman_ucreti >= 0 AND toplam_tutar >= 0),
    KEY idx_rezervasyonlar_saha_zaman (saha_id, baslangic_zamani, bitis_zamani),
    KEY idx_rezervasyonlar_durum (durum),
    KEY idx_rezervasyonlar_musteri (musteri_id)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_turkish_ci;

CREATE TABLE IF NOT EXISTS rezervasyon_ekipmanlari (
    id INT AUTO_INCREMENT PRIMARY KEY,
    rezervasyon_id INT NOT NULL,
    ekipman_turu_id INT NOT NULL,
    adet INT NOT NULL,
    birim_ucret DECIMAL(10, 2) NOT NULL,
    ara_toplam DECIMAL(10, 2) NOT NULL,
    CONSTRAINT fk_rez_ekipman_rezervasyon FOREIGN KEY (rezervasyon_id) REFERENCES rezervasyonlar(id) ON DELETE CASCADE,
    CONSTRAINT fk_rez_ekipman_tur FOREIGN KEY (ekipman_turu_id) REFERENCES ekipman_turleri(id),
    CONSTRAINT chk_rez_ekipman_adet CHECK (adet > 0),
    CONSTRAINT chk_rez_ekipman_ucret CHECK (birim_ucret >= 0 AND ara_toplam >= 0),
    UNIQUE KEY uq_rez_ekipman (rezervasyon_id, ekipman_turu_id)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_turkish_ci;
