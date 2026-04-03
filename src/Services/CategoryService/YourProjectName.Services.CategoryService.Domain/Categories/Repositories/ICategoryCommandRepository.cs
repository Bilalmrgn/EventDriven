using CSharpEssentials;
using YourProjectName.Services.CategoryService.Domain.Categories.Fields;
using YourProjectName.Services.CategoryService.Domain.Categories.Parameters;

namespace YourProjectName.Services.CategoryService.Domain.Categories.Repositories;
public interface ICategoryCommandRepository
{
    Task<Result<CategoryId>> CreateCategoryAsync(CategoryCreateParameters parameters, CancellationToken cancellationToken = default);
    Task<Result> DeleteCategoryAsync(CategoryId categoryId, CancellationToken cancellationToken = default);
}
