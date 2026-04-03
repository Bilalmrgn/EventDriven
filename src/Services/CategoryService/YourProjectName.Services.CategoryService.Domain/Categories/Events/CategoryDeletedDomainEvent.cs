using CSharpEssentials.Interfaces;
using YourProjectName.Services.CategoryService.Domain.Categories.Fields;

namespace YourProjectName.Services.CategoryService.Domain.Categories.Events;

public sealed record CategoryDeletedDomainEvent(CategoryId Id) : IDomainEvent;


