namespace RecordShop.Repositories;

using System.Diagnostics;
using Dapper;
using Microsoft.Data.Sqlite;
using RecordShop.Domain;


public class RecordRepository : IRecordRepository, IDisposable
{
    private readonly SqliteConnection _connection;

    public RecordRepository(string connectionString)
    {
        _connection = new SqliteConnection(connectionString);
        _connection.Open();
        InitialiseDatabase();
    }

    private void InitialiseDatabase()
    {
        _connection.Execute(@"
            CREATE TABLE IF NOT EXISTS Records (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                Title TEXT NOT NULL,
                Artist TEXT NOT NULL,
                Type TEXT NOT NULL,
                PurchasedAt TEXT NOT NULL
            )");
    }


    public void Save(RecordBase record)
    {
        var type = record switch
        {
            Album => nameof(Album),
            MusicSingle => nameof(MusicSingle),
            EP => nameof(EP),
            _ => throw new UnreachableException()
        };
        
        _connection.Execute(
            "INSERT INTO Records (Title, Artist, Type, PurchasedAt) VALUES (@Title, @Artist, @Type, @PurchasedAt)",
            new { record.Title, record.Artist, Type = type, PurchasedAt = DateTime.UtcNow.ToString("o") }
        );
    }

    public IEnumerable<RecordBase> GetAll()
    {
        var rows = _connection.Query("SELECT Title, Artist, Type FROM Records");
        return rows.Select<dynamic, RecordBase>(row => row.Type switch
        {
            nameof(Album) => new Album(row.Title, row.Artist),
            nameof(MusicSingle) => new MusicSingle(row.Title, row.Artist),
            nameof(EP) => new EP(row.Title, row.Artist),
            _ => throw new UnreachableException()
        });
    }

    public void Dispose()
    {
        _connection.Dispose();
        GC.SuppressFinalize(this);
    }
}
