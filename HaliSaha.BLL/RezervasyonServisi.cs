using HaliSaha.Entities.Entities;
using HaliSaha.Entities.Interfaces;
using HaliSaha.Entities.Models;
using HaliSaha.Entities.Policies;

namespace HaliSaha.BLL;

public class RezervasyonServisi
{
    private readonly ITesisRepository _tesisRepository;
    private readonly ISahaRepository _sahaRepository;
    private readonly IMusteriRepository _musteriRepository;
    private readonly IRezervasyonRepository _rezervasyonRepository;
    private readonly EkipmanServisi _ekipmanServisi;
    private readonly MusteriServisi _musteriServisi;

    public RezervasyonServisi(
        ITesisRepository tesisRepository,
        ISahaRepository sahaRepository,
        IMusteriRepository musteriRepository,
        IRezervasyonRepository rezervasyonRepository,
        EkipmanServisi ekipmanServisi,
        MusteriServisi musteriServisi)
    {
        _tesisRepository = tesisRepository;
        _sahaRepository = sahaRepository;
        _musteriRepository = musteriRepository;
        _rezervasyonRepository = rezervasyonRepository;
        _ekipmanServisi = ekipmanServisi;
        _musteriServisi = musteriServisi;
    }

    public List<SaatDilimiDurumu> GunlukSaatDilimleriniGetir(
        int sahaId,
        DateTime tarih,
        int? haricRezervasyonId = null)
    {
        Saha? saha = _sahaRepository.IdIleGetir(sahaId);
        if (saha == null)
        {
            throw new InvalidOperationException("Seçilen saha bulunamadı.");
        }

        Tesis? tesis = _tesisRepository.IdIleGetir(saha.TesisId);
        if (tesis == null)
        {
            throw new InvalidOperationException("Seçilen sahanın tesisi bulunamadı.");
        }

        SaatPolitikasi politika = saha.SaatPolitikasiGetir();
        List<TimeSpan> baslangicSaatleri = politika.UygunBaslangicSaatleriniUret(tesis.AcilisSaati, tesis.KapanisSaati);

        DateTime gunBaslangic = tarih.Date;
        DateTime gunBitis = gunBaslangic.AddDays(1).AddHours(1);
        List<Rezervasyon> aktifRezervasyonlar = _rezervasyonRepository.SahayaVeAraligaGoreAktifleriGetir(
            sahaId,
            gunBaslangic,
            gunBitis,
            haricRezervasyonId);

        DateTime simdi = DateTime.Now;
        List<SaatDilimiDurumu> sonuc = new();

        foreach (TimeSpan baslangicSaati in baslangicSaatleri)
        {
            DateTime baslangic = gunBaslangic.Add(baslangicSaati);
            DateTime bitis = baslangic.AddHours(1);
            SahaTarifesi tarife = saha.TarifeGetir(baslangicSaati);

            bool tamEslesme = false;
            bool cakisma = false;

            foreach (Rezervasyon r in aktifRezervasyonlar)
            {
                if (r.BaslangicZamani == baslangic && r.BitisZamani == bitis)
                {
                    tamEslesme = true;
                    break;
                }
            }

            if (!tamEslesme)
            {
                foreach (Rezervasyon r in aktifRezervasyonlar)
                {
                    if (baslangic < r.BitisZamani && bitis > r.BaslangicZamani)
                    {
                        cakisma = true;
                        break;
                    }
                }
            }

            bool musaitMi;
            string durumMetni;

            if (tamEslesme)
            {
                musaitMi = false;
                durumMetni = "DOLU";
            }
            else if (cakisma)
            {
                musaitMi = false;
                durumMetni = "ÇAKIŞIYOR";
            }
            else if (baslangic < simdi)
            {
                musaitMi = false;
                durumMetni = "GEÇMİŞ";
            }
            else
            {
                musaitMi = true;
                durumMetni = "Müsait";
            }

            sonuc.Add(new SaatDilimiDurumu
            {
                Baslangic = baslangic,
                Bitis = bitis,
                MusaitMi = musaitMi,
                DurumMetni = durumMetni,
                SaatlikUcret = tarife.TutarHesapla(1),
                TarifeAdi = tarife.TarifeAdi
            });
        }

        return sonuc;
    }

    public UcretOzeti UcretHesapla(
        int sahaId,
        DateTime baslangicZamani,
        DateTime bitisZamani,
        List<EkipmanSecimi>? ekipmanAdetleri)
    {
        Saha? saha = _sahaRepository.IdIleGetir(sahaId);
        if (saha == null)
        {
            throw new InvalidOperationException("Seçilen saha bulunamadı.");
        }

        SahaTarifesi tarife = saha.TarifeGetir(baslangicZamani.TimeOfDay);
        decimal sahaUcreti = tarife.TutarHesapla(1);
        decimal ekipmanUcreti = _ekipmanServisi.EkipmanToplamUcretiHesapla(ekipmanAdetleri);

        return new UcretOzeti
        {
            SahaUcreti = sahaUcreti,
            EkipmanUcreti = ekipmanUcreti,
            ToplamTutar = sahaUcreti + ekipmanUcreti,
            TarifeAdi = tarife.TarifeAdi
        };
    }

