using CSharpEssentials;
using MassTransit;
using YourProjectName.IntegrationEvents.Categories;
using YourProjectName.Services.ProductService.Domain.Categories.Repositories;
using YourProjectName.Services.ProductService.Domain.Products.Fields;
using Microsoft.Extensions.Logging;

namespace YourProjectName.Services.ProductService.Persistence.Categories.IntegrationEventHandlers;

public sealed class CategoryDeletedIntegrationEventHandler(
    ICategoryCommandRepository categoryCommandRepository,
    ILogger<CategoryDeletedIntegrationEventHandler> logger) : IConsumer<CategoryDeletedIntegrationEvent>
{
    public async Task Consume(ConsumeContext<CategoryDeletedIntegrationEvent> context)
    {
        Guid categoryId = context.Message.CategoryId;
        Result result = await categoryCommandRepository.DeleteProductsByCategoryIdAsync(CategoryId.From(categoryId), context.CancellationToken);
        logger.LogInformation("Category with id {CategoryId} has been deleted. Result: {Result}", categoryId, result);
    }
}
