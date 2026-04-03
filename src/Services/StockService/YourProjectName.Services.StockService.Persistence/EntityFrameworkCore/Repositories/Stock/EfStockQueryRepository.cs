using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CSharpEssentials;
using Microsoft.EntityFrameworkCore;
using YourProjectName.Services.StockService.Persistence.Context;
using YourProjectName.Services.StockService.Domain.StockReadModel;
using YourProjectName.Services.StockService.Application.Interfaces;

namespace YourProjectName.Services.StockService.Persistence.EntityFrameworkCore.Repositories.Stock;
internal sealed class EfStockQueryRepository(ApplicationReadDbContext context) : IStockQueryRepository
{
    public async Task<Maybe<StockReadModel>> GetByProductIdAsync(Guid productId,CancellationToken cancellationToken = default)
    {
        //stoğu öğrenmemiz için ürün id'sine ihtiyacımız var. O yüzden productId'ye göre sorgulama yapacağız.
        return await context.StockReadModels.Where(stock => stock.ProductId == productId).FirstOrDefaultAsync(cancellationToken);
    }
}

