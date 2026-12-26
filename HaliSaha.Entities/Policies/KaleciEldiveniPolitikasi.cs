using HaliSaha.Entities.Enums;

namespace HaliSaha.Entities.Policies;

public sealed class KaleciEldiveniPolitikasi : EkipmanPolitikasi
{
    public KaleciEldiveniPolitikasi(decimal birimKiraUcreti) : base(birimKiraUcreti)
    {
    }

    public override EkipmanTuruEnum Tur => EkipmanTuruEnum.KaleciEldiveni;

    public override int SahaBasinaMaxAdet => 10;

    public override int YenilenmeSuresiSaat => 2;

    public override bool KullaniciSecilebilirMi => true;

    public override int OtomatikAtamaAdedi => 0;

    public override DateTime EtkinBitisZamaniHesapla(DateTime macBaslangic, DateTime macBitis)
    {
        return macBaslangic.AddHours(YenilenmeSuresiSaat);
    }
}
