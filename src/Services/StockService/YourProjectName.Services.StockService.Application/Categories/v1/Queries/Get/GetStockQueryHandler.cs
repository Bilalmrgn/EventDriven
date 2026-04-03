using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CSharpEssentials;
using YourProjectName.BuildingBlocks.Application.Abstractions.Contracts;
using YourProjectName.Services.StockService.Application.Interfaces;
using YourProjectName.Services.StockService.Domain.StockReadModel;
namespace YourProjectName.Services.StockService.Application.Categories.v1.Queries.Get;
internal sealed class GetStockQueryHandler(IStockQueryRepository repository) : IQueryHandler<GetStockQuery, GetStockQueryResponse>
{
    public async Task<Result<GetStockQueryResponse>> Handle(GetStockQuery request, CancellationToken cancellationToken)
    {
        Maybe<StockReadModel> stock = await repository.GetByProductIdAsync(request.ProductId, cancellationToken);

        if(stock.HasValue)
        {
            return Result.Failure<GetStockQueryResponse>(Error.NotFound("stok bulunamadı", "stok bulunamadı (GetStockQueryHandler.cs)"));
        }

        var response = new GetStockQueryResponse
        {
            ProductId = stock.Value.ProductId,
            Quantity = stock.Value.Quantity
        };

        return response;
    }
}
