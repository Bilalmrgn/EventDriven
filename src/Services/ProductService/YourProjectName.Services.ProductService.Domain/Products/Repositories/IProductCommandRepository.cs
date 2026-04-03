using CSharpEssentials;
using YourProjectName.Services.ProductService.Domain.Products.Fields;
using YourProjectName.Services.ProductService.Domain.Products.Parameters;

namespace YourProjectName.Services.ProductService.Domain.Products.Repositories;
public interface IProductCommandRepository
{
    Task<Result<ProductId>> CreateProductAsync(ProductCreateParameters parameters, CancellationToken cancellationToken = default);
    Task<Result<ProductId>> CreateProductAsync(ProductCreateParameters parameters, IRuleBase<ProductCreateParameters> rule, CancellationToken cancellationToken = default);
    Task<Result> DeleteProductAsync(ProductId productId, CancellationToken cancellationToken = default);
}
