using Ballastlane.Domain.Entities;
using Ballastlane.Domain.Enums;
using Ballastlane.Domain.Interfaces;
using Ballastlane.Infrastructure.Data;

namespace Ballastlane.Infrastructure.Repositories;

public class TaskRepository : ITaskRepository
{
    private readonly IDbConnectionFactory _connectionFactory;

    public TaskRepository(IDbConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }

    public async Task<TaskItem?> GetByIdAsync(Guid id, Guid userId)
    {
        using var connection = _connectionFactory.CreateConnection();
        await connection.OpenAsync();

        using var command = connection.CreateCommand();
        command.CommandText = @"
            SELECT Id, Title, Description, Status, DueDate, UserId, CreatedAt, UpdatedAt
            FROM Tasks WHERE Id = @Id AND UserId = @UserId";
        command.Parameters.AddWithValue("@Id", id.ToString());
        command.Parameters.AddWithValue("@UserId", userId.ToString());

        using var reader = await command.ExecuteReaderAsync();
        if (!await reader.ReadAsync()) return null;

        return MapFromReader(reader);
    }

    public async Task<IEnumerable<TaskItem>> GetAllByUserIdAsync(Guid userId)
    {
        using var connection = _connectionFactory.CreateConnection();
        await connection.OpenAsync();

        using var command = connection.CreateCommand();
        command.CommandText = @"
            SELECT Id, Title, Description, Status, DueDate, UserId, CreatedAt, UpdatedAt
            FROM Tasks WHERE UserId = @UserId ORDER BY CreatedAt DESC";
        command.Parameters.AddWithValue("@UserId", userId.ToString());

        using var reader = await command.ExecuteReaderAsync();
        var tasks = new List<TaskItem>();

        while (await reader.ReadAsync())
            tasks.Add(MapFromReader(reader));

        return tasks;
    }

    public async Task<TaskItem> CreateAsync(TaskItem task)
    {
        using var connection = _connectionFactory.CreateConnection();
        await connection.OpenAsync();

        using var command = connection.CreateCommand();
        command.CommandText = @"
            INSERT INTO Tasks (Id, Title, Description, Status, DueDate, UserId, CreatedAt, UpdatedAt)
            VALUES (@Id, @Title, @Description, @Status, @DueDate, @UserId, @CreatedAt, @UpdatedAt)";
        command.Parameters.AddWithValue("@Id", task.Id.ToString());
        command.Parameters.AddWithValue("@Title", task.Title);
        command.Parameters.AddWithValue("@Description", task.Description);
        command.Parameters.AddWithValue("@Status", (int)task.Status);
        command.Parameters.AddWithValue("@DueDate", task.DueDate.ToString("o"));
        command.Parameters.AddWithValue("@UserId", task.UserId.ToString());
        command.Parameters.AddWithValue("@CreatedAt", task.CreatedAt.ToString("o"));
        command.Parameters.AddWithValue("@UpdatedAt", task.UpdatedAt.ToString("o"));

        await command.ExecuteNonQueryAsync();
        return task;
    }

    public async Task<TaskItem> UpdateAsync(TaskItem task)
    {
        using var connection = _connectionFactory.CreateConnection();
        await connection.OpenAsync();

        using var command = connection.CreateCommand();
        command.CommandText = @"
            UPDATE Tasks SET Title = @Title, Description = @Description,
            Status = @Status, DueDate = @DueDate, UpdatedAt = @UpdatedAt
            WHERE Id = @Id AND UserId = @UserId";
        command.Parameters.AddWithValue("@Id", task.Id.ToString());
        command.Parameters.AddWithValue("@Title", task.Title);
        command.Parameters.AddWithValue("@Description", task.Description);
        command.Parameters.AddWithValue("@Status", (int)task.Status);
        command.Parameters.AddWithValue("@DueDate", task.DueDate.ToString("o"));
        command.Parameters.AddWithValue("@UserId", task.UserId.ToString());
        command.Parameters.AddWithValue("@UpdatedAt", task.UpdatedAt.ToString("o"));

        await command.ExecuteNonQueryAsync();
        return task;
    }

    public async Task<bool> DeleteAsync(Guid id, Guid userId)
    {
        using var connection = _connectionFactory.CreateConnection();
        await connection.OpenAsync();

        using var command = connection.CreateCommand();
        command.CommandText = "DELETE FROM Tasks WHERE Id = @Id AND UserId = @UserId";
        command.Parameters.AddWithValue("@Id", id.ToString());
        command.Parameters.AddWithValue("@UserId", userId.ToString());

        var rows = await command.ExecuteNonQueryAsync();
        return rows > 0;
    }

    private static TaskItem MapFromReader(Microsoft.Data.Sqlite.SqliteDataReader reader) =>
        TaskItem.FromDatabase(
            Guid.Parse(reader.GetString(0)),
            reader.GetString(1),
            reader.GetString(2),
            (TaskItemStatus)reader.GetInt32(3),
            DateTime.Parse(reader.GetString(4)),
            Guid.Parse(reader.GetString(5)),
            DateTime.Parse(reader.GetString(6)),
            DateTime.Parse(reader.GetString(7)));
}
