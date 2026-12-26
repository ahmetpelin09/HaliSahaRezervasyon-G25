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
        TimeSpan etkinKapanis = EtkinKapanisHesapla(acilis, kapanis);
        TimeSpan saat = acilis;

        if (saat.Minutes != 0)
        {
            saat = TimeSpan.FromHours(Math.Ceiling(saat.TotalHours));
        }

        while (saat.Add(TimeSpan.FromHours(1)) <= etkinKapanis)
        {
            saatler.Add(saat);
            saat = saat.Add(TimeSpan.FromHours(1));
        }

        return saatler;
    }
}
