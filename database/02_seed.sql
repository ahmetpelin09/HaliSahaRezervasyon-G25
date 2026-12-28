INSERT IGNORE INTO tesisler (id, ad, adres, telefon, acilis_saati, kapanis_saati, aktif_mi) VALUES
    (1, 'Nova Halı Saha', 'Balat Mah. Park Bulvarı No:25, Nilüfer / Bursa', '0224 555 03 03', '17:00:00', '02:00:00', 1);

INSERT IGNORE INTO sahalar (id, tesis_id, saha_adi, bucuklu_saat_destekli, gunduz_saatlik_ucret, aksam_saatlik_ucret, aktif_mi) VALUES
    (1, 1, 'Saha 1', 0, 1200.00, 1200.00, 1),
    (2, 1, 'Saha 2', 1, 1200.00, 1200.00, 1),
    (3, 1, 'Saha 3', 0, 1200.00, 1200.00, 1);

INSERT IGNORE INTO ekipman_turleri (id, kod, ad, saha_basina_max_adet, yenilenme_suresi_saat, birim_kira_ucreti) VALUES
    (1, 'TOP', 'Top', 9, 0, 0.00),
    (2, 'FORMA', 'Forma', 81, 3, 0.00),
    (3, 'KRAMPON', 'Krampon', 45, 2, 50.00),
    (4, 'ELDIVEN', 'Kaleci Eldiveni', 10, 2, 50.00);
