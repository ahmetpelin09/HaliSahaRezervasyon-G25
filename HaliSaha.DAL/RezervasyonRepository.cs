using System.Text;
using HaliSaha.Entities.Entities;
using HaliSaha.Entities.Enums;
using HaliSaha.Entities.Interfaces;
using HaliSaha.Entities.Models;
using MySqlConnector;

namespace HaliSaha.DAL;

public class RezervasyonRepository : IRezervasyonRepository
{
    private readonly DbConnectionFactory _connectionFactory;

    private const string TemelSelectSql = @"
        SELECT r.id, r.saha_id, r.musteri_id, r.baslangic_zamani, r.bitis_zamani,
               r.durum, r.saha_ucreti, r.ekipman_ucreti, r.toplam_tutar,
               r.notlar, r.olusturma_tarihi,
               t.id AS tesis_id, t.ad AS tesis_adi,
               s.saha_adi,
               m.ad_soyad AS musteri_adi, m.telefon AS musteri_telefon
        FROM rezervasyonlar r
        INNER JOIN sahalar s ON s.id = r.saha_id
        INNER JOIN tesisler t ON t.id = s.tesis_id
        INNER JOIN musteriler m ON m.id = r.musteri_id";

    public RezervasyonRepository(DbConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }

    public Rezervasyon? IdIleGetir(int rezervasyonId)
    {
        using MySqlConnection connection = _connectionFactory.CreateConnection();
        connection.Open();

        Rezervasyon? rezervasyon = null;
        string sql = $"{TemelSelectSql} WHERE r.id = @id;";

        using (MySqlCommand cmd = new(sql, connection))
        {
            cmd.Parameters.AddWithValue("@id", rezervasyonId);
            using MySqlDataReader reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                rezervasyon = MapRezervasyon(reader);
            }
        }

        if (rezervasyon != null)
        {
            EkipmanlariYukle(connection, new List<Rezervasyon> { rezervasyon });
        }

