namespace HaliSaha.Entities.Policies;

public sealed class TamSaatPolitikasi : SaatPolitikasi
{
    public override string PolitikaAdi => "Sadece Tam Saatler";

    public override bool SaatGecerliMi(TimeSpan baslangic, TimeSpan bitis)
    {
        return BirSaatlikBlokMu(baslangic, bitis) && baslangic.Minutes == 0;
    }

    public override List<TimeSpan> UygunBaslangicSaatleriniUret(TimeSpan acilis, TimeSpan kapanis)
    {
        List<TimeSpan> saatler = new();

        if (kapanis <= acilis)
        {
            TimeSpan geceSaati = TimeSpan.Zero;
            while (geceSaati.Add(TimeSpan.FromHours(1)) <= kapanis)
            {
                saatler.Add(geceSaati);
                geceSaati = geceSaati.Add(TimeSpan.FromHours(1));
            }

            TimeSpan etkinKapanis = EtkinKapanisHesapla(acilis, kapanis);
            TimeSpan aksamSaati = IlkTamSaat(acilis);
            while (aksamSaati < TimeSpan.FromHours(24) && aksamSaati.Add(TimeSpan.FromHours(1)) <= etkinKapanis)
            {
                saatler.Add(aksamSaati);
                aksamSaati = aksamSaati.Add(TimeSpan.FromHours(1));
            }

            return saatler;
        }

        TimeSpan saat = IlkTamSaat(acilis);
        while (saat.Add(TimeSpan.FromHours(1)) <= kapanis)
        {
            saatler.Add(saat);
            saat = saat.Add(TimeSpan.FromHours(1));
        }

        return saatler;
    }

    private static TimeSpan IlkTamSaat(TimeSpan baslangic)
    {
        if (baslangic.Minutes == 0 && baslangic.Seconds == 0 && baslangic.Milliseconds == 0)
        {
            return baslangic;
        }

        return TimeSpan.FromHours(Math.Ceiling(baslangic.TotalHours));
    }
}
