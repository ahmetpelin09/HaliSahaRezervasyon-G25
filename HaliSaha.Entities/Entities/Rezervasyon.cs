using HaliSaha.Entities.Enums;

namespace HaliSaha.Entities.Entities;

public class Rezervasyon
{
    private readonly List<RezervasyonEkipman> _ekipmanlar = new();

    public int Id { get; private set; }
    public int SahaId { get; private set; }
    public int MusteriId { get; private set; }
    public DateTime BaslangicZamani { get; private set; }
    public DateTime BitisZamani { get; private set; }
    public RezervasyonDurumu Durum { get; private set; }
    public decimal SahaUcreti { get; private set; }
    public decimal EkipmanUcreti { get; private set; }
    public decimal ToplamTutar { get; private set; }
    public string? Notlar { get; private set; }
    public DateTime OlusturmaTarihi { get; private set; }
    public int TesisId { get; private set; }
    public string TesisAdi { get; private set; } = string.Empty;
    public string SahaAdi { get; private set; } = string.Empty;
    public string MusteriAdi { get; private set; } = string.Empty;
    public string MusteriTelefon { get; private set; } = string.Empty;
    public IReadOnlyList<RezervasyonEkipman> Ekipmanlar => _ekipmanlar.AsReadOnly();

    private Rezervasyon()
    {
    }

    public Rezervasyon(
        int sahaId,
        int musteriId,
        DateTime baslangicZamani,
        DateTime bitisZamani,
        decimal sahaUcreti,
        List<RezervasyonEkipman>? ekipmanlar,
        string? notlar)
    {
        TemelAlanlariDogrula(sahaId, musteriId, baslangicZamani, bitisZamani, sahaUcreti);

        SahaId = sahaId;
        MusteriId = musteriId;
        BaslangicZamani = baslangicZamani;
        BitisZamani = bitisZamani;
        SahaUcreti = sahaUcreti;
        Durum = RezervasyonDurumu.Bekliyor;
        OlusturmaTarihi = DateTime.Now;
        Notlar = string.IsNullOrWhiteSpace(notlar) ? null : notlar.Trim();

        if (ekipmanlar != null)
        {
            _ekipmanlar.AddRange(ekipmanlar);
        }

        TutarlariYenidenHesapla();
    }

    public static Rezervasyon VeritabanindanYukle(
        int id,
        int sahaId,
        int musteriId,
        DateTime baslangicZamani,
        DateTime bitisZamani,
        RezervasyonDurumu durum,
        decimal sahaUcreti,
        decimal ekipmanUcreti,
        decimal toplamTutar,
        string? notlar,
        DateTime olusturmaTarihi,
        int tesisId,
        string tesisAdi,
        string sahaAdi,
        string musteriAdi,
        string musteriTelefon)
    {
        return new Rezervasyon
        {
            Id = id,
            SahaId = sahaId,
            MusteriId = musteriId,
            BaslangicZamani = baslangicZamani,
            BitisZamani = bitisZamani,
            Durum = durum,
            SahaUcreti = sahaUcreti,
            EkipmanUcreti = ekipmanUcreti,
            ToplamTutar = toplamTutar,
            Notlar = notlar,
            OlusturmaTarihi = olusturmaTarihi,
            TesisId = tesisId,
            TesisAdi = tesisAdi,
            SahaAdi = sahaAdi,
            MusteriAdi = musteriAdi,
            MusteriTelefon = musteriTelefon
        };
    }

    public void IdAta(int id)
    {
        if (id <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(id), "Geçersiz rezervasyon kimliği.");
        }

        if (Id != 0)
        {
            throw new InvalidOperationException("Mevcut bir rezervasyonun kimliği değiştirilemez.");
        }

