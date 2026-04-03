using System.Data;

namespace YourProjectName.BuildingBlocks.Database.Base.Abstractions;
public interface ISqlConnectionFactory
{
    IDbConnection Create();
}
