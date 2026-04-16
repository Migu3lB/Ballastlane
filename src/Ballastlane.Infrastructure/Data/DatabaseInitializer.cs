using Ballastlane.Application.Interfaces;

namespace Ballastlane.Infrastructure.Data;

public class DatabaseInitializer
{
    private readonly IDbConnectionFactory _connectionFactory;
    private readonly IPasswordHasher _passwordHasher;

    public DatabaseInitializer(IDbConnectionFactory connectionFactory, IPasswordHasher passwordHasher)
    {
        _connectionFactory = connectionFactory;
        _passwordHasher = passwordHasher;
    }

    public async Task InitializeAsync()
    {
        using var connection = _connectionFactory.CreateConnection();
        await connection.OpenAsync();

        await CreateTablesAsync(connection);
        await SeedDataAsync(connection);
    }

    private static async Task CreateTablesAsync(Microsoft.Data.Sqlite.SqliteConnection connection)
    {
        using var command = connection.CreateCommand();
        command.CommandText = @"
            CREATE TABLE IF NOT EXISTS Users (
                Id TEXT PRIMARY KEY NOT NULL,
                Email TEXT NOT NULL UNIQUE,
                PasswordHash TEXT NOT NULL,
                FullName TEXT NOT NULL,
                CreatedAt TEXT NOT NULL
            );

            CREATE TABLE IF NOT EXISTS Tasks (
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

            CREATE INDEX IF NOT EXISTS IX_Tasks_UserId ON Tasks(UserId);";

        await command.ExecuteNonQueryAsync();
    }

    private async Task SeedDataAsync(Microsoft.Data.Sqlite.SqliteConnection connection)
    {
        using var checkCommand = connection.CreateCommand();
        checkCommand.CommandText = "SELECT COUNT(*) FROM Users WHERE Email = 'demo@ballastlane.com'";
        var count = Convert.ToInt64(await checkCommand.ExecuteScalarAsync());

        if (count > 0) return;

        var userId = "a1b2c3d4-e5f6-7890-abcd-ef1234567890";
        var passwordHash = _passwordHasher.Hash("Password123!");
        var now = DateTime.UtcNow.ToString("o");

        using var userCommand = connection.CreateCommand();
        userCommand.CommandText = @"
            INSERT INTO Users (Id, Email, PasswordHash, FullName, CreatedAt)
            VALUES (@Id, @Email, @PasswordHash, @FullName, @CreatedAt)";
        userCommand.Parameters.AddWithValue("@Id", userId);
        userCommand.Parameters.AddWithValue("@Email", "demo@ballastlane.com");
        userCommand.Parameters.AddWithValue("@PasswordHash", passwordHash);
        userCommand.Parameters.AddWithValue("@FullName", "Demo User");
        userCommand.Parameters.AddWithValue("@CreatedAt", now);
        await userCommand.ExecuteNonQueryAsync();

        var tasks = new[]
        {
            (Id: Guid.NewGuid().ToString(), Title: "Review project requirements",
             Desc: "Go through the technical interview requirements document",
             Status: 0, DueDate: DateTime.UtcNow.AddDays(14).ToString("o")),
            (Id: Guid.NewGuid().ToString(), Title: "Set up CI/CD pipeline",
             Desc: "Configure automated builds and deployment",
             Status: 1, DueDate: DateTime.UtcNow.AddDays(30).ToString("o")),
            (Id: Guid.NewGuid().ToString(), Title: "Write API documentation",
             Desc: "Document all endpoints with request and response examples",
             Status: 0, DueDate: DateTime.UtcNow.AddDays(21).ToString("o"))
        };

        foreach (var task in tasks)
        {
            using var taskCommand = connection.CreateCommand();
            taskCommand.CommandText = @"
                INSERT INTO Tasks (Id, Title, Description, Status, DueDate, UserId, CreatedAt, UpdatedAt)
                VALUES (@Id, @Title, @Description, @Status, @DueDate, @UserId, @CreatedAt, @UpdatedAt)";
            taskCommand.Parameters.AddWithValue("@Id", task.Id);
            taskCommand.Parameters.AddWithValue("@Title", task.Title);
            taskCommand.Parameters.AddWithValue("@Description", task.Desc);
            taskCommand.Parameters.AddWithValue("@Status", task.Status);
            taskCommand.Parameters.AddWithValue("@DueDate", task.DueDate);
            taskCommand.Parameters.AddWithValue("@UserId", userId);
            taskCommand.Parameters.AddWithValue("@CreatedAt", now);
            taskCommand.Parameters.AddWithValue("@UpdatedAt", now);
            await taskCommand.ExecuteNonQueryAsync();
        }
    }
}
