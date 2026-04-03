using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using MediatR; 
using YourProjectName.BuildingBlocks.Application.Abstractions.Contracts;
using YourProjectName.Services.StockService.Application.Interfaces;
using YourProjectName.Services.StockService.Application.Stocks.v1.Commands.DecreaseStock;
using MassTransit;
using CSharpEssentials;
using YourProjectName.Services.StockService.Domain.StockReadModel;
using YourProjectName.BuildingBlocks.Contracts.Shared;

namespace YourProjectName.Services.StockService.Application.Categories.v1.Command.DecreaseStock;

internal sealed class DecreaseStockCommandHandler(IStockCommandRepository commandRepository, IStockQueryRepository queryRepository, IPublishEndpoint publishEndpoint) : ICommandHandler<DecreaseStockCommand>
{
    public async Task<Result> Handle(DecreaseStockCommand request, CancellationToken cancellationToken)
    {
        Result result = await commandRepository.DecreaseStockAsync(request.ProductId, request.Amount, cancellationToken);

        if (result.IsFailure)
        {
            return result;
        }

        //güncel stoğu okuyorusz
        Maybe<StockReadModel> stock = await queryRepository.GetByProductIdAsync(request.ProductId, cancellationToken);

        if (stock.HasNoValue)
        {
            return Result.Failure(Error.NotFound("Stok bulunamadı", "DecreaseStockCommandHandler.cs"));
        }

        //eğer stok 5 ten küçükse bir event yayınlıczzz
        if (stock.Value.Quantity < 5)
        {
            //event yayınla
            await publishEndpoint.Publish(new LowStockIntegrationEvent
            {
                ProductId = stock.Value.ProductId
            }, cancellationToken);
        }
        return Result.Success();
    }
}
