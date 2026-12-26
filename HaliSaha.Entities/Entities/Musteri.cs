namespace HaliSaha.Entities.Entities;

public class Musteri
{
    public int Id { get; set; }
    public string AdSoyad { get; set; } = string.Empty;
    public string Telefon { get; set; } = string.Empty;
    public string? Eposta { get; set; }
    public bool AktifMi { get; set; } = true;
    public DateTime KayitTarihi { get; set; } = DateTime.Now;
    public List<Rezervasyon> Rezervasyonlar { get; set; } = new();

    public override string ToString() => $"{AdSoyad} - {Telefon}";
}
