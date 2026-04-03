using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CSharpEssentials;
using Microsoft.EntityFrameworkCore;
using YourProjectName.Services.StockService.Persistence.Context;
using YourProjectName.Services.StockService.Domain.StockWriteModel;
using YourProjectName.Services.StockService.Application.Interfaces;

namespace YourProjectName.Services.StockService.Persistence.EntityFrameworkCore.Repositories.Stock;
internal sealed class EfStockCommandRepository(ApplicationWriteDbContext context) : IStockCommandRepository
{
    public async Task<Result> CreateStockAsync(Guid productId, CancellationToken cancellationToken)
    {
        var stock = new StockWriteModel(productId);
        
        await context.Stocks.AddAsync(stock, cancellationToken);
        await context.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }

    public async Task<Result> DecreaseStockAsync(Guid productId, int amount, CancellationToken cancellationToken)
    {
        StockWriteModel stock = await context.Stocks.Where(x => x.ProductId == productId).FirstOrDefaultAsync(cancellationToken);

        if (stock is null)
        {
            return Result.Failure(Error.NotFound(
                code: "Stock.NotFound",
                description: "Stock not found. (EfStockCommandRepository.cs)"));
        }

        stock.Decrease(amount);

        await context.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }

    public async Task<Result> IncreaseStockAsync(Guid productId, int amount, CancellationToken cancellationToken)
    {
        StockWriteModel stock = await context.Stocks.Where(x => x.ProductId == productId).FirstOrDefaultAsync(cancellationToken);

        if (stock is null)
        {
            return Result.Failure(Error.NotFound(
                code: "Stock.NotFound",
                description: "Stock not found. (EfStockCommandRepository.cs)"));
        }

        stock.Increase(amount);

        await context.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}
