using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CSharpEssentials;
using MassTransit;
using YourProjectName.BuildingBlocks.Application.Abstractions.Contracts;
using YourProjectName.BuildingBlocks.Contracts.Shared;
using YourProjectName.Services.StockService.Domain.StockReadModel;
using YourProjectName.Services.StockService.Domain.StockWriteModel;
using YourProjectName.Services.StockService.Application.Interfaces;

namespace YourProjectName.Services.StockService.Application.Categories.v1.Command.IncreaseStock;
internal sealed class IncreaseStockCommandHandler(IStockCommandRepository stockCommandRepository, IStockQueryRepository stockQueryRepository, IPublishEndpoint publishEndpoint) : ICommandHandler<IncreaseStockCommand>
{
    public async Task<Result> Handle(IncreaseStockCommand request, CancellationToken cancellationToken)
    {
        //stok arttır
        Result result = await stockCommandRepository.IncreaseStockAsync(request.ProductId, request.Amount, cancellationToken);

        if (result.IsFailure)
        {
            return result;
        }

        Maybe<StockReadModel> stock = await stockQueryRepository.GetByProductIdAsync(request.ProductId, cancellationToken);
        if (stock.HasNoValue)
        {
            return Result.Failure(
                Error.NotFound("Stock.NotFound", "Stock not found"));
        }
        StockReadModel stockValue = stock.Value;

        //eğer 5 in üstündeyse islow kısmını false yapacz
        if (stockValue.Quantity >= 5)
        {
            //event yayınlıcaz
            await publishEndpoint.Publish(new StockRecoveredIntegrationEvent
            {
                ProductId = request.ProductId
            }, cancellationToken);
        }

        return Result.Success();
    }
}
