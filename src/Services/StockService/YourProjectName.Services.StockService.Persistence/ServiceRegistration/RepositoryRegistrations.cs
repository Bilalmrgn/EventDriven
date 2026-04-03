
using Microsoft.Extensions.DependencyInjection;
using YourProjectName.Services.StockService.Application.Interfaces;
using YourProjectName.Services.StockService.Persistence.EntityFrameworkCore.Repositories.Stock;

namespace YourProjectName.Services.StockService.Persistence.ServiceRegistrations;
internal static class RepositoryRegistrations
{
    public static IServiceCollection RegisterRepositories(this IServiceCollection services) =>
        services
            .AddScoped<IStockCommandRepository, EfStockCommandRepository>()
            .AddScoped<IStockQueryRepository, EfStockQueryRepository>();
}
