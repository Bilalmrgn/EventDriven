using YourProjectName.Services.ProductService.Domain.Categories.Repositories;
using YourProjectName.Services.ProductService.Domain.Products.Repositories;
using YourProjectName.Services.ProductService.Persistence.EntityFrameworkCore.Repositories.Categories;
using YourProjectName.Services.ProductService.Persistence.EntityFrameworkCore.Repositories.Products;

using Microsoft.Extensions.DependencyInjection;

namespace YourProjectName.Services.ProductService.Persistence.ServiceRegistrations;
internal static class RepositoryRegistrations
{
    public static IServiceCollection RegisterRepositories(this IServiceCollection services) =>
        services
            .AddScoped<ICategoryCommandRepository, EfCategoryCommandRepository>()
            .AddScoped<IProductCommandRepository, EfProductCommandRepository>()
            .AddScoped<IProductQueryRepository, EfProductQueryRepository>();
}
