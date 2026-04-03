using YourProjectName.BuildingBlocks.Application.Abstractions.Contracts;

namespace YourProjectName.Services.CategoryService.Application.Categories.v1.Queries.Exist;
public sealed record CategoryExistQuery(Guid CategoryId) : IQuery<bool>;
