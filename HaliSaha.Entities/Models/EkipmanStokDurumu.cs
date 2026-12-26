using HaliSaha.Entities.Enums;

namespace HaliSaha.Entities.Models;

public class EkipmanStokDurumu
{
    public int EkipmanTuruId { get; set; }
    public EkipmanTuruEnum Tur { get; set; }
    public string Kod { get; set; } = string.Empty;
    public string Ad { get; set; } = string.Empty;
    public int MaxAdet { get; set; }
    public int KalanStok { get; set; }
    public int YenilenmeSuresiSaat { get; set; }
    public bool KullaniciSecilebilirMi { get; set; }
    public int OtomatikAtamaAdedi { get; set; }
    public decimal BirimKiraUcreti { get; set; }
}
