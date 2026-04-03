using YourProjectName.BuildingBlocks.Application.Abstractions.Contracts;
using YourProjectName.Services.ProductService.Domain.Products.Fields;
using YourProjectName.Services.ProductService.Domain.Products.Parameters;

namespace YourProjectName.Services.ProductService.Application.Products.v1.Commands.Create;

public sealed record ProductCreateCommand(
    string? Name,
    string? Description,
    decimal Price,
    Currency Currency,
    Guid Category) : ICommand<ProductId>
{
    public ProductCreateParameters ToParameters() =>
        new(Name, Description, Price, Currency, CategoryId.From(Category));
}
