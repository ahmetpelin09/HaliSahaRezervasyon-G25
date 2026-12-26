namespace HaliSaha.Entities.Policies;

public sealed class AksamIsiklandirmaliTarife : SahaTarifesi
{
    public AksamIsiklandirmaliTarife(decimal saatlikUcret)
    {
        if (saatlikUcret < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(saatlikUcret), "Akşam ücreti negatif olamaz.");
        }

        SaatlikUcret = saatlikUcret;
    }

    public override decimal SaatlikUcret { get; }

    public override string TarifeAdi => "Sabit Saatlik Tarife";
}