        return rezervasyon;
    }

    public List<Rezervasyon> Filtrele(RezervasyonFiltre filtre)
    {
        List<Rezervasyon> rezervasyonlar = new();
        StringBuilder sql = new(TemelSelectSql);
        sql.Append(" WHERE 1 = 1");

        using MySqlConnection connection = _connectionFactory.CreateConnection();
        connection.Open();

        using MySqlCommand cmd = new();
        cmd.Connection = connection;

        if (filtre.TesisId.HasValue)
        {
            sql.Append(" AND t.id = @tesisId");
            cmd.Parameters.AddWithValue("@tesisId", filtre.TesisId.Value);
        }

        if (filtre.SahaId.HasValue)
        {
            sql.Append(" AND r.saha_id = @sahaId");
            cmd.Parameters.AddWithValue("@sahaId", filtre.SahaId.Value);
        }

        if (filtre.BaslangicTarihi.HasValue)
        {
            sql.Append(" AND r.baslangic_zamani >= @baslangicTarihi");
            cmd.Parameters.AddWithValue("@baslangicTarihi", filtre.BaslangicTarihi.Value.Date);
        }

        if (filtre.BitisTarihi.HasValue)
        {
            sql.Append(" AND r.baslangic_zamani < @bitisTarihi");
            cmd.Parameters.AddWithValue("@bitisTarihi", filtre.BitisTarihi.Value.Date.AddDays(1));
        }

        if (filtre.Durum.HasValue)
        {
            sql.Append(" AND r.durum = @durum");
            cmd.Parameters.AddWithValue("@durum", filtre.Durum.Value.ToString());
        }

        if (!string.IsNullOrWhiteSpace(filtre.AramaMetni))
        {
            sql.Append(" AND (m.ad_soyad LIKE @arama OR m.telefon LIKE @arama)");
            cmd.Parameters.AddWithValue("@arama", $"%{filtre.AramaMetni.Trim()}%");
        }

        sql.Append(" ORDER BY r.baslangic_zamani DESC, r.id DESC;");
        cmd.CommandText = sql.ToString();

        using (MySqlDataReader reader = cmd.ExecuteReader())
        {
            while (reader.Read())
            {
                rezervasyonlar.Add(MapRezervasyon(reader));
            }
        }

        EkipmanlariYukle(connection, rezervasyonlar);
        return rezervasyonlar;
    }

    public List<Rezervasyon> SahayaVeAraligaGoreAktifleriGetir(
        int sahaId,
        DateTime aralikBaslangic,
        DateTime aralikBitis,
        int? haricRezervasyonId = null)
    {
        List<Rezervasyon> rezervasyonlar = new();
        StringBuilder sql = new(TemelSelectSql);
        sql.Append(@"
            WHERE r.saha_id = @sahaId
              AND r.durum <> 'IptalEdildi'
              AND r.baslangic_zamani < @aralikBitis
              AND r.bitis_zamani > @aralikBaslangic");

        using MySqlConnection connection = _connectionFactory.CreateConnection();
        connection.Open();

        using MySqlCommand cmd = new();
        cmd.Connection = connection;
        cmd.Parameters.AddWithValue("@sahaId", sahaId);
        cmd.Parameters.AddWithValue("@aralikBaslangic", aralikBaslangic);
        cmd.Parameters.AddWithValue("@aralikBitis", aralikBitis);

        if (haricRezervasyonId.HasValue)
        {
            sql.Append(" AND r.id <> @haricId");
            cmd.Parameters.AddWithValue("@haricId", haricRezervasyonId.Value);
        }

        sql.Append(" ORDER BY r.baslangic_zamani ASC;");
        cmd.CommandText = sql.ToString();

        using (MySqlDataReader reader = cmd.ExecuteReader())
        {
            while (reader.Read())
            {
                rezervasyonlar.Add(MapRezervasyon(reader));
            }
        }

        EkipmanlariYukle(connection, rezervasyonlar);
        return rezervasyonlar;
    }

    public List<Rezervasyon> TesiseVeAraligaGoreAktifleriGetir(
        int tesisId,
        DateTime aralikBaslangic,
        DateTime aralikBitis,
        int? haricRezervasyonId = null)
    {
        List<Rezervasyon> rezervasyonlar = new();
        StringBuilder sql = new(TemelSelectSql);
        sql.Append(@"
            WHERE s.tesis_id = @tesisId
              AND r.durum <> 'IptalEdildi'
              AND r.baslangic_zamani < @aralikBitis
              AND r.bitis_zamani > @aralikBaslangic");

        using MySqlConnection connection = _connectionFactory.CreateConnection();
        connection.Open();

        using MySqlCommand cmd = new();
        cmd.Connection = connection;
        cmd.Parameters.AddWithValue("@tesisId", tesisId);
        cmd.Parameters.AddWithValue("@aralikBaslangic", aralikBaslangic);
        cmd.Parameters.AddWithValue("@aralikBitis", aralikBitis);

        if (haricRezervasyonId.HasValue)
        {
            sql.Append(" AND r.id <> @haricId");
            cmd.Parameters.AddWithValue("@haricId", haricRezervasyonId.Value);
        }

        sql.Append(" ORDER BY r.baslangic_zamani ASC;");
        cmd.CommandText = sql.ToString();

        using (MySqlDataReader reader = cmd.ExecuteReader())
        {
            while (reader.Read())
            {
                rezervasyonlar.Add(MapRezervasyon(reader));
            }
        }

        EkipmanlariYukle(connection, rezervasyonlar);
        return rezervasyonlar;
    }

    public bool CakismaVarMi(
        int sahaId,
        DateTime yeniBaslangic,
        DateTime yeniBitis,
        int? haricRezervasyonId = null)
    {
        using MySqlConnection connection = _connectionFactory.CreateConnection();
        connection.Open();

        StringBuilder sql = new(@"
            SELECT COUNT(*)
            FROM rezervasyonlar
            WHERE saha_id = @sahaId
              AND durum <> 'IptalEdildi'
              AND baslangic_zamani < @yeniBitis
              AND bitis_zamani > @yeniBaslangic");

        using MySqlCommand cmd = new();
        cmd.Connection = connection;
        cmd.Parameters.AddWithValue("@sahaId", sahaId);
        cmd.Parameters.AddWithValue("@yeniBaslangic", yeniBaslangic);
        cmd.Parameters.AddWithValue("@yeniBitis", yeniBitis);

        if (haricRezervasyonId.HasValue)
        {
            sql.Append(" AND id <> @haricId");
            cmd.Parameters.AddWithValue("@haricId", haricRezervasyonId.Value);
        }

        sql.Append(';');
        cmd.CommandText = sql.ToString();

        int sayi = Convert.ToInt32(cmd.ExecuteScalar());
        return sayi > 0;
    }

    public int Ekle(Rezervasyon rezervasyon)
    {
        using MySqlConnection connection = _connectionFactory.CreateConnection();
        connection.Open();

        using MySqlTransaction transaction = connection.BeginTransaction();
        try
        {
            const string insertRezSql = @"
                INSERT INTO rezervasyonlar
                    (saha_id, musteri_id, baslangic_zamani, bitis_zamani, durum,
                     saha_ucreti, ekipman_ucreti, toplam_tutar, notlar, olusturma_tarihi)
                VALUES
                    (@sahaId, @musteriId, @baslangic, @bitis, @durum,
                     @sahaUcreti, @ekipmanUcreti, @toplamTutar, @notlar, @olusturmaTarihi);
                SELECT LAST_INSERT_ID();";

            int rezervasyonId;
            using (MySqlCommand cmd = new(insertRezSql, connection, transaction))
            {
                cmd.Parameters.AddWithValue("@sahaId", rezervasyon.SahaId);
                cmd.Parameters.AddWithValue("@musteriId", rezervasyon.MusteriId);
                cmd.Parameters.AddWithValue("@baslangic", rezervasyon.BaslangicZamani);
                cmd.Parameters.AddWithValue("@bitis", rezervasyon.BitisZamani);
                cmd.Parameters.AddWithValue("@durum", rezervasyon.Durum.ToString());
                cmd.Parameters.AddWithValue("@sahaUcreti", rezervasyon.SahaUcreti);
                cmd.Parameters.AddWithValue("@ekipmanUcreti", rezervasyon.EkipmanUcreti);
                cmd.Parameters.AddWithValue("@toplamTutar", rezervasyon.ToplamTutar);
                cmd.Parameters.AddWithValue("@notlar", (object?)rezervasyon.Notlar ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@olusturmaTarihi", rezervasyon.OlusturmaTarihi);

                rezervasyonId = Convert.ToInt32(cmd.ExecuteScalar());
            }

            EkipmanlariKaydet(connection, transaction, rezervasyonId, rezervasyon.Ekipmanlar);
            transaction.Commit();
            rezervasyon.IdAta(rezervasyonId);
            return rezervasyonId;
        }
        catch
        {
            transaction.Rollback();
            throw;
        }
    }

    public void Guncelle(Rezervasyon rezervasyon)
    {
        using MySqlConnection connection = _connectionFactory.CreateConnection();
        connection.Open();

        using MySqlTransaction transaction = connection.BeginTransaction();
        try
        {
            const string updateRezSql = @"
                UPDATE rezervasyonlar
                SET saha_id = @sahaId,
                    musteri_id = @musteriId,
                    baslangic_zamani = @baslangic,
                    bitis_zamani = @bitis,
                    durum = @durum,
                    saha_ucreti = @sahaUcreti,
                    ekipman_ucreti = @ekipmanUcreti,
                    toplam_tutar = @toplamTutar,
                    notlar = @notlar
                WHERE id = @id;";

            using (MySqlCommand cmd = new(updateRezSql, connection, transaction))
            {
                cmd.Parameters.AddWithValue("@id", rezervasyon.Id);
                cmd.Parameters.AddWithValue("@sahaId", rezervasyon.SahaId);
                cmd.Parameters.AddWithValue("@musteriId", rezervasyon.MusteriId);
                cmd.Parameters.AddWithValue("@baslangic", rezervasyon.BaslangicZamani);
                cmd.Parameters.AddWithValue("@bitis", rezervasyon.BitisZamani);
                cmd.Parameters.AddWithValue("@durum", rezervasyon.Durum.ToString());
                cmd.Parameters.AddWithValue("@sahaUcreti", rezervasyon.SahaUcreti);
                cmd.Parameters.AddWithValue("@ekipmanUcreti", rezervasyon.EkipmanUcreti);
                cmd.Parameters.AddWithValue("@toplamTutar", rezervasyon.ToplamTutar);
                cmd.Parameters.AddWithValue("@notlar", (object?)rezervasyon.Notlar ?? DBNull.Value);
                cmd.ExecuteNonQuery();
            }

            const string deleteEkipmanSql = "DELETE FROM rezervasyon_ekipmanlari WHERE rezervasyon_id = @rezervasyonId;";
            using (MySqlCommand delCmd = new(deleteEkipmanSql, connection, transaction))
            {
                delCmd.Parameters.AddWithValue("@rezervasyonId", rezervasyon.Id);
                delCmd.ExecuteNonQuery();
            }

            EkipmanlariKaydet(connection, transaction, rezervasyon.Id, rezervasyon.Ekipmanlar);
            transaction.Commit();
        }
        catch
        {
            transaction.Rollback();
            throw;
        }
    }

    public void DurumGuncelle(int rezervasyonId, RezervasyonDurumu yeniDurum)
    {
        using MySqlConnection connection = _connectionFactory.CreateConnection();
        connection.Open();

        const string sql = "UPDATE rezervasyonlar SET durum = @durum WHERE id = @id;";
        using MySqlCommand cmd = new(sql, connection);
        cmd.Parameters.AddWithValue("@id", rezervasyonId);
        cmd.Parameters.AddWithValue("@durum", yeniDurum.ToString());
        cmd.ExecuteNonQuery();
    }

    private static void EkipmanlariKaydet(
        MySqlConnection connection,
        MySqlTransaction transaction,
        int rezervasyonId,
        IReadOnlyList<RezervasyonEkipman> ekipmanlar)
    {
        if (ekipmanlar.Count == 0)
        {
            return;
        }

        const string insertEkipmanSql = @"
            INSERT INTO rezervasyon_ekipmanlari
                (rezervasyon_id, ekipman_turu_id, adet, birim_ucret, ara_toplam)
            VALUES
                (@rezervasyonId, @ekipmanTuruId, @adet, @birimUcret, @araToplam);";

        foreach (RezervasyonEkipman item in ekipmanlar)
        {
            using MySqlCommand cmd = new(insertEkipmanSql, connection, transaction);
            cmd.Parameters.AddWithValue("@rezervasyonId", rezervasyonId);
            cmd.Parameters.AddWithValue("@ekipmanTuruId", item.EkipmanTuruId);
            cmd.Parameters.AddWithValue("@adet", item.Adet);
            cmd.Parameters.AddWithValue("@birimUcret", item.BirimUcret);
            cmd.Parameters.AddWithValue("@araToplam", item.AraToplam);
            cmd.ExecuteNonQuery();
        }
    }

    private static void EkipmanlariYukle(MySqlConnection connection, List<Rezervasyon> rezervasyonlar)
    {
        if (rezervasyonlar.Count == 0)
        {
            return;
        }

        List<RezervasyonEkipman> tumEkipmanlar = new();

        using MySqlCommand cmd = new();
        cmd.Connection = connection;

        List<string> paramNames = new();
        for (int i = 0; i < rezervasyonlar.Count; i++)
        {
            string pName = $"@id{i}";
            paramNames.Add(pName);
            cmd.Parameters.AddWithValue(pName, rezervasyonlar[i].Id);
        }

        cmd.CommandText = $@"
            SELECT re.id, re.rezervasyon_id, re.ekipman_turu_id,
                   et.kod AS ekipman_kodu, et.ad AS ekipman_adi,
                   re.adet, re.birim_ucret, re.ara_toplam
            FROM rezervasyon_ekipmanlari re
            INNER JOIN ekipman_turleri et ON et.id = re.ekipman_turu_id
            WHERE re.rezervasyon_id IN ({string.Join(", ", paramNames)})
            ORDER BY re.ekipman_turu_id;";

        using (MySqlDataReader reader = cmd.ExecuteReader())
        {
            while (reader.Read())
            {
                int rezId = reader.GetInt32("rezervasyon_id");
                RezervasyonEkipman item = RezervasyonEkipman.VeritabanindanYukle(
                    reader.GetInt32("id"),
                    rezId,
                    reader.GetInt32("ekipman_turu_id"),
                    reader.GetString("ekipman_kodu"),
                    reader.GetString("ekipman_adi"),
                    reader.GetInt32("adet"),
                    reader.GetDecimal("birim_ucret"),
                    reader.GetDecimal("ara_toplam"));

                tumEkipmanlar.Add(item);
            }
        }

        foreach (Rezervasyon rez in rezervasyonlar)
        {
            List<RezervasyonEkipman> rezEkipmanlari = new();
            foreach (RezervasyonEkipman item in tumEkipmanlar)
            {
                if (item.RezervasyonId == rez.Id)
                {
                    rezEkipmanlari.Add(item);
                }
            }

            rez.EkipmanlariYukle(rezEkipmanlari);
        }
    }

    private static Rezervasyon MapRezervasyon(MySqlDataReader reader)
    {
        string durumMetni = reader.GetString("durum");
        if (!Enum.TryParse(durumMetni, out RezervasyonDurumu durum))
        {
            throw new InvalidOperationException($"Geçersiz rezervasyon durumu: {durumMetni}");
        }

        int notlarOrdinal = reader.GetOrdinal("notlar");
        return Rezervasyon.VeritabanindanYukle(
            reader.GetInt32("id"),
            reader.GetInt32("saha_id"),
            reader.GetInt32("musteri_id"),
            reader.GetDateTime("baslangic_zamani"),
            reader.GetDateTime("bitis_zamani"),
            durum,
            reader.GetDecimal("saha_ucreti"),
            reader.GetDecimal("ekipman_ucreti"),
            reader.GetDecimal("toplam_tutar"),
            reader.IsDBNull(notlarOrdinal) ? null : reader.GetString(notlarOrdinal),
            reader.GetDateTime("olusturma_tarihi"),
            reader.GetInt32("tesis_id"),
            reader.GetString("tesis_adi"),
            reader.GetString("saha_adi"),
            reader.GetString("musteri_adi"),
            reader.GetString("musteri_telefon"));
    }
}
