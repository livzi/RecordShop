namespace RecordShop.Repositories;

using System;
using System.Collections.Generic;
using System.Diagnostics;
using Dapper;
using Microsoft.Data.Sqlite;
using RecordShop.Domain;


public class RecordRepository : IRecordRepository
{
    private readonly string _connectionString;

    public RecordRepository(string connectionString)
    {
        _connectionString = connectionString;
        InitailiseDatbase();
    }

    private void InitailiseDatbase()
    {
        using var connection = new SqliteConnection(_connectionString);
        connection.Execute(@"
            CREATE TABLE IF NOT EXISTS Records (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                Title TEXT NOT NULL,
                Artist TEXT NOT NULL,
                Type TEXT NOT NULL,
                PurchasedAt TEXT NOT NULL
            )");
    }


    void IRecordRepository.Save(RecordBase record)
    {
        using var connection = new SqliteConnection(_connectionString);
        var type = record switch
        {
            Album => nameof(Album),
            MusicSingle => nameof(MusicSingle),
            EP => nameof(EP),
            _ => throw new UnreachableException()
        };
        
        connection.Execute(
            "INSERT INTO Records (Title, Artist, Type, PurchasedAt) VALUES (@Title, @Artist, @Type, @PurchasedAt)",
            new { record.Title, record.Artist, Type = type, PurchasedAt = DateTime.UtcNow.ToString("o") }
        );
    }

    IEnumerable<RecordBase> IRecordRepository.GetAll()
    {
        using var connection = new SqliteConnection(_connectionString);
        var rows = connection.Query("SELECT Title, Artist, Type FROM Records");
        return rows.Select<dynamic, RecordBase>(row => row.Type switch
        {
            nameof(Album) => new Album(row.Title, row.Artist),
            nameof(MusicSingle) => new MusicSingle(row.Title, row.Artist),
            nameof(EP) => new EP(row.Title, row.Artist),
            _ => throw new UnreachableException()
        });
    }

}
