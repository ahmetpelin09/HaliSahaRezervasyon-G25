using HaliSaha.Entities.Enums;

namespace HaliSaha.Entities.Models;

public class RezervasyonFiltre
{
    public int? TesisId { get; set; }
    public int? SahaId { get; set; }
    public DateTime? BaslangicTarihi { get; set; }
    public DateTime? BitisTarihi { get; set; }
    public RezervasyonDurumu? Durum { get; set; }
    public string? AramaMetni { get; set; }
}
