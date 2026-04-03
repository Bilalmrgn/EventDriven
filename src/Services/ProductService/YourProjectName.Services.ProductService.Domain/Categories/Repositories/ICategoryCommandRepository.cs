using CSharpEssentials;
using YourProjectName.Services.ProductService.Domain.Products.Fields;

namespace YourProjectName.Services.ProductService.Domain.Categories.Repositories;
public interface ICategoryCommandRepository
{
    Task<Result> DeleteProductsByCategoryIdAsync(CategoryId categoryId, CancellationToken cancellationToken = default);
}
