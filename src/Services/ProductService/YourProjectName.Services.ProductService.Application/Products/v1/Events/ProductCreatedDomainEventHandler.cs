using MediatR;
using YourProjectName.BuildingBlocks.Caching.Base;
using YourProjectName.Services.ProductService.Domain.Products.Events;
using Microsoft.Extensions.Logging;

namespace YourProjectName.Services.ProductService.Application.Products.v1.Events;
internal sealed class ProductCreatedDomainEventHandler(
    ILogger<ProductCreatedDomainEventHandler> logger,
    ICacheService cacheService) : INotificationHandler<ProductCreatedDomainEvent>
{
    private const string Tag = "products";

    public async Task Handle(ProductCreatedDomainEvent notification, CancellationToken cancellationToken)
    {
        logger.LogInformation("ProductCreatedDomainEvent handled");
        await cacheService.InvalidateTagAsync(Tag);
    }
}
