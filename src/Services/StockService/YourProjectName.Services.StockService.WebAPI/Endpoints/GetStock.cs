using Carter;
using YourProjectName.Services.StockService.Application.Interfaces;

namespace YourProjectName.Services.StockService.WebAPI.Endpoints;

public class GetStock
{
    public sealed class GetStockEndpoint : CarterModule
    {
        public override void AddRoutes(IEndpointRouteBuilder app)
        {
            var group = app
                .CreateVersionedGroup("stock")
                .RequireAuthorization();

            group.MapGet("{productId:guid}", GetStock)
                .Produces<int>()
                .ProducesProblem()
                .WithName(nameof(GetStock));
        }

        private static async Task<IResult> GetStock(
            Guid productId,
            IStockQueryRepository repository,
            CancellationToken cancellationToken)
        {
            var stock = await repository.GetByProductIdAsync(productId, cancellationToken);

            if (stock.HasNoValue)
            {
                return Results.NotFound();
            }

            return Results.Ok(stock.Value.Quantity);
        }
    }
}
