using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace YourProjectName.Services.ProductService.Application.Interfaces;
public interface IProductCommandRepository
{
    Task SetLowStockAsync(Guid productId, bool isLowStock, CancellationToken cancellationToken);
}
