using System.Data;
using YourProjectName.BuildingBlocks.Database.Base.Abstractions;
using Npgsql;

namespace YourProjectName.BuildingBlocks.Database.PostgreSQL;
internal sealed class SqlConnectionFactory
    (string connectionString) : ISqlConnectionFactory
{
    public IDbConnection Create() => new NpgsqlConnection(connectionString);
}
