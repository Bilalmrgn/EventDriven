using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MassTransit;
using YourProjectName.BuildingBlocks.Contracts.Shared;
using YourProjectName.Services.ProductService.Application.Interfaces;

namespace YourProjectName.Services.ProductService.Application.Products.v1.Consumers;
internal sealed class StockRecoveredIntegrationEventConsumer(IProductCommandRepository repository) : IConsumer<StockRecoveredIntegrationEvent>
{
    public async Task Consume(ConsumeContext<StockRecoveredIntegrationEvent> contextMessage)
    {
        //stok arttığında stok servisinden alınan event ın consume edilmesi
        StockRecoveredIntegrationEvent message = contextMessage.Message;

        await repository.SetLowStockAsync(message.ProductId, false, contextMessage.CancellationToken);
    }
}

