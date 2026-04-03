using Refit;

namespace YourProjectName.Services.ProductService.Persistence.Categories.HttpServices;
public interface IHttpCategoryService
{
    [Get("/v1/exist/{categoryId}")]
    Task<bool> ExistAsync(Guid categoryId, CancellationToken cancellationToken = default);
}
