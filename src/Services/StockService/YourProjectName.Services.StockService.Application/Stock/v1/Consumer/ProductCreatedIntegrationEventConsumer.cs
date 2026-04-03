using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using MassTransit;
using YourProjectName.BuildingBlocks.Contracts.Shared;
using YourProjectName.Services.StockService.Application.Interfaces;

namespace YourProjectName.Services.StockService.Application.Stock.v1.Consumer;
public sealed class ProductCreatedIntegrationEventConsumer(IStockCommandRepository repository) : IConsumer<ProductCreatedIntegrationEvent>
{
    public async Task Consume(ConsumeContext<ProductCreatedIntegrationEvent> context)
    {
        ProductCreatedIntegrationEvent message = context.Message;

        //product oluşturulunca stok oluşturck
        await repository.CreateStockAsync(message.ProductId, context.CancellationToken);
    }
}
