namespace HaliSaha.Entities.Entities;

public class Tesis
{
    public int Id { get; set; }
    public string Ad { get; set; } = string.Empty;
    public string Adres { get; set; } = string.Empty;
    public string Telefon { get; set; } = string.Empty;
    public TimeSpan AcilisSaati { get; set; }
    public TimeSpan KapanisSaati { get; set; }
    public bool AktifMi { get; set; } = true;
    public List<Saha> Sahalar { get; set; } = new();

    public override string ToString() => Ad;
}
