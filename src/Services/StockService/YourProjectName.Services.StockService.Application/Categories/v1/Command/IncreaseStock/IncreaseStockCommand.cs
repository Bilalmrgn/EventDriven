using YourProjectName.BuildingBlocks.Application.Abstractions.Contracts;

namespace YourProjectName.Services.StockService.Application.Categories.v1.Command.IncreaseStock;
public sealed record IncreaseStockCommand(Guid ProductId, int Amount) : ICommand;
