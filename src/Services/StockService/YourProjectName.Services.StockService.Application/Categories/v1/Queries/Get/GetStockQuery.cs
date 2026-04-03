using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using YourProjectName.BuildingBlocks.Application.Abstractions.Contracts;

namespace YourProjectName.Services.StockService.Application.Categories.v1.Queries.Get;
public sealed class GetStockQuery : IQuery<GetStockQueryResponse>
{
    public Guid ProductId { get; set; }
}
