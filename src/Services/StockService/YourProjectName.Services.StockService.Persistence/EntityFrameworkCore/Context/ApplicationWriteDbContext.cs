using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CSharpEssentials.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.Extensions.DependencyInjection;
using YourProjectName.BuildingBlocks.MessageBrokers.MassTransit.EntityFrameworkCore.Extensions;
using YourProjectName.Services.StockService.Domain.StockWriteModel;

namespace YourProjectName.Services.StockService.Persistence.Context;

public class ApplicationWriteDbContext : DbContext
{
    public ApplicationWriteDbContext(
        DbContextOptions<ApplicationWriteDbContext> options) : base(options)
    {
    }

    public DbSet<StockWriteModel> Stocks => Set<StockWriteModel>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {

        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplySoftDeleteQueryFilter();
        modelBuilder.Entity<StockWriteModel>().HasKey(x => x.StockId);
        
        modelBuilder.AddMassTransitOutboxEntities();
    }

}
