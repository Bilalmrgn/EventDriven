using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CSharpEssentials;
using YourProjectName.Services.StockService.Domain.StockReadModel;

namespace YourProjectName.Services.StockService.Application.Interfaces;

public interface IStockQueryRepository
{
    Task<Maybe<StockReadModel>> GetByProductIdAsync(Guid productId, CancellationToken cancellationToken = default);

}
