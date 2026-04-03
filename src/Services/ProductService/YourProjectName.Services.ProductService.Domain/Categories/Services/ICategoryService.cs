using CSharpEssentials;
using YourProjectName.Services.ProductService.Domain.Products.Fields;

namespace YourProjectName.Services.ProductService.Domain.Categories.Services;
public interface ICategoryService
{
    Task<Result<bool>> CategoryExistsAsync(CategoryId categoryId, CancellationToken cancellationToken = default);
}
