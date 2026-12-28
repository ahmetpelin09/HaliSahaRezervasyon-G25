using HaliSaha.Entities.Entities;
using HaliSaha.Entities.Interfaces;
using MySqlConnector;

namespace HaliSaha.DAL;

public class TesisRepository : ITesisRepository
{
    private readonly DbConnectionFactory _connectionFactory;

    public TesisRepository(DbConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }

    public List<Tesis> TumunuGetir()
    {
        List<Tesis> tesisler = new();

        using MySqlConnection connection = _connectionFactory.CreateConnection();
        connection.Open();

        const string tesisSql = @"
            SELECT id, ad, adres, telefon, acilis_saati, kapanis_saati, aktif_mi
            FROM tesisler
            WHERE aktif_mi = 1
            ORDER BY id;";

        using (MySqlCommand cmd = new(tesisSql, connection))
        using (MySqlDataReader reader = cmd.ExecuteReader())
        {
            while (reader.Read())
            {
                Tesis tesis = MapTesis(reader);
                tesisler.Add(tesis);
            }
        }

        const string sahaSql = @"
            SELECT s.id, s.tesis_id, t.ad AS tesis_adi, s.saha_adi,
                   s.bucuklu_saat_destekli, s.gunduz_saatlik_ucret,
                   s.aksam_saatlik_ucret, s.aktif_mi
            FROM sahalar s
            INNER JOIN tesisler t ON t.id = s.tesis_id
            WHERE s.aktif_mi = 1 AND t.aktif_mi = 1
            ORDER BY s.tesis_id, s.id;";

        using (MySqlCommand cmd = new(sahaSql, connection))
        using (MySqlDataReader reader = cmd.ExecuteReader())
        {
            while (reader.Read())
            {
                Saha saha = SahaRepository.MapSaha(reader);
                foreach (Tesis tesis in tesisler)
                {
                    if (tesis.Id == saha.TesisId)
                    {
                        tesis.Sahalar.Add(saha);
                        break;
                    }
                }
            }
        }

        return tesisler;
    }

    public Tesis? IdIleGetir(int tesisId)
    {
        Tesis? tesis = null;

        using MySqlConnection connection = _connectionFactory.CreateConnection();
        connection.Open();

        const string tesisSql = @"
            SELECT id, ad, adres, telefon, acilis_saati, kapanis_saati, aktif_mi
            FROM tesisler
            WHERE id = @id;";

        using (MySqlCommand cmd = new(tesisSql, connection))
        {
            cmd.Parameters.AddWithValue("@id", tesisId);
            using MySqlDataReader reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                tesis = MapTesis(reader);
            }
        }

        if (tesis == null)
        {
            return null;
        }

        const string sahaSql = @"
            SELECT s.id, s.tesis_id, t.ad AS tesis_adi, s.saha_adi,
                   s.bucuklu_saat_destekli, s.gunduz_saatlik_ucret,
                   s.aksam_saatlik_ucret, s.aktif_mi
            FROM sahalar s
            INNER JOIN tesisler t ON t.id = s.tesis_id
            WHERE s.tesis_id = @tesisId AND s.aktif_mi = 1
            ORDER BY s.id;";

        using (MySqlCommand cmd = new(sahaSql, connection))
        {
            cmd.Parameters.AddWithValue("@tesisId", tesisId);
            using MySqlDataReader reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                tesis.Sahalar.Add(SahaRepository.MapSaha(reader));
            }
        }

        return tesis;
    }

    private static Tesis MapTesis(MySqlDataReader reader)
    {
        return new Tesis
        {
            Id = reader.GetInt32("id"),
            Ad = reader.GetString("ad"),
            Adres = reader.GetString("adres"),
            Telefon = reader.GetString("telefon"),
            AcilisSaati = reader.GetTimeSpan("acilis_saati"),
            KapanisSaati = reader.GetTimeSpan("kapanis_saati"),
            AktifMi = reader.GetBoolean("aktif_mi")
        };
    }
}
