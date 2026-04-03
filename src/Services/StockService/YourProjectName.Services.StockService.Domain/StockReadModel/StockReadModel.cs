using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace YourProjectName.Services.StockService.Domain.StockReadModel;

public class StockReadModel
{
    public Guid ProductId { get; set; }
    public int Quantity { get; set; }
}