    public Rezervasyon RezervasyonOlustur(RezervasyonIstegi istek)
    {
        DogrulanmisRezervasyonBilgisi bilgi = RezervasyonIsteginiDogrula(istek, null);

        Rezervasyon rezervasyon = new(
            bilgi.Saha.Id,
            bilgi.MusteriId,
            istek.BaslangicZamani,
            istek.BitisZamani,
            bilgi.SahaUcreti,
            bilgi.Ekipmanlar,
            istek.Notlar);

        int id = _rezervasyonRepository.Ekle(rezervasyon);
        Rezervasyon? kaydedilen = _rezervasyonRepository.IdIleGetir(id);
        return kaydedilen != null ? kaydedilen : rezervasyon;
    }

    public Rezervasyon RezervasyonGuncelle(RezervasyonIstegi istek)
    {
        if (!istek.RezervasyonId.HasValue || istek.RezervasyonId.Value <= 0)
        {
            throw new InvalidOperationException("Güncellenecek rezervasyon seçilmedi.");
        }

        Rezervasyon? mevcut = _rezervasyonRepository.IdIleGetir(istek.RezervasyonId.Value);
        if (mevcut == null)
        {
            throw new InvalidOperationException("Güncellenecek rezervasyon bulunamadı.");
        }

        if (mevcut.Durum == Entities.Enums.RezervasyonDurumu.Tamamlandi ||
            mevcut.Durum == Entities.Enums.RezervasyonDurumu.IptalEdildi)
        {
            throw new InvalidOperationException(
                $"{Rezervasyon.DurumMetniGetir(mevcut.Durum)} durumundaki rezervasyon güncellenemez.");
        }

        DogrulanmisRezervasyonBilgisi bilgi = RezervasyonIsteginiDogrula(istek, mevcut.Id);

        mevcut.BilgileriGuncelle(
            bilgi.Saha.Id,
            bilgi.MusteriId,
            istek.BaslangicZamani,
            istek.BitisZamani,
            bilgi.SahaUcreti,
            bilgi.Ekipmanlar,
            istek.Notlar);

        _rezervasyonRepository.Guncelle(mevcut);
        Rezervasyon? guncel = _rezervasyonRepository.IdIleGetir(mevcut.Id);
        return guncel != null ? guncel : mevcut;
    }

    public void RezervasyonOnayla(int rezervasyonId)
    {
        Rezervasyon? rezervasyon = _rezervasyonRepository.IdIleGetir(rezervasyonId);
        if (rezervasyon == null)
        {
            throw new InvalidOperationException("Rezervasyon bulunamadı.");
        }

        rezervasyon.Onayla();
        _rezervasyonRepository.DurumGuncelle(rezervasyon.Id, rezervasyon.Durum);
    }

    public void RezervasyonTamamla(int rezervasyonId)
    {
        Rezervasyon? rezervasyon = _rezervasyonRepository.IdIleGetir(rezervasyonId);
        if (rezervasyon == null)
        {
            throw new InvalidOperationException("Rezervasyon bulunamadı.");
        }

        rezervasyon.Tamamla();
        _rezervasyonRepository.DurumGuncelle(rezervasyon.Id, rezervasyon.Durum);
    }

    public void RezervasyonIptalEt(int rezervasyonId)
    {
        Rezervasyon? rezervasyon = _rezervasyonRepository.IdIleGetir(rezervasyonId);
        if (rezervasyon == null)
        {
            throw new InvalidOperationException("Rezervasyon bulunamadı.");
        }

        rezervasyon.IptalEt();
        _rezervasyonRepository.DurumGuncelle(rezervasyon.Id, rezervasyon.Durum);
    }

    public List<Rezervasyon> RezervasyonlariFiltrele(RezervasyonFiltre filtre)
    {
        return _rezervasyonRepository.Filtrele(filtre);
    }

    public Rezervasyon? RezervasyonGetir(int rezervasyonId)
    {
        return _rezervasyonRepository.IdIleGetir(rezervasyonId);
    }

