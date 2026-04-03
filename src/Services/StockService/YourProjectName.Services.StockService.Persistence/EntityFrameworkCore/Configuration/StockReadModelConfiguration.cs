using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using YourProjectName.Services.StockService.Domain.StockReadModel;

namespace YourProjectName.Services.StockService.Persistence.EntityFrameworkCore.Configuration;
public sealed class StockReadModelConfiguration
    : IEntityTypeConfiguration<StockReadModel>
{
    public void Configure(EntityTypeBuilder<StockReadModel> builder)
    {
        builder.HasKey(x => x.ProductId);

        builder.Property(x => x.Quantity)
               .IsRequired();
    }
}
