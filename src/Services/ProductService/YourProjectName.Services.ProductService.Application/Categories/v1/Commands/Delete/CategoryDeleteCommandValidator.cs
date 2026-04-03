using FluentValidation;

namespace YourProjectName.Services.ProductService.Application.Categories.v1.Commands.Delete;

internal sealed class CategoryDeleteCommandValidator : AbstractValidator<CategoryDeleteCommand>
{
    public CategoryDeleteCommandValidator() => RuleFor(x => x.CategoryId).NotEmpty();
}
