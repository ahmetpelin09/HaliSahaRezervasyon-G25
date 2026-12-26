namespace HaliSaha.Entities.Models;

public class RezervasyonIstegi
{
    public int? RezervasyonId { get; set; }
    public int SahaId { get; set; }
    public int MusteriId { get; set; }
    public string? MusteriAdSoyad { get; set; }
    public string? MusteriTelefon { get; set; }
    public string? MusteriEposta { get; set; }
    public DateTime BaslangicZamani { get; set; }
    public DateTime BitisZamani { get; set; }
    public string? Notlar { get; set; }
    public Dictionary<int, int> EkipmanAdetleri { get; set; } = new();
}
