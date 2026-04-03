using YourProjectName.BuildingBlocks.Application.Abstractions.Contracts;
using YourProjectName.Services.CategoryService.Application.Products.v1.Models;

namespace YourProjectName.Services.CategoryService.Application.Categories.v1.Queries.Get;
public sealed record GetCategoryQuery(Guid CategoryId) : ICachedQuery<CategoryViewModel>
{
    public bool BypassCache => false;

    public bool CacheFailures => true;

    public string CacheKey => $"category:{CategoryId}";

    public TimeSpan Expiration => TimeSpan.FromMinutes(10);

    public string[] Tags => [];
}
