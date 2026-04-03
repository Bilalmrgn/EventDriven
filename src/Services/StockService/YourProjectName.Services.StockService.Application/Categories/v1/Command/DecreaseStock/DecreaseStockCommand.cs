using YourProjectName.BuildingBlocks.Application.Abstractions.Contracts;

namespace YourProjectName.Services.StockService.Application.Stocks.v1.Commands.DecreaseStock;

public sealed record DecreaseStockCommand(Guid ProductId, int Amount) : ICommand;
