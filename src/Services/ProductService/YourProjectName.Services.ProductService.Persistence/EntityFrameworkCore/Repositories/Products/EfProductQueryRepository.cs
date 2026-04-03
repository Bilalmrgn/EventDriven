using CSharpEssentials;
using YourProjectName.Services.ProductService.Domain.Products.Fields;
using YourProjectName.Services.ProductService.Domain.Products.ReadModels;
using YourProjectName.Services.ProductService.Domain.Products.Repositories;
using YourProjectName.Services.ProductService.Persistence.EntityFrameworkCore.Contexts;
using Microsoft.EntityFrameworkCore;

namespace YourProjectName.Services.ProductService.Persistence.EntityFrameworkCore.Repositories.Products;
internal sealed class EfProductQueryRepository(
    ApplicationReadDbContext context) : IProductQueryRepository
{
    public async Task<Maybe<ProductReadModel>> GetProductByIdAsync(ProductId productId, CancellationToken cancellationToken = default)
    {
        return await context.Products
            .Where(product => product.Id == productId.Value)
            .FirstOrDefaultAsync(cancellationToken);
    }

    public Task<ProductReadModel[]> GetProductsByCategoryId(CategoryId categoryId, CancellationToken cancellationToken = default)
    {
        return context.Products
            .Where(product => product.Category == categoryId.Value)
            .OrderByDescending(product => product.CreatedAt)
            .ToArrayAsync(cancellationToken);
    }
}
