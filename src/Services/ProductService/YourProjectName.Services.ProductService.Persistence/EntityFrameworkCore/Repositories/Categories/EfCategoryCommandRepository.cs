using CSharpEssentials;
using YourProjectName.Services.ProductService.Domain.Categories.Repositories;
using YourProjectName.Services.ProductService.Domain.Products;
using YourProjectName.Services.ProductService.Domain.Products.Fields;
using YourProjectName.Services.ProductService.Persistence.EntityFrameworkCore.Contexts;
using Microsoft.EntityFrameworkCore;

namespace YourProjectName.Services.ProductService.Persistence.EntityFrameworkCore.Repositories.Categories;
internal sealed class EfCategoryCommandRepository(
    ApplicationWriteDbContext context) : ICategoryCommandRepository
{
    public async Task<Result> DeleteProductsByCategoryIdAsync(CategoryId categoryId, CancellationToken cancellationToken = default)
    {
        Product[] products = await context.Products
            .Where(p => p.Category == categoryId)
            .ToArrayAsync(cancellationToken);

        if (products.Length == 0)
            return Result.Success();

        foreach (Product item in products)
            item.Delete();

        context.Products.RemoveRange(products);
        await context.SaveChangesAsync(cancellationToken);
        return Result.Success();
    }
}
