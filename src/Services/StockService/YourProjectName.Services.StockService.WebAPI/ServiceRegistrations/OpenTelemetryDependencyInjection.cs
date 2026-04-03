using YourProjectName.BuildingBlocks.OpenTelemetry.Base;
using YourProjectName.BuildingBlocks.Database.PostgreSQL;
using YourProjectName.BuildingBlocks.Caching.Redis;
namespace YourProjectName.Services.StockService.WebAPI.ServiceRegistrations;

internal static class OpenTelemetryDependencyInjection
{
    internal static IServiceCollection ConfigureTelemetries(
        this IServiceCollection services,
        IHostEnvironment hostEnvironment)
    {
        services
           .ConfigureOpenTelemetry(hostEnvironment.ApplicationName)
           .ConfigurePostgresSqlTelemetry()
           .ConfigureCacheServiceTelemetry()
           .AddOtlpExporter();
        return services;
    }
}
