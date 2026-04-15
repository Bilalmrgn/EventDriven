using Carter;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using YourProjectName.Services.StockService.Application.Categories.v1.Command.IncreaseStock;

namespace YourProjectName.Services.StockService.WebAPI.Endpoints;

public sealed class IncreaseStockEndpoint : CarterModule
{
    public sealed record IncreaseStockRequest(Guid ProductId, int Amount)
    {
        public IncreaseStockCommand ToCommand() => new(ProductId, Amount);
    }

    public override void AddRoutes(IEndpointRouteBuilder app)
    {
        var group = app
            .CreateVersionedGroup("stock")
            .RequireAuthorization();

        group.MapPost("increase", IncreaseStock)
            .Produces(StatusCodes.Status200OK)
            .ProducesProblem()
            .WithName(nameof(IncreaseStock));
    }

    private static Task<IResult> IncreaseStock(
        [FromBody] IncreaseStockRequest request,
        ISender sender,
        CancellationToken cancellationToken)
        =>
        sender.Send(request.ToCommand(), cancellationToken)
              .Match(
                  _ => Results.Ok(),
                  errors => errors.ToProblemResult(),
                  cancellationToken);
}
