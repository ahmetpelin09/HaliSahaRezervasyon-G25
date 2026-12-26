namespace HaliSaha.Entities.Policies;

public abstract class SaatPolitikasi
{
    public abstract string PolitikaAdi { get; }

    public abstract bool SaatGecerliMi(TimeSpan baslangic, TimeSpan bitis);

    public abstract List<TimeSpan> UygunBaslangicSaatleriniUret(TimeSpan acilis, TimeSpan kapanis);

    protected static TimeSpan EtkinKapanisHesapla(TimeSpan acilis, TimeSpan kapanis)
    {
        return kapanis <= acilis ? kapanis.Add(TimeSpan.FromHours(24)) : kapanis;
    }

    protected static bool BirSaatlikBlokMu(TimeSpan baslangic, TimeSpan bitis)
    {
        TimeSpan etkinBitis = bitis < baslangic
            ? bitis.Add(TimeSpan.FromHours(24))
            : bitis;

        return etkinBitis - baslangic == TimeSpan.FromHours(1)
            && baslangic.Seconds == 0
            && baslangic.Milliseconds == 0
            && bitis.Seconds == 0
            && bitis.Milliseconds == 0;
    }
}
