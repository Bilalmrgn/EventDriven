using CSharpEssentials;
using YourProjectName.BuildingBlocks.Application.Abstractions.Contracts;
using YourProjectName.Services.ProductService.Application.Products.v1.Models;
using YourProjectName.Services.ProductService.Domain.Products;
using YourProjectName.Services.ProductService.Domain.Products.Fields;
using YourProjectName.Services.ProductService.Domain.Products.ReadModels;
using YourProjectName.Services.ProductService.Domain.Products.Repositories;

namespace YourProjectName.Services.ProductService.Application.Products.v1.Queries.Get;

internal sealed class GetProductQueryHandler(
    IProductQueryRepository productQueryRepository) : ICachedQueryHandler<GetProductQuery, ProductViewModel>
{
    public async Task<Result<ProductViewModel>> Handle(GetProductQuery request, CancellationToken cancellationToken)
    {
        var productId = ProductId.From(request.ProductId);
        Maybe<ProductReadModel> product = await productQueryRepository.GetProductByIdAsync(productId, cancellationToken);

        return product.Match<Result<ProductViewModel>>(
            value => ProductViewModel.Create(value),
            () => ProductErrors.ProductDoesNotExistError(productId));
    }
}
