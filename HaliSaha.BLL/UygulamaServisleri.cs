using System.Text.Json;
using HaliSaha.DAL;
using HaliSaha.Entities.Interfaces;

namespace HaliSaha.BLL;

public class UygulamaServisleri
{
    public TesisServisi TesisServisi { get; }
    public MusteriServisi MusteriServisi { get; }
    public EkipmanServisi EkipmanServisi { get; }
    public RezervasyonServisi RezervasyonServisi { get; }

    private UygulamaServisleri(
        TesisServisi tesisServisi,
        MusteriServisi musteriServisi,
        EkipmanServisi ekipmanServisi,
        RezervasyonServisi rezervasyonServisi)
    {
        TesisServisi = tesisServisi;
        MusteriServisi = musteriServisi;
        EkipmanServisi = ekipmanServisi;
        RezervasyonServisi = rezervasyonServisi;
    }

    public static string? BaglantiDizesiniOku(string uygulamaDizini, out string hataMesaji)
    {
        try
        {
            string dosyaYolu = Path.Combine(uygulamaDizini, "appsettings.json");
            if (!File.Exists(dosyaYolu))
            {
                hataMesaji = "appsettings.json dosyası bulunamadı.";
                return null;
            }

            string jsonIcerik = File.ReadAllText(dosyaYolu);
            using JsonDocument belge = JsonDocument.Parse(jsonIcerik);

            if (!belge.RootElement.TryGetProperty("ConnectionStrings", out JsonElement baglantiBolumu))
            {
                hataMesaji = "appsettings.json içinde ConnectionStrings bölümü bulunamadı.";
                return null;
            }

            if (!baglantiBolumu.TryGetProperty("HaliSahaDb", out JsonElement connElement))
            {
                hataMesaji = "ConnectionStrings:HaliSahaDb alanı bulunamadı.";
                return null;
            }

            string? conn = connElement.GetString();
            if (string.IsNullOrWhiteSpace(conn))
            {
                hataMesaji = "ConnectionStrings:HaliSahaDb alanı boş bırakılmış.";
                return null;
            }

            hataMesaji = string.Empty;
            return conn;
        }
        catch (Exception ex)
        {
            hataMesaji = ex.Message;
            return null;
        }
    }

    public static bool BaglantiTestEt(string baglantiDizesi, out string hataMesaji)
    {
        try
        {
            DbConnectionFactory factory = new(baglantiDizesi);
            return factory.BaglantiTestEt(out hataMesaji);
        }
        catch (Exception ex)
        {
            hataMesaji = ex.Message;
            return false;
        }
    }

    public static UygulamaServisleri Olustur(string baglantiDizesi)
    {
        DbConnectionFactory connectionFactory = new(baglantiDizesi);
        ITesisRepository tesisRepository = new TesisRepository(connectionFactory);
        ISahaRepository sahaRepository = new SahaRepository(connectionFactory);
        IMusteriRepository musteriRepository = new MusteriRepository(connectionFactory);
        IEkipmanRepository ekipmanRepository = new EkipmanRepository(connectionFactory);
        IRezervasyonRepository rezervasyonRepository = new RezervasyonRepository(connectionFactory);

        TesisServisi tesisServisi = new(tesisRepository, sahaRepository);
        MusteriServisi musteriServisi = new(musteriRepository);
        EkipmanServisi ekipmanServisi = new(ekipmanRepository, rezervasyonRepository, sahaRepository);
        RezervasyonServisi rezervasyonServisi = new(
            tesisRepository,
            sahaRepository,
            musteriRepository,
            rezervasyonRepository,
            ekipmanServisi,
            musteriServisi);

        return new UygulamaServisleri(tesisServisi, musteriServisi, ekipmanServisi, rezervasyonServisi);
    }
}
