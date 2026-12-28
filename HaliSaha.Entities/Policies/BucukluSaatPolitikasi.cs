namespace HaliSaha.Entities.Policies;

public sealed class BucukluSaatPolitikasi : SaatPolitikasi
{
    public override string PolitikaAdi => "Sadece Buçuklu Saatler";

    public override bool SaatGecerliMi(TimeSpan baslangic, TimeSpan bitis)
    {
        return BirSaatlikBlokMu(baslangic, bitis) && baslangic.Minutes == 30;
    }

    public override List<TimeSpan> UygunBaslangicSaatleriniUret(TimeSpan acilis, TimeSpan kapanis)
    {
        List<TimeSpan> saatler = new();

        if (kapanis <= acilis)
        {
            TimeSpan geceSaati = IlkBucukluSaat(TimeSpan.Zero);
            while (geceSaati.Add(TimeSpan.FromHours(1)) <= kapanis)
            {
                saatler.Add(geceSaati);
                geceSaati = geceSaati.Add(TimeSpan.FromHours(1));
            }

            TimeSpan etkinKapanis = EtkinKapanisHesapla(acilis, kapanis);
            TimeSpan aksamSaati = IlkBucukluSaat(acilis);
            while (aksamSaati < TimeSpan.FromHours(24) && aksamSaati.Add(TimeSpan.FromHours(1)) <= etkinKapanis)
            {
                saatler.Add(aksamSaati);
                aksamSaati = aksamSaati.Add(TimeSpan.FromHours(1));
            }

            return saatler;
        }

        TimeSpan saat = IlkBucukluSaat(acilis);
        while (saat.Add(TimeSpan.FromHours(1)) <= kapanis)
        {
            saatler.Add(saat);
            saat = saat.Add(TimeSpan.FromHours(1));
        }

        return saatler;
    }

    private static TimeSpan IlkBucukluSaat(TimeSpan baslangic)
    {
        int toplamSaat = (int)Math.Floor(baslangic.TotalHours);
        TimeSpan aday = TimeSpan.FromHours(toplamSaat).Add(TimeSpan.FromMinutes(30));
        return aday >= baslangic ? aday : aday.Add(TimeSpan.FromHours(1));
    }
}
