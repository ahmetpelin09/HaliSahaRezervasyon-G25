using System.Text;
using HaliSaha.Entities.Entities;
using HaliSaha.Entities.Interfaces;
using MySqlConnector;

namespace HaliSaha.DAL;

public class MusteriRepository : IMusteriRepository
{
    private readonly DbConnectionFactory _connectionFactory;

    public MusteriRepository(DbConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }

    public List<Musteri> TumunuGetir(string? aramaMetni = null)
    {
        List<Musteri> musteriler = new();
        StringBuilder sql = new(@"
            SELECT id, ad_soyad, telefon, eposta, aktif_mi, kayit_tarihi
            FROM musteriler
            WHERE 1 = 1");

        using MySqlConnection connection = _connectionFactory.CreateConnection();
        connection.Open();

        using MySqlCommand cmd = new();
        cmd.Connection = connection;

        if (!string.IsNullOrWhiteSpace(aramaMetni))
        {
            sql.Append(" AND (ad_soyad LIKE @arama OR telefon LIKE @arama)");
            cmd.Parameters.AddWithValue("@arama", $"%{aramaMetni.Trim()}%");
        }

        sql.Append(" ORDER BY ad_soyad ASC;");
        cmd.CommandText = sql.ToString();

        using MySqlDataReader reader = cmd.ExecuteReader();
        while (reader.Read())
        {
            musteriler.Add(MapMusteri(reader));
        }

        return musteriler;
    }

    public Musteri? IdIleGetir(int musteriId)
    {
        using MySqlConnection connection = _connectionFactory.CreateConnection();
        connection.Open();

        const string sql = @"
            SELECT id, ad_soyad, telefon, eposta, aktif_mi, kayit_tarihi
            FROM musteriler
            WHERE id = @id;";

        using MySqlCommand cmd = new(sql, connection);
        cmd.Parameters.AddWithValue("@id", musteriId);
        using MySqlDataReader reader = cmd.ExecuteReader();
        return reader.Read() ? MapMusteri(reader) : null;
    }

    public Musteri? TelefonIleGetir(string telefon)
    {
        using MySqlConnection connection = _connectionFactory.CreateConnection();
        connection.Open();

        const string sql = @"
            SELECT id, ad_soyad, telefon, eposta, aktif_mi, kayit_tarihi
            FROM musteriler
            WHERE telefon = @telefon;";

        using MySqlCommand cmd = new(sql, connection);
        cmd.Parameters.AddWithValue("@telefon", telefon.Trim());
        using MySqlDataReader reader = cmd.ExecuteReader();
        return reader.Read() ? MapMusteri(reader) : null;
    }

    public int Ekle(Musteri musteri)
    {
        using MySqlConnection connection = _connectionFactory.CreateConnection();
        connection.Open();

        const string sql = @"
            INSERT INTO musteriler (ad_soyad, telefon, eposta, aktif_mi, kayit_tarihi)
            VALUES (@adSoyad, @telefon, @eposta, @aktifMi, @kayitTarihi);
            SELECT LAST_INSERT_ID();";

        using MySqlCommand cmd = new(sql, connection);
        cmd.Parameters.AddWithValue("@adSoyad", musteri.AdSoyad);
        cmd.Parameters.AddWithValue("@telefon", musteri.Telefon);
        cmd.Parameters.AddWithValue("@eposta", (object?)musteri.Eposta ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@aktifMi", musteri.AktifMi);
        cmd.Parameters.AddWithValue("@kayitTarihi", musteri.KayitTarihi);

        int id = Convert.ToInt32(cmd.ExecuteScalar());
        musteri.Id = id;
        return id;
    }

    public void Guncelle(Musteri musteri)
    {
        using MySqlConnection connection = _connectionFactory.CreateConnection();
        connection.Open();

        const string sql = @"
            UPDATE musteriler
            SET ad_soyad = @adSoyad,
                telefon = @telefon,
                eposta = @eposta,
                aktif_mi = 1
            WHERE id = @id;";

        using MySqlCommand cmd = new(sql, connection);
        cmd.Parameters.AddWithValue("@id", musteri.Id);
        cmd.Parameters.AddWithValue("@adSoyad", musteri.AdSoyad);
        cmd.Parameters.AddWithValue("@telefon", musteri.Telefon);
        cmd.Parameters.AddWithValue("@eposta", (object?)musteri.Eposta ?? DBNull.Value);
        cmd.ExecuteNonQuery();
    }

    public bool RezervasyonuVarMi(int musteriId)
    {
        using MySqlConnection connection = _connectionFactory.CreateConnection();
        connection.Open();

        const string sql = "SELECT COUNT(*) FROM rezervasyonlar WHERE musteri_id = @musteriId;";

        using MySqlCommand cmd = new(sql, connection);
        cmd.Parameters.AddWithValue("@musteriId", musteriId);
        return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
    }

    public void Sil(int musteriId)
    {
        using MySqlConnection connection = _connectionFactory.CreateConnection();
        connection.Open();

        const string sql = "DELETE FROM musteriler WHERE id = @id;";

        using MySqlCommand cmd = new(sql, connection);
        cmd.Parameters.AddWithValue("@id", musteriId);
        cmd.ExecuteNonQuery();
    }

    private static Musteri MapMusteri(MySqlDataReader reader)
    {
        int epostaOrdinal = reader.GetOrdinal("eposta");
        return new Musteri
        {
            Id = reader.GetInt32("id"),
            AdSoyad = reader.GetString("ad_soyad"),
            Telefon = reader.GetString("telefon"),
            Eposta = reader.IsDBNull(epostaOrdinal) ? null : reader.GetString(epostaOrdinal),
            AktifMi = reader.GetBoolean("aktif_mi"),
            KayitTarihi = reader.GetDateTime("kayit_tarihi")
        };
    }
}
