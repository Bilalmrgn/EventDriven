using YourProjectName.BuildingBlocks.Application.Abstractions.Contracts;

namespace YourProjectName.Services.ProductService.Application.Products.v1.Commands.Delete;
public sealed record ProductDeleteCommand(Guid ProductId) : ICommand;
