using CSharpEssentials;
using MassTransit;
using YourProjectName.BuildingBlocks.Application.Abstractions.Contracts;
using YourProjectName.BuildingBlocks.Contracts.Shared;
using YourProjectName.Services.ProductService.Domain.Categories.Rules.Exist;
using YourProjectName.Services.ProductService.Domain.Categories.Services;
using YourProjectName.Services.ProductService.Domain.Products.Fields;
using YourProjectName.Services.ProductService.Domain.Products.Parameters;
using YourProjectName.Services.ProductService.Domain.Products.Repositories;

namespace YourProjectName.Services.ProductService.Application.Products.v1.Commands.Create;

internal sealed class ProductCreateCommandHandler(
    IProductCommandRepository repository,
    ICategoryService categoryService,IPublishEndpoint publishEndpoint) : ICommandHandler<ProductCreateCommand, ProductId>
{
    public async Task<Result<ProductId>> Handle(ProductCreateCommand request, CancellationToken cancellationToken)
    {
        var rule = new CategoryExistRule(categoryService);
           
        ProductCreateParameters parameters = request.ToParameters();

        Result<ProductId> result = await repository.CreateProductAsync(parameters,rule, cancellationToken);

        if (result.IsFailure)
        {
             return result;
        }

        await publishEndpoint.Publish(new ProductCreatedIntegrationEvent
        {
            ProductId = result.Value.Value
        }, cancellationToken);

        return result;
        
        
    }
}
