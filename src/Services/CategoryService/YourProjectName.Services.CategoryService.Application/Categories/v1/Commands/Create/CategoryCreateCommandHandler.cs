using CSharpEssentials;
using YourProjectName.BuildingBlocks.Application.Abstractions.Contracts;
using YourProjectName.Services.CategoryService.Domain.Categories.Fields;
using YourProjectName.Services.CategoryService.Domain.Categories.Parameters;
using YourProjectName.Services.CategoryService.Domain.Categories.Repositories;
namespace YourProjectName.Services.CategoryService.Application.Categories.v1.Commands.Create;

internal sealed class CategoryCreateCommandHandler(
    ICategoryCommandRepository repository) : ICommandHandler<CategoryCreateCommand, CategoryId>
{
    public Task<Result<CategoryId>> Handle(CategoryCreateCommand request, CancellationToken cancellationToken)
    {
        CategoryCreateParameters parameters = request.ToParameters();
        return repository.CreateCategoryAsync(parameters, cancellationToken);
    }
}
