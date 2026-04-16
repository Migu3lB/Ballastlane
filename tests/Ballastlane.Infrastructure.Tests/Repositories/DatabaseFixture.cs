using Ballastlane.Infrastructure.Data;
using Microsoft.Data.Sqlite;

namespace Ballastlane.Infrastructure.Tests.Repositories;

public class DatabaseFixture : IDisposable
{
    private readonly SqliteConnection _keepAlive;
    private readonly string _connectionString;

    public IDbConnectionFactory ConnectionFactory { get; }

    public DatabaseFixture()
    {
        var dbName = $"test_{Guid.NewGuid():N}";
        _connectionString = $"Data Source={dbName};Mode=Memory;Cache=Shared";

        _keepAlive = new SqliteConnection(_connectionString);
        _keepAlive.Open();

        ConnectionFactory = new DbConnectionFactory(_connectionString);
        CreateTables();
    }

    private void CreateTables()
    {
        using var command = _keepAlive.CreateCommand();
        command.CommandText = @"
            CREATE TABLE Users (
                Id TEXT PRIMARY KEY NOT NULL,
                Email TEXT NOT NULL UNIQUE,
                PasswordHash TEXT NOT NULL,
                FullName TEXT NOT NULL,
                CreatedAt TEXT NOT NULL
            );

            CREATE TABLE Tasks (
                Id TEXT PRIMARY KEY NOT NULL,
                Title TEXT NOT NULL,
                Description TEXT NOT NULL DEFAULT '',
                Status INTEGER NOT NULL DEFAULT 0,
                DueDate TEXT NOT NULL,
                UserId TEXT NOT NULL,
                CreatedAt TEXT NOT NULL,
                UpdatedAt TEXT NOT NULL,
                FOREIGN KEY (UserId) REFERENCES Users(Id) ON DELETE CASCADE
            );

            CREATE INDEX IX_Tasks_UserId ON Tasks(UserId);";
        command.ExecuteNonQuery();
    }

    public void Dispose() => _keepAlive.Dispose();
}
