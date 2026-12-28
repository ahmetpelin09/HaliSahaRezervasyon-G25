using HaliSaha.Entities.Entities;
using HaliSaha.Entities.Interfaces;
using MySqlConnector;

namespace HaliSaha.DAL;

public class EkipmanRepository : IEkipmanRepository
{
    private readonly DbConnectionFactory _connectionFactory;

    public EkipmanRepository(DbConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }

    public List<EkipmanTuru> TumTurleriGetir()
    {
        List<EkipmanTuru> turler = new();

        using MySqlConnection connection = _connectionFactory.CreateConnection();
        connection.Open();

        const string sql = @"
            SELECT id, kod, ad, saha_basina_max_adet, yenilenme_suresi_saat, birim_kira_ucreti
            FROM ekipman_turleri
            ORDER BY id;";

        using MySqlCommand cmd = new(sql, connection);
        using MySqlDataReader reader = cmd.ExecuteReader();
        while (reader.Read())
        {
            turler.Add(MapEkipmanTuru(reader));
        }

        return turler;
    }

    public EkipmanTuru? IdIleGetir(int ekipmanTuruId)
    {
        using MySqlConnection connection = _connectionFactory.CreateConnection();
        connection.Open();

        const string sql = @"
            SELECT id, kod, ad, saha_basina_max_adet, yenilenme_suresi_saat, birim_kira_ucreti
            FROM ekipman_turleri
            WHERE id = @id;";

        using MySqlCommand cmd = new(sql, connection);
        cmd.Parameters.AddWithValue("@id", ekipmanTuruId);
        using MySqlDataReader reader = cmd.ExecuteReader();
        return reader.Read() ? MapEkipmanTuru(reader) : null;
    }

    public EkipmanTuru? KodIleGetir(string kod)
    {
        using MySqlConnection connection = _connectionFactory.CreateConnection();
        connection.Open();

        const string sql = @"
            SELECT id, kod, ad, saha_basina_max_adet, yenilenme_suresi_saat, birim_kira_ucreti
            FROM ekipman_turleri
            WHERE kod = @kod;";

        using MySqlCommand cmd = new(sql, connection);
        cmd.Parameters.AddWithValue("@kod", kod.Trim().ToUpperInvariant());
        using MySqlDataReader reader = cmd.ExecuteReader();
        return reader.Read() ? MapEkipmanTuru(reader) : null;
    }

    private static EkipmanTuru MapEkipmanTuru(MySqlDataReader reader)
    {
        return new EkipmanTuru
        {
            Id = reader.GetInt32("id"),
            Kod = reader.GetString("kod"),
            Ad = reader.GetString("ad"),
            SahaBasinaMaxAdet = reader.GetInt32("saha_basina_max_adet"),
            YenilenmeSuresiSaat = reader.GetInt32("yenilenme_suresi_saat"),
            BirimKiraUcreti = reader.GetDecimal("birim_kira_ucreti")
        };
    }
}