        Id = id;
    }

    public void EkipmanlariYukle(List<RezervasyonEkipman> ekipmanlar)
    {
        _ekipmanlar.Clear();
        _ekipmanlar.AddRange(ekipmanlar);
    }

    public void BilgileriGuncelle(
        int sahaId,
        int musteriId,
        DateTime baslangicZamani,
        DateTime bitisZamani,
        decimal sahaUcreti,
        List<RezervasyonEkipman>? ekipmanlar,
        string? notlar)
    {
        if (Durum == RezervasyonDurumu.Tamamlandi || Durum == RezervasyonDurumu.IptalEdildi)
        {
            throw new InvalidOperationException($"{DurumMetniGetir(Durum)} durumundaki rezervasyon güncellenemez.");
        }

        TemelAlanlariDogrula(sahaId, musteriId, baslangicZamani, bitisZamani, sahaUcreti);

        SahaId = sahaId;
        MusteriId = musteriId;
        BaslangicZamani = baslangicZamani;
        BitisZamani = bitisZamani;
        SahaUcreti = sahaUcreti;
        Notlar = string.IsNullOrWhiteSpace(notlar) ? null : notlar.Trim();

        _ekipmanlar.Clear();
        if (ekipmanlar != null)
        {
            _ekipmanlar.AddRange(ekipmanlar);
        }

        TutarlariYenidenHesapla();
    }

    public void Onayla()
    {
        if (Durum != RezervasyonDurumu.Bekliyor)
        {
            throw new InvalidOperationException(
                $"Yalnızca 'Bekliyor' durumundaki rezervasyonlar onaylanabilir. Mevcut durum: {DurumMetniGetir(Durum)}.");
        }

        Durum = RezervasyonDurumu.Onaylandi;
    }

    public void Tamamla()
    {
        if (Durum != RezervasyonDurumu.Onaylandi)
        {
            throw new InvalidOperationException(
                $"Yalnızca 'Onaylandı' durumundaki rezervasyonlar tamamlanabilir. Mevcut durum: {DurumMetniGetir(Durum)}.");
        }

        Durum = RezervasyonDurumu.Tamamlandi;
    }

    public void IptalEt()
    {
        if (Durum == RezervasyonDurumu.Tamamlandi)
        {
            throw new InvalidOperationException("Tamamlanmış bir rezervasyon iptal edilemez.");
        }

        if (Durum == RezervasyonDurumu.IptalEdildi)
        {
            throw new InvalidOperationException("Bu rezervasyon zaten iptal edilmiştir.");
        }

        Durum = RezervasyonDurumu.IptalEdildi;
    }

    public static string DurumMetniGetir(RezervasyonDurumu durum)
    {
        switch (durum)
        {
            case RezervasyonDurumu.Bekliyor:
                return "Bekliyor";
            case RezervasyonDurumu.Onaylandi:
                return "Onaylandı";
            case RezervasyonDurumu.Tamamlandi:
                return "Tamamlandı";
            case RezervasyonDurumu.IptalEdildi:
                return "İptal Edildi";
            default:
                return durum.ToString();
        }
    }

    private void TutarlariYenidenHesapla()
    {
        decimal toplam = 0m;
        foreach (RezervasyonEkipman item in _ekipmanlar)
        {
            toplam += item.AraToplam;
        }

        EkipmanUcreti = toplam;
        ToplamTutar = SahaUcreti + EkipmanUcreti;
    }

    private static void TemelAlanlariDogrula(
        int sahaId,
        int musteriId,
        DateTime baslangicZamani,
        DateTime bitisZamani,
        decimal sahaUcreti)
    {
        if (sahaId <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(sahaId), "Lütfen geçerli bir saha seçiniz.");
        }

        if (musteriId <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(musteriId), "Lütfen geçerli bir müşteri seçiniz.");
        }

        if (bitisZamani <= baslangicZamani)
        {
            throw new ArgumentException("Bitiş zamanı başlangıç zamanından sonra olmalıdır.");
        }

        if (sahaUcreti < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(sahaUcreti), "Saha ücreti negatif olamaz.");
        }
    }
}
