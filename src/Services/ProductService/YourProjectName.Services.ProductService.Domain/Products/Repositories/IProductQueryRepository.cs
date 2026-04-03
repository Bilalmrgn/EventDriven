using CSharpEssentials;
using YourProjectName.Services.ProductService.Domain.Products.Fields;
using YourProjectName.Services.ProductService.Domain.Products.ReadModels;

namespace YourProjectName.Services.ProductService.Domain.Products.Repositories;
public interface IProductQueryRepository
{
    Task<Maybe<ProductReadModel>> GetProductByIdAsync(ProductId productId, CancellationToken cancellationToken = default);
    Task<ProductReadModel[]> GetProductsByCategoryId(CategoryId categoryId, CancellationToken cancellationToken = default);
}
