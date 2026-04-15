using Carter;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using YourProjectName.Services.StockService.Application.Stocks.v1.Commands.DecreaseStock;

namespace YourProjectName.Services.StockService.WebAPI.Endpoints;

public sealed class DecreaseStockEndpoint : CarterModule
{
    public sealed record DecreaseStockRequest(Guid ProductId, int Amount)
    {
        public DecreaseStockCommand ToCommand() => new(ProductId, Amount);
    }

    public override void AddRoutes(IEndpointRouteBuilder app)
    {
        var group = app
            .CreateVersionedGroup("stock")
            .RequireAuthorization();

        group.MapPost("decrease", DecreaseStock)
            .Produces(StatusCodes.Status200OK)
            .ProducesProblem()
            .WithName(nameof(DecreaseStock));
    }

    private static Task<IResult> DecreaseStock(
        [FromBody] DecreaseStockRequest request,
        ISender sender,
        CancellationToken cancellationToken)
        =>
        sender.Send(request.ToCommand(), cancellationToken)
              .Match(
                  _ => Results.Ok(),
                  errors => errors.ToProblemResult(),
                  cancellationToken);
}
