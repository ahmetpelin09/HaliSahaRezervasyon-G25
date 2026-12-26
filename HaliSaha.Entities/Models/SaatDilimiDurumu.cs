namespace HaliSaha.Entities.Models;

public class SaatDilimiDurumu
{
    public DateTime Baslangic { get; set; }
    public DateTime Bitis { get; set; }
    public bool MusaitMi { get; set; }
    public string DurumMetni { get; set; } = string.Empty;
    public decimal SaatlikUcret { get; set; }
    public string TarifeAdi { get; set; } = string.Empty;

    public string SaatAraligi => $"{Baslangic:HH:mm} - {Bitis:HH:mm}";

    public string GorunumMetni => MusaitMi
        ? $"{SaatAraligi}  |  {SaatlikUcret:N2} ₺  |  Müsait"
        : $"{SaatAraligi}  |  [{DurumMetni}]";

    public override string ToString() => GorunumMetni;
}