    private DogrulanmisRezervasyonBilgisi RezervasyonIsteginiDogrula(
        RezervasyonIstegi istek,
        int? haricRezervasyonId)
    {
        if (istek.MusteriId <= 0)
        {
            _musteriServisi.MusteriBilgileriniDogrula(
                istek.MusteriAdSoyad != null ? istek.MusteriAdSoyad : string.Empty,
                istek.MusteriTelefon != null ? istek.MusteriTelefon : string.Empty,
                istek.MusteriEposta);
        }

        Saha? saha = _sahaRepository.IdIleGetir(istek.SahaId);
        if (saha == null)
        {
            throw new InvalidOperationException("Seçilen saha bulunamadı.");
        }

        if (!saha.AktifMi)
        {
            throw new InvalidOperationException("Seçilen saha şu anda aktif değildir.");
        }

        Tesis? tesis = _tesisRepository.IdIleGetir(saha.TesisId);
        if (tesis == null)
        {
            throw new InvalidOperationException("Seçilen sahanın bağlı olduğu tesis bulunamadı.");
        }

        if (istek.MusteriId > 0)
        {
            Musteri? kayitliMusteri = _musteriRepository.IdIleGetir(istek.MusteriId);
            if (kayitliMusteri == null)
            {
                throw new InvalidOperationException("Seçilen müşteri bulunamadı.");
            }
        }

        if (istek.BitisZamani != istek.BaslangicZamani.AddHours(1))
        {
            throw new InvalidOperationException("Rezervasyon süresi tam olarak 1 saat olmalıdır.");
        }

        if (istek.BaslangicZamani < DateTime.Now)
        {
            throw new InvalidOperationException("Geçmiş tarih veya saate rezervasyon oluşturulamaz.");
        }

        TimeSpan baslangicSaati = istek.BaslangicZamani.TimeOfDay;
        TimeSpan bitisSaati = istek.BitisZamani.TimeOfDay;
        TimeSpan etkinKapanis = tesis.KapanisSaati <= tesis.AcilisSaati
            ? tesis.KapanisSaati.Add(TimeSpan.FromHours(24))
            : tesis.KapanisSaati;
        TimeSpan etkinBaslangic = (tesis.KapanisSaati <= tesis.AcilisSaati && baslangicSaati < tesis.AcilisSaati)
            ? baslangicSaati.Add(TimeSpan.FromHours(24))
            : baslangicSaati;
        TimeSpan etkinBitis = etkinBaslangic.Add(TimeSpan.FromHours(1));

        if (etkinBaslangic < tesis.AcilisSaati || etkinBitis > etkinKapanis)
        {
            throw new InvalidOperationException(
                $"Seçilen saat tesisin çalışma saatleri ({tesis.AcilisSaati:hh\\:mm} - {tesis.KapanisSaati:hh\\:mm}) dışındadır.");
        }

        SaatPolitikasi saatPolitikasi = saha.SaatPolitikasiGetir();
        if (!saatPolitikasi.SaatGecerliMi(baslangicSaati, bitisSaati))
        {
            throw new InvalidOperationException(
                $"{tesis.Ad} - {saha.SahaAdi} için saat politikası '{saatPolitikasi.PolitikaAdi}' kuralına uymalıdır.");
        }

        if (_rezervasyonRepository.CakismaVarMi(saha.Id, istek.BaslangicZamani, istek.BitisZamani, haricRezervasyonId))
        {
            throw new InvalidOperationException(
                $"Seçilen saha ({saha.SahaAdi}) {istek.BaslangicZamani:dd.MM.yyyy HH:mm} - {istek.BitisZamani:HH:mm} saatleri arasında başka bir rezervasyonla çakışmaktadır.");
        }

        List<RezervasyonEkipman> ekipmanlar = _ekipmanServisi.EkipmanlariDogrulaVeOlustur(
            saha.Id,
            istek.BaslangicZamani,
            istek.BitisZamani,
            istek.EkipmanAdetleri,
            haricRezervasyonId);

        int musteriId;
        if (istek.MusteriId <= 0)
        {
            Musteri musteri = _musteriServisi.MusteriGetirVeyaOlustur(
                istek.MusteriAdSoyad != null ? istek.MusteriAdSoyad : string.Empty,
                istek.MusteriTelefon != null ? istek.MusteriTelefon : string.Empty,
                istek.MusteriEposta);
            musteriId = musteri.Id;
        }
        else
        {
            musteriId = istek.MusteriId;
        }

        SahaTarifesi tarife = saha.TarifeGetir(baslangicSaati);
        decimal sahaUcreti = tarife.TutarHesapla(1);

        return new DogrulanmisRezervasyonBilgisi(saha, musteriId, sahaUcreti, ekipmanlar);
    }

    private class DogrulanmisRezervasyonBilgisi
    {
        public Saha Saha { get; }
        public int MusteriId { get; }
        public decimal SahaUcreti { get; }
        public List<RezervasyonEkipman> Ekipmanlar { get; }

        public DogrulanmisRezervasyonBilgisi(
            Saha saha,
            int musteriId,
            decimal sahaUcreti,
            List<RezervasyonEkipman> ekipmanlar)
        {
            Saha = saha;
            MusteriId = musteriId;
            SahaUcreti = sahaUcreti;
            Ekipmanlar = ekipmanlar;
        }
    }
}
