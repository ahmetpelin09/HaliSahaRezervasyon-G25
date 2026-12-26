namespace HaliSaha.Entities.Policies;

public abstract class SahaTarifesi
{
    public abstract decimal SaatlikUcret { get; }

    public abstract string TarifeAdi { get; }

    public decimal TutarHesapla(int saatSayisi)
    {
        if (saatSayisi <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(saatSayisi), "Saat sayısı sıfırdan büyük olmalıdır.");
        }

        return SaatlikUcret * saatSayisi;
    }
}
