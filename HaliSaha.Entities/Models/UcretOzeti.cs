namespace HaliSaha.Entities.Models;

public class UcretOzeti
{
    public decimal SahaUcreti { get; set; }
    public decimal EkipmanUcreti { get; set; }
    public decimal ToplamTutar { get; set; }
    public string TarifeAdi { get; set; } = string.Empty;
}
