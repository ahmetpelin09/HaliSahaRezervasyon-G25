namespace HaliSaha.Entities.Policies;

public sealed class BucukluSaatPolitikasi : SaatPolitikasi
{
    public override string PolitikaAdi => "Tam ve Buçuklu Saatler";

    public override bool SaatGecerliMi(TimeSpan baslangic, TimeSpan bitis)
    {
        return BirSaatlikBlokMu(baslangic, bitis) && (baslangic.Minutes == 0 || baslangic.Minutes == 30);
    }

    public override List<TimeSpan> UygunBaslangicSaatleriniUret(TimeSpan acilis, TimeSpan kapanis)
    {
        List<TimeSpan> saatler = new();
        TimeSpan etkinKapanis = EtkinKapanisHesapla(acilis, kapanis);
        TimeSpan saat = acilis;

        if (saat.Minutes != 0 && saat.Minutes != 30)
        {
            double yarimSaatSayisi = Math.Ceiling(saat.TotalMinutes / 30.0);
            saat = TimeSpan.FromMinutes(yarimSaatSayisi * 30.0);
        }

        while (saat.Add(TimeSpan.FromHours(1)) <= etkinKapanis)
        {
            saatler.Add(saat);
            saat = saat.Add(TimeSpan.FromMinutes(30));
        }

        return saatler;
    }
}
