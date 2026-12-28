using HaliSaha.Entities.Entities;
using HaliSaha.Entities.Interfaces;
using HaliSaha.Entities.Models;
using HaliSaha.Entities.Policies;

namespace HaliSaha.BLL;

public class EkipmanServisi
{
    private readonly IEkipmanRepository _ekipmanRepository;
    private readonly IRezervasyonRepository _rezervasyonRepository;
    private readonly ISahaRepository _sahaRepository;

    public EkipmanServisi(
        IEkipmanRepository ekipmanRepository,
        IRezervasyonRepository rezervasyonRepository,
        ISahaRepository sahaRepository)
    {
        _ekipmanRepository = ekipmanRepository;
        _rezervasyonRepository = rezervasyonRepository;
        _sahaRepository = sahaRepository;
    }

    public List<EkipmanTuru> TumEkipmanTurleriniGetir()
    {
        return _ekipmanRepository.TumTurleriGetir();
    }

    public List<EkipmanStokDurumu> KalanStoklariHesapla(
        int sahaId,
        DateTime baslangicZamani,
        DateTime bitisZamani,
        int? haricRezervasyonId = null)
    {
        if (sahaId <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(sahaId), "Geçersiz saha seçimi.");
        }

        if (bitisZamani <= baslangicZamani)
        {
            throw new ArgumentException("Bitiş zamanı başlangıç zamanından sonra olmalıdır.");
        }

        Saha? saha = _sahaRepository.IdIleGetir(sahaId);
        if (saha == null)
        {
            throw new InvalidOperationException("Seçilen saha bulunamadı.");
        }

        List<EkipmanTuru> turler = _ekipmanRepository.TumTurleriGetir();
        if (turler.Count == 0)
        {
            return new List<EkipmanStokDurumu>();
        }

        int maxYenilenmeSaat = 1;
        foreach (EkipmanTuru tur in turler)
        {
            int yenilenmeSaat = tur.PolitikaGetir().YenilenmeSuresiSaat;
            if (yenilenmeSaat > maxYenilenmeSaat)
            {
                maxYenilenmeSaat = yenilenmeSaat;
            }
        }

        DateTime sorguBaslangic = baslangicZamani.AddHours(-maxYenilenmeSaat);
        DateTime adayBitis = baslangicZamani.AddHours(maxYenilenmeSaat);
        DateTime sorguBitis = adayBitis > bitisZamani ? adayBitis : bitisZamani;

        List<Rezervasyon> aktifRezervasyonlar = _rezervasyonRepository.TesiseVeAraligaGoreAktifleriGetir(
            saha.TesisId,
            sorguBaslangic,
            sorguBitis,
            haricRezervasyonId);

        List<EkipmanStokDurumu> sonuclar = new();

        foreach (EkipmanTuru tur in turler)
        {
            EkipmanPolitikasi politika = tur.PolitikaGetir();
            DateTime yeniEtkinBitis = politika.EtkinBitisZamaniHesapla(baslangicZamani, bitisZamani);
            int maxKullanim = 0;

            for (DateTime t = baslangicZamani; t < yeniEtkinBitis; t = t.AddMinutes(30))
            {
                int dilimdekiKullanim = 0;

                foreach (Rezervasyon rez in aktifRezervasyonlar)
                {
                    DateTime mevcutEtkinBitis = politika.EtkinBitisZamaniHesapla(rez.BaslangicZamani, rez.BitisZamani);
                    if (rez.BaslangicZamani <= t && t < mevcutEtkinBitis)
                    {
                        foreach (RezervasyonEkipman item in rez.Ekipmanlar)
                        {
                            if (item.EkipmanTuruId == tur.Id)
                            {
                                dilimdekiKullanim += item.Adet;
                            }
                        }
                    }
                }

                if (dilimdekiKullanim > maxKullanim)
                {
                    maxKullanim = dilimdekiKullanim;
                }
            }

            int kalanStok = politika.SahaBasinaMaxAdet - maxKullanim;
            if (kalanStok < 0)
            {
                kalanStok = 0;
            }

            sonuclar.Add(new EkipmanStokDurumu
            {
                EkipmanTuruId = tur.Id,
                Tur = politika.Tur,
                Kod = tur.Kod,
                Ad = tur.Ad,
                MaxAdet = politika.SahaBasinaMaxAdet,
                KalanStok = kalanStok,
                YenilenmeSuresiSaat = politika.YenilenmeSuresiSaat,
                BirimKiraUcreti = politika.BirimKiraUcreti,
                KullaniciSecilebilirMi = politika.KullaniciSecilebilirMi,
                OtomatikAtamaAdedi = politika.OtomatikAtamaAdedi
            });
        }

