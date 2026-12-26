namespace HaliSaha.Entities.Policies;

public sealed class GunduzTarifesi : SahaTarifesi
{
    public GunduzTarifesi(decimal saatlikUcret)
    {
        if (saatlikUcret < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(saatlikUcret), "Gündüz ücreti negatif olamaz.");
        }

        SaatlikUcret = saatlikUcret;
    }

    public override decimal SaatlikUcret { get; }

    public override string TarifeAdi => "Sabit Saatlik Tarife";
}
