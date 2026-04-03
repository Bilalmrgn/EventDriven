using YourProjectName.BuildingBlocks.Caching.Redis;
using YourProjectName.BuildingBlocks.Database.PostgreSQL;
using YourProjectName.BuildingBlocks.OpenTelemetry.Base;

namespace YourProjectName.Services.CategoryService.WebApi.ServiceRegistrations;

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
