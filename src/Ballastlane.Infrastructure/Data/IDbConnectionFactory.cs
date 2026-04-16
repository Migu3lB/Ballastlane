using Microsoft.Data.Sqlite;

namespace Ballastlane.Infrastructure.Data;

public interface IDbConnectionFactory
{
    SqliteConnection CreateConnection();
}
