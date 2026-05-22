using Microsoft.Data.Sqlite;
using System.IO;
using TestTask.Models;

namespace TestTask.Services;

public class SqliteService : ICurrencyRepository {
    private static SqliteService? _instance;
    public static SqliteService Instance => _instance ??= new SqliteService();

    private readonly string _dbPath;
    private readonly string _connectionString;

    private SqliteService() {
        var folder = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
        var appFolder = Path.Combine(folder, "CurrencyApp");
        Directory.CreateDirectory(appFolder);

        _dbPath = Path.Combine(appFolder, "currencies.db");
        _connectionString = $"Data Source={_dbPath}";

        InitializeDatabase();
    }

    private void InitializeDatabase() {
        using var connection = new SqliteConnection(_connectionString);
        connection.Open();

        var cmd = connection.CreateCommand();
        cmd.CommandText = """
            CREATE TABLE IF NOT EXISTS Currencies (
                ID          TEXT PRIMARY KEY,
                NumCode     TEXT NOT NULL DEFAULT '',
                CharCode    TEXT NOT NULL DEFAULT '',
                Nominal     INTEGER NOT NULL DEFAULT 1,
                Name        TEXT NOT NULL DEFAULT '',
                Value       REAL NOT NULL DEFAULT 0,
                Previous    REAL NOT NULL DEFAULT 0,
                IsUserDefined INTEGER NOT NULL DEFAULT 0
            )
            """;
        cmd.ExecuteNonQuery();
    }

    public List<Currency> GetAll() {
        var result = new List<Currency>();

        using var connection = new SqliteConnection(_connectionString);
        connection.Open();

        var cmd = connection.CreateCommand();
        cmd.CommandText = "SELECT * FROM Currencies ORDER BY IsUserDefined ASC, CharCode ASC";

        using var reader = cmd.ExecuteReader();
        while (reader.Read()) {
            result.Add(new Currency {
                ID = reader.GetString(0),
                NumCode = reader.GetString(1),
                CharCode = reader.GetString(2),
                Nominal = reader.GetInt32(3),
                Name = reader.GetString(4),
                Value = (decimal)reader.GetDouble(5),
                Previous = (decimal)reader.GetDouble(6),
                IsUserDefined = reader.GetInt32(7) == 1
            });
        }

        return result;
    }

    public void UpsertApiCurrencies(IEnumerable<Currency> currencies) {
        using var connection = new SqliteConnection(_connectionString);
        connection.Open();

        using var transaction = connection.BeginTransaction();
        foreach (var c in currencies) {
            var cmd = connection.CreateCommand();
            cmd.CommandText = """
                INSERT INTO Currencies (ID, NumCode, CharCode, Nominal, Name, Value, Previous, IsUserDefined)
                VALUES (@id, @num, @char, @nom, @name, @val, @prev, 0)
                ON CONFLICT(ID) DO UPDATE SET
                    NumCode  = excluded.NumCode,
                    CharCode = excluded.CharCode,
                    Nominal  = excluded.Nominal,
                    Name     = excluded.Name,
                    Value    = excluded.Value,
                    Previous = excluded.Previous
                WHERE IsUserDefined = 0
                """;
            cmd.Parameters.AddWithValue("@id", c.ID);
            cmd.Parameters.AddWithValue("@num", c.NumCode);
            cmd.Parameters.AddWithValue("@char", c.CharCode);
            cmd.Parameters.AddWithValue("@nom", c.Nominal);
            cmd.Parameters.AddWithValue("@name", c.Name);
            cmd.Parameters.AddWithValue("@val", (double)c.Value);
            cmd.Parameters.AddWithValue("@prev", (double)c.Previous);
            cmd.ExecuteNonQuery();
        }
        transaction.Commit();
    }

    public void InsertUserCurrency(Currency currency) {
        using var connection = new SqliteConnection(_connectionString);
        connection.Open();

        var cmd = connection.CreateCommand();
        cmd.CommandText = """
            INSERT OR REPLACE INTO Currencies (ID, NumCode, CharCode, Nominal, Name, Value, Previous, IsUserDefined)
            VALUES (@id, @num, @char, @nom, @name, @val, @prev, 1)
            """;
        cmd.Parameters.AddWithValue("@id", currency.ID);
        cmd.Parameters.AddWithValue("@num", currency.NumCode);
        cmd.Parameters.AddWithValue("@char", currency.CharCode);
        cmd.Parameters.AddWithValue("@nom", currency.Nominal);
        cmd.Parameters.AddWithValue("@name", currency.Name);
        cmd.Parameters.AddWithValue("@val", (double)currency.Value);
        cmd.Parameters.AddWithValue("@prev", (double)currency.Previous);
        cmd.ExecuteNonQuery();
    }

    public void Delete(string id) {
        using var connection = new SqliteConnection(_connectionString);
        connection.Open();

        var cmd = connection.CreateCommand();
        cmd.CommandText = "DELETE FROM Currencies WHERE ID = @id";
        cmd.Parameters.AddWithValue("@id", id);
        cmd.ExecuteNonQuery();
    }

    public bool HasData() {
        using var connection = new SqliteConnection(_connectionString);
        connection.Open();

        var cmd = connection.CreateCommand();
        cmd.CommandText = "SELECT COUNT(*) FROM Currencies WHERE IsUserDefined = 0";
        return (long)(cmd.ExecuteScalar() ?? 0L) > 0;
    }
}
