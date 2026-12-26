using HaliSaha.Entities.Enums;

namespace HaliSaha.Entities.Policies;

public sealed class FormaPolitikasi : EkipmanPolitikasi
{
    public FormaPolitikasi(decimal birimKiraUcreti) : base(birimKiraUcreti)
    {
    }

    public override EkipmanTuruEnum Tur => EkipmanTuruEnum.Forma;

    public override int SahaBasinaMaxAdet => 81;

    public override int YenilenmeSuresiSaat => 3;

    public override bool KullaniciSecilebilirMi => false;

    public override int OtomatikAtamaAdedi => 9;

    public override DateTime EtkinBitisZamaniHesapla(DateTime macBaslangic, DateTime macBitis)
    {
        return macBaslangic.AddHours(YenilenmeSuresiSaat);
    }
}
