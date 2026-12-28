using HaliSaha.Entities.Entities;
using HaliSaha.Entities.Interfaces;
using MySqlConnector;

namespace HaliSaha.DAL;

public class SahaRepository : ISahaRepository
{
    private readonly DbConnectionFactory _connectionFactory;

    public SahaRepository(DbConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }

    public List<Saha> TumunuGetir()
    {
        List<Saha> sahalar = new();

        using MySqlConnection connection = _connectionFactory.CreateConnection();
        connection.Open();

        const string sql = @"
            SELECT s.id, s.tesis_id, t.ad AS tesis_adi, s.saha_adi,
                   s.bucuklu_saat_destekli, s.gunduz_saatlik_ucret,
                   s.aksam_saatlik_ucret, s.aktif_mi
            FROM sahalar s
            INNER JOIN tesisler t ON t.id = s.tesis_id
            WHERE s.aktif_mi = 1 AND t.aktif_mi = 1
            ORDER BY s.tesis_id, s.id;";

        using MySqlCommand cmd = new(sql, connection);
        using MySqlDataReader reader = cmd.ExecuteReader();
        while (reader.Read())
        {
            sahalar.Add(MapSaha(reader));
        }

        return sahalar;
    }

    public List<Saha> TesiseGoreGetir(int tesisId)
    {
        List<Saha> sahalar = new();

        using MySqlConnection connection = _connectionFactory.CreateConnection();
        connection.Open();

        const string sql = @"
            SELECT s.id, s.tesis_id, t.ad AS tesis_adi, s.saha_adi,
                   s.bucuklu_saat_destekli, s.gunduz_saatlik_ucret,
                   s.aksam_saatlik_ucret, s.aktif_mi
            FROM sahalar s
            INNER JOIN tesisler t ON t.id = s.tesis_id
            WHERE s.tesis_id = @tesisId AND s.aktif_mi = 1
            ORDER BY s.id;";

        using MySqlCommand cmd = new(sql, connection);
        cmd.Parameters.AddWithValue("@tesisId", tesisId);
        using MySqlDataReader reader = cmd.ExecuteReader();
        while (reader.Read())
        {
            sahalar.Add(MapSaha(reader));
        }

        return sahalar;
    }

    public Saha? IdIleGetir(int sahaId)
    {
        using MySqlConnection connection = _connectionFactory.CreateConnection();
        connection.Open();

        const string sql = @"
            SELECT s.id, s.tesis_id, t.ad AS tesis_adi, s.saha_adi,
                   s.bucuklu_saat_destekli, s.gunduz_saatlik_ucret,
                   s.aksam_saatlik_ucret, s.aktif_mi
            FROM sahalar s
            INNER JOIN tesisler t ON t.id = s.tesis_id
            WHERE s.id = @id;";

        using MySqlCommand cmd = new(sql, connection);
        cmd.Parameters.AddWithValue("@id", sahaId);
        using MySqlDataReader reader = cmd.ExecuteReader();
        return reader.Read() ? MapSaha(reader) : null;
    }

    internal static Saha MapSaha(MySqlDataReader reader)
    {
        return new Saha
        {
            Id = reader.GetInt32("id"),
            TesisId = reader.GetInt32("tesis_id"),
            TesisAdi = reader.GetString("tesis_adi"),
            SahaAdi = reader.GetString("saha_adi"),
            BucukluSaatDestekli = reader.GetBoolean("bucuklu_saat_destekli"),
            GunduzSaatlikUcret = reader.GetDecimal("gunduz_saatlik_ucret"),
            AksamSaatlikUcret = reader.GetDecimal("aksam_saatlik_ucret"),
            AktifMi = reader.GetBoolean("aktif_mi")
        };
    }
}
