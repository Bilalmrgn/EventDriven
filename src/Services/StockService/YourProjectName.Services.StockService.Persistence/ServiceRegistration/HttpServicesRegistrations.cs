using Microsoft.Extensions.DependencyInjection;
using YourProjectName.BuildingBlocks.Persistence.HttpHandlers;

namespace YourProjectName.Services.StockService.Persistence.ServiceRegistrations;
internal static class HttpServicesRegistrations
{
    public static IServiceCollection RegisterHttpServices(this IServiceCollection services)
    {
        services.AddTransient<AuthHeaderHandler>();

        return services;
    }
}
