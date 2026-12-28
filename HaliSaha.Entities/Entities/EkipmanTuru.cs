using HaliSaha.Entities.Enums;
using HaliSaha.Entities.Policies;

namespace HaliSaha.Entities.Entities;

public class EkipmanTuru
{
    public int Id { get; set; }
    public string Kod { get; set; } = string.Empty;
    public string Ad { get; set; } = string.Empty;
    public int SahaBasinaMaxAdet { get; set; }
    public int YenilenmeSuresiSaat { get; set; }
    public decimal BirimKiraUcreti { get; set; }

    public EkipmanTuruEnum EnumTuruGetir()
    {
        string temizKod = Kod.Trim().ToUpperInvariant();
        switch (temizKod)
        {
            case "TOP":
                return EkipmanTuruEnum.Top;
            case "FORMA":
                return EkipmanTuruEnum.Forma;
            case "KRAMPON":
                return EkipmanTuruEnum.Krampon;
            case "ELDIVEN":
                return EkipmanTuruEnum.KaleciEldiveni;
            default:
                throw new InvalidOperationException($"Desteklenmeyen ekipman kodu: {Kod}");
        }
    }

    public EkipmanPolitikasi PolitikaGetir()
    {
        return EkipmanPolitikasi.Olustur(EnumTuruGetir(), BirimKiraUcreti);
    }

    public override string ToString() => Ad;
}
