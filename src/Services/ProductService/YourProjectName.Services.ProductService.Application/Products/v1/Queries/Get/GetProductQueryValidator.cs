using FluentValidation;

namespace YourProjectName.Services.ProductService.Application.Products.v1.Queries.Get;

internal sealed class GetProductQueryValidator : AbstractValidator<GetProductQuery>
{
    public GetProductQueryValidator() => RuleFor(x => x.ProductId).NotEmpty();
}
