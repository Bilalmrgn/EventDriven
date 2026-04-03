using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MassTransit;
using YourProjectName.BuildingBlocks.Contracts.Shared;
using YourProjectName.Services.ProductService.Application.Interfaces;


namespace YourProjectName.Services.ProductService.Application.Products.v1.Consumers;
internal sealed class LowStockIntegrationEventConsumer(IProductCommandRepository repository) : IConsumer<LowStockIntegrationEvent>
{
    //stok azaldığında consume edilecek product servis kısmı
    public async Task Consume(ConsumeContext<LowStockIntegrationEvent> contextMessage)
    {
        LowStockIntegrationEvent message = contextMessage.Message;

        await repository.SetLowStockAsync(message.ProductId,true,contextMessage.CancellationToken);
    }
}

