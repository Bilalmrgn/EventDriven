using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CSharpEssentials;

namespace YourProjectName.Services.StockService.Application.Interfaces;
public interface IStockCommandRepository
{
    Task<Result> CreateStockAsync(Guid productId, CancellationToken cancellationToken);
    Task<Result> IncreaseStockAsync(Guid productId, int amount, CancellationToken cancellationToken);
    Task<Result> DecreaseStockAsync(Guid productId, int amount, CancellationToken cancellationToken);

}
