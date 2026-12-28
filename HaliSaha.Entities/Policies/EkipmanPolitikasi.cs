using HaliSaha.Entities.Enums;

namespace HaliSaha.Entities.Policies;

public abstract class EkipmanPolitikasi
{
    protected EkipmanPolitikasi(decimal birimKiraUcreti)
    {
        if (birimKiraUcreti < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(birimKiraUcreti), "Birim kira ücreti negatif olamaz.");
        }

        BirimKiraUcreti = birimKiraUcreti;
    }

    public abstract EkipmanTuruEnum Tur { get; }

    public abstract int SahaBasinaMaxAdet { get; }

    public abstract int YenilenmeSuresiSaat { get; }

    public virtual bool KullaniciSecilebilirMi => true;

    public virtual int OtomatikAtamaAdedi => 0;

    public decimal BirimKiraUcreti { get; }

    public virtual decimal KiralamaTutariHesapla(int adet)
    {
        if (adet < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(adet), "Ekipman adedi negatif olamaz.");
        }

        return adet * BirimKiraUcreti;
    }

    public abstract DateTime EtkinBitisZamaniHesapla(DateTime macBaslangic, DateTime macBitis);

    public static EkipmanPolitikasi Olustur(EkipmanTuruEnum tur, decimal birimKiraUcreti)
    {
        switch (tur)
        {
            case EkipmanTuruEnum.Top:
                return new TopPolitikasi(birimKiraUcreti);
            case EkipmanTuruEnum.Forma:
                return new FormaPolitikasi(birimKiraUcreti);
            case EkipmanTuruEnum.Krampon:
                return new KramponPolitikasi(birimKiraUcreti);
            case EkipmanTuruEnum.KaleciEldiveni:
                return new KaleciEldiveniPolitikasi(birimKiraUcreti);
            default:
                throw new ArgumentOutOfRangeException(nameof(tur), "Tanımsız ekipman türü.");
        }
    }
}
