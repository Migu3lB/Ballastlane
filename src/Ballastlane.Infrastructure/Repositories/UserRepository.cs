using Ballastlane.Domain.Entities;
using Ballastlane.Domain.Interfaces;
using Ballastlane.Infrastructure.Data;

namespace Ballastlane.Infrastructure.Repositories;

public class UserRepository : IUserRepository
{
    private readonly IDbConnectionFactory _connectionFactory;

    public UserRepository(IDbConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }

    public async Task<User?> GetByIdAsync(Guid id)
    {
        using var connection = _connectionFactory.CreateConnection();
        await connection.OpenAsync();

        using var command = connection.CreateCommand();
        command.CommandText = @"
            SELECT Id, Email, PasswordHash, FullName, CreatedAt
            FROM Users WHERE Id = @Id";
        command.Parameters.AddWithValue("@Id", id.ToString());

        using var reader = await command.ExecuteReaderAsync();
        if (!await reader.ReadAsync()) return null;

        return MapFromReader(reader);
    }

    public async Task<User?> GetByEmailAsync(string email)
    {
        using var connection = _connectionFactory.CreateConnection();
        await connection.OpenAsync();

        using var command = connection.CreateCommand();
        command.CommandText = @"
            SELECT Id, Email, PasswordHash, FullName, CreatedAt
            FROM Users WHERE Email = @Email";
        command.Parameters.AddWithValue("@Email", email.ToLowerInvariant());

        using var reader = await command.ExecuteReaderAsync();
        if (!await reader.ReadAsync()) return null;

        return MapFromReader(reader);
    }

    public async Task<User> CreateAsync(User user)
    {
        using var connection = _connectionFactory.CreateConnection();
        await connection.OpenAsync();

        using var command = connection.CreateCommand();
        command.CommandText = @"
            INSERT INTO Users (Id, Email, PasswordHash, FullName, CreatedAt)
            VALUES (@Id, @Email, @PasswordHash, @FullName, @CreatedAt)";
        command.Parameters.AddWithValue("@Id", user.Id.ToString());
        command.Parameters.AddWithValue("@Email", user.Email);
        command.Parameters.AddWithValue("@PasswordHash", user.PasswordHash);
        command.Parameters.AddWithValue("@FullName", user.FullName);
        command.Parameters.AddWithValue("@CreatedAt", user.CreatedAt.ToString("o"));

        await command.ExecuteNonQueryAsync();
        return user;
    }

    public async Task<bool> ExistsByEmailAsync(string email)
    {
        using var connection = _connectionFactory.CreateConnection();
        await connection.OpenAsync();

        using var command = connection.CreateCommand();
        command.CommandText = "SELECT COUNT(*) FROM Users WHERE Email = @Email";
        command.Parameters.AddWithValue("@Email", email.ToLowerInvariant());

        var count = Convert.ToInt64(await command.ExecuteScalarAsync());
        return count > 0;
    }

    private static User MapFromReader(Microsoft.Data.Sqlite.SqliteDataReader reader) =>
        User.FromDatabase(
            Guid.Parse(reader.GetString(0)),
            reader.GetString(1),
            reader.GetString(2),
            reader.GetString(3),
            DateTime.Parse(reader.GetString(4)));
}
