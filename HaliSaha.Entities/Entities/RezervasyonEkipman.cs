namespace HaliSaha.Entities.Entities;

public class RezervasyonEkipman
{
    public int Id { get; private set; }
    public int RezervasyonId { get; private set; }
    public int EkipmanTuruId { get; private set; }
    public string EkipmanKodu { get; private set; } = string.Empty;
    public string EkipmanAdi { get; private set; } = string.Empty;
    public int Adet { get; private set; }
    public decimal BirimUcret { get; private set; }
    public decimal AraToplam { get; private set; }

    public RezervasyonEkipman(int ekipmanTuruId, string ekipmanKodu, string ekipmanAdi, int adet, decimal birimUcret)
    {
        if (ekipmanTuruId <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(ekipmanTuruId), "Geçersiz ekipman türü.");
        }

        if (adet <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(adet), "Ekipman adedi sıfırdan büyük olmalıdır.");
        }

        if (birimUcret < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(birimUcret), "Birim ücret negatif olamaz.");
        }

        EkipmanTuruId = ekipmanTuruId;
        EkipmanKodu = ekipmanKodu;
        EkipmanAdi = ekipmanAdi;
        Adet = adet;
        BirimUcret = birimUcret;
        AraToplam = adet * birimUcret;
    }

    private RezervasyonEkipman()
    {
    }

    public static RezervasyonEkipman VeritabanindanYukle(
        int id,
        int rezervasyonId,
        int ekipmanTuruId,
        string ekipmanKodu,
        string ekipmanAdi,
        int adet,
        decimal birimUcret,
        decimal araToplam)
    {
        return new RezervasyonEkipman
        {
            Id = id,
            RezervasyonId = rezervasyonId,
            EkipmanTuruId = ekipmanTuruId,
            EkipmanKodu = ekipmanKodu,
            EkipmanAdi = ekipmanAdi,
            Adet = adet,
            BirimUcret = birimUcret,
            AraToplam = araToplam
        };
    }
}
