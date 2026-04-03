using YourProjectName.Services.ProductService.Domain.Categories.Services;
using YourProjectName.Services.ProductService.Persistence.Categories.Services;
using Microsoft.Extensions.DependencyInjection;

namespace YourProjectName.Services.ProductService.Persistence.ServiceRegistrations;

internal static class ServicesRegistrations
{
    public static IServiceCollection RegisterServices(this IServiceCollection services)
    {
        services.AddScoped<ICategoryService, CategoryService>();
        return services;
    }
}
