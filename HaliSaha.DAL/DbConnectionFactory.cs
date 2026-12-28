using MySqlConnector;

namespace HaliSaha.DAL;

public class DbConnectionFactory
{
    private readonly string _connectionString;

    public DbConnectionFactory(string connectionString)
    {
        if (string.IsNullOrWhiteSpace(connectionString))
        {
            throw new ArgumentException("Veritabanı bağlantı dizesi boş olamaz.", nameof(connectionString));
        }

        _connectionString = connectionString;
    }

    public MySqlConnection CreateConnection()
    {
        return new MySqlConnection(_connectionString);
    }

    public bool BaglantiTestEt(out string hataMesaji)
    {
        try
        {
            using MySqlConnection connection = CreateConnection();
            connection.Open();
            hataMesaji = string.Empty;
            return true;
        }
        catch (Exception ex)
        {
            hataMesaji = ex.Message;
            return false;
        }
    }
}
