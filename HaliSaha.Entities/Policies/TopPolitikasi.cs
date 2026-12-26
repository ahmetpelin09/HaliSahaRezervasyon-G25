using HaliSaha.Entities.Enums;

namespace HaliSaha.Entities.Policies;

public sealed class TopPolitikasi : EkipmanPolitikasi
{
    public TopPolitikasi(decimal birimKiraUcreti) : base(birimKiraUcreti)
    {
    }

    public override EkipmanTuruEnum Tur => EkipmanTuruEnum.Top;

    public override int SahaBasinaMaxAdet => 9;

    public override int YenilenmeSuresiSaat => 0;

    public override bool KullaniciSecilebilirMi => false;

    public override int OtomatikAtamaAdedi => 2;

    public override DateTime EtkinBitisZamaniHesapla(DateTime macBaslangic, DateTime macBitis)
    {
        return macBitis;
    }
}
