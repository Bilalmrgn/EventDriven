using MediatR;
using YourProjectName.BuildingBlocks.Caching.Base;
using YourProjectName.BuildingBlocks.MessageBrokers.Base;
using YourProjectName.IntegrationEvents.Categories;
using YourProjectName.Services.CategoryService.Domain.Categories.Events;
using Microsoft.Extensions.Logging;

namespace YourProjectName.Services.CategoryService.Application.Categories.v1.DomainEventHandlers;

internal sealed class CategoryDeletedDomainEventHandler(
    ILogger<CategoryDeletedDomainEvent> logger,
    IEventBus eventBus,
    ICacheService cacheService) : INotificationHandler<CategoryDeletedDomainEvent>
{
    public async Task Handle(CategoryDeletedDomainEvent notification, CancellationToken cancellationToken)
    {
        logger.LogInformation("CategoryDeletedDomainEvent handled");
        string CategoryIdCache = $"category:{notification.Id}";
        cacheService.Remove(CategoryIdCache);
        await eventBus.PublishAsync(new CategoryDeletedIntegrationEvent(notification.Id.Value), isTransactional: false, cancellationToken);
    }
}
