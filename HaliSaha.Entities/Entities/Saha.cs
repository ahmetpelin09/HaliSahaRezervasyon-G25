using HaliSaha.Entities.Policies;

namespace HaliSaha.Entities.Entities;

public class Saha
{
    public int Id { get; set; }
    public int TesisId { get; set; }
    public string TesisAdi { get; set; } = string.Empty;
    public string SahaAdi { get; set; } = string.Empty;
    public bool BucukluSaatDestekli { get; set; }
    public decimal GunduzSaatlikUcret { get; set; }
    public decimal AksamSaatlikUcret { get; set; }
    public bool AktifMi { get; set; } = true;
    public List<Rezervasyon> Rezervasyonlar { get; set; } = new();

    public SaatPolitikasi SaatPolitikasiGetir()
    {
        return BucukluSaatDestekli ? new BucukluSaatPolitikasi() : new TamSaatPolitikasi();
    }

    public SahaTarifesi TarifeGetir(TimeSpan baslangicSaati)
    {
        return baslangicSaati < TimeSpan.FromHours(19)
            ? new GunduzTarifesi(GunduzSaatlikUcret)
            : new AksamIsiklandirmaliTarife(AksamSaatlikUcret);
    }

    public override string ToString()
    {
        return BucukluSaatDestekli ? $"{SahaAdi} (Sadece Buçuklu Saatler)" : SahaAdi;
    }
}
