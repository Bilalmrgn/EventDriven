using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace YourProjectName.Services.StockService.Application.Categories.v1.Queries.Get;
internal class GetStockQueryResponse
{
    public Guid ProductId { get; set; }
    public int Quantity { get; set; }
}
