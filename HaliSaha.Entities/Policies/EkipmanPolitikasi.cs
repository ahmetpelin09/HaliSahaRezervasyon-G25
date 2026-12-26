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
        return tur switch
        {
            EkipmanTuruEnum.Top => new TopPolitikasi(birimKiraUcreti),
            EkipmanTuruEnum.Forma => new FormaPolitikasi(birimKiraUcreti),
            EkipmanTuruEnum.Krampon => new KramponPolitikasi(birimKiraUcreti),
            EkipmanTuruEnum.KaleciEldiveni => new KaleciEldiveniPolitikasi(birimKiraUcreti),
            _ => throw new ArgumentOutOfRangeException(nameof(tur), "Tanımsız ekipman türü.")
        };
    }
}
