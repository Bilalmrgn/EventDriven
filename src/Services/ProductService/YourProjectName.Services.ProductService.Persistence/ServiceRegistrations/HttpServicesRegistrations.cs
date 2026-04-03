using YourProjectName.BuildingBlocks.Persistence.Extensions;
using YourProjectName.BuildingBlocks.Persistence.HttpHandlers;
using YourProjectName.Services.Info;
using YourProjectName.Services.ProductService.Persistence.Categories.HttpServices;
using Microsoft.Extensions.DependencyInjection;
using Refit;

namespace YourProjectName.Services.ProductService.Persistence.ServiceRegistrations;
internal static class HttpServicesRegistrations
{
    public static IServiceCollection RegisterHttpServices(this IServiceCollection services)
    {
        services.AddTransient<AuthHeaderHandler>();
        services
            .AddRefitClient<IHttpCategoryService>()
            .ConfigureHttpClientWithServiceName(ServiceKeys.CategoryService)
            .AddHttpMessageHandler<AuthHeaderHandler>();


        return services;
    }
}
