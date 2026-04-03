using YourProjectName.BuildingBlocks.Application.Abstractions.Contracts;
using YourProjectName.Services.CategoryService.Domain.Categories.Fields;
using YourProjectName.Services.CategoryService.Domain.Categories.Parameters;

namespace YourProjectName.Services.CategoryService.Application.Categories.v1.Commands.Create;

public sealed record CategoryCreateCommand(
    string? Name) : ICommand<CategoryId>
{
    public CategoryCreateParameters ToParameters() =>
        new(Name);
}
