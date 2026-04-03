using CSharpEssentials.Interfaces;
using YourProjectName.Services.ProductService.Domain.Products.Fields;

namespace YourProjectName.Services.ProductService.Domain.Products.Events;

public sealed record ProductDeletedDomainEvent(ProductId Id) : IDomainEvent;