        return sonuclar;
    }

    public List<RezervasyonEkipman> EkipmanlariDogrulaVeOlustur(
        int sahaId,
        DateTime baslangicZamani,
        DateTime bitisZamani,
        List<EkipmanSecimi>? ekipmanAdetleri,
        int? haricRezervasyonId = null)
    {
        List<RezervasyonEkipman> sonuc = new();
        List<EkipmanTuru> turler = _ekipmanRepository.TumTurleriGetir();
        if (turler.Count == 0)
        {
            return sonuc;
        }

        List<EkipmanStokDurumu> stoklar = KalanStoklariHesapla(
            sahaId,
            baslangicZamani,
            bitisZamani,
            haricRezervasyonId);

        foreach (EkipmanTuru tur in turler)
        {
            EkipmanPolitikasi politika = tur.PolitikaGetir();
            int istenenAdet;

            if (!politika.KullaniciSecilebilirMi)
            {
                istenenAdet = politika.OtomatikAtamaAdedi;
            }
            else
            {
                istenenAdet = SecilenAdetBul(ekipmanAdetleri, tur.Id);
                if (istenenAdet < 0)
                {
                    throw new InvalidOperationException("Ekipman adedi negatif olamaz.");
                }
            }

            if (istenenAdet == 0)
            {
                continue;
            }

            EkipmanStokDurumu? stok = StokBul(stoklar, tur.Id);
            if (stok == null)
            {
                continue;
            }

            if (istenenAdet > stok.KalanStok)
            {
                if (!politika.KullaniciSecilebilirMi)
                {
                    if (stok.YenilenmeSuresiSaat > 0)
                    {
                        throw new InvalidOperationException(
                            $"Otomatik {tur.Ad} ataması için stok yetersiz! {stok.YenilenmeSuresiSaat} saatlik yenilenme kuralı nedeniyle bu saatte {istenenAdet} adet yerine en fazla {stok.KalanStok} adet {tur.Ad.ToLowerInvariant()} mevcuttur.");
                    }

                    throw new InvalidOperationException(
                        $"Otomatik {tur.Ad} ataması için stok yetersiz! Tesis genelinde maksimum {stok.MaxAdet} adet kuralı nedeniyle bu saatte {istenenAdet} adet yerine en fazla {stok.KalanStok} adet {tur.Ad.ToLowerInvariant()} mevcuttur.");
                }

                if (stok.YenilenmeSuresiSaat > 0)
                {
                    throw new InvalidOperationException(
                        $"{tur.Ad} stoğu yetersiz! {stok.YenilenmeSuresiSaat} saatlik yenilenme kuralı nedeniyle bu saatte en fazla {stok.KalanStok} adet {tur.Ad.ToLowerInvariant()} kiralayabilirsiniz.");
                }

                throw new InvalidOperationException(
                    $"{tur.Ad} stoğu yetersiz! Tesis genelinde maksimum {stok.MaxAdet} adet kuralı nedeniyle bu saatte en fazla {stok.KalanStok} adet {tur.Ad.ToLowerInvariant()} kiralayabilirsiniz.");
            }

            decimal araToplam = politika.KiralamaTutariHesapla(istenenAdet);

            sonuc.Add(new RezervasyonEkipman(
                tur.Id,
                tur.Kod,
                tur.Ad,
                istenenAdet,
                araToplam / istenenAdet));
        }

        return sonuc;
    }

    public decimal EkipmanToplamUcretiHesapla(List<EkipmanSecimi>? ekipmanAdetleri)
    {
        if (ekipmanAdetleri == null || ekipmanAdetleri.Count == 0)
        {
            return 0m;
        }

        List<EkipmanTuru> turler = _ekipmanRepository.TumTurleriGetir();
        decimal toplam = 0m;

        foreach (EkipmanSecimi secim in ekipmanAdetleri)
        {
            if (secim.Adet < 0)
            {
                throw new InvalidOperationException("Ekipman adedi negatif olamaz.");
            }

            if (secim.Adet == 0)
            {
                continue;
            }

            EkipmanTuru? tur = TurBul(turler, secim.EkipmanTuruId);
            if (tur != null)
            {
                EkipmanPolitikasi politika = tur.PolitikaGetir();
                if (politika.KullaniciSecilebilirMi)
                {
                    toplam += politika.KiralamaTutariHesapla(secim.Adet);
                }
            }
        }

        return toplam;
    }

    private static int SecilenAdetBul(List<EkipmanSecimi>? ekipmanAdetleri, int ekipmanTuruId)
    {
        if (ekipmanAdetleri == null)
        {
            return 0;
        }

        foreach (EkipmanSecimi secim in ekipmanAdetleri)
        {
            if (secim.EkipmanTuruId == ekipmanTuruId)
            {
                return secim.Adet;
            }
        }

        return 0;
    }

    private static EkipmanStokDurumu? StokBul(List<EkipmanStokDurumu> stoklar, int ekipmanTuruId)
    {
        foreach (EkipmanStokDurumu stok in stoklar)
        {
            if (stok.EkipmanTuruId == ekipmanTuruId)
            {
                return stok;
            }
        }

        return null;
    }

    private static EkipmanTuru? TurBul(List<EkipmanTuru> turler, int ekipmanTuruId)
    {
        foreach (EkipmanTuru tur in turler)
        {
            if (tur.Id == ekipmanTuruId)
            {
                return tur;
            }
        }

        return null;
    }
}
