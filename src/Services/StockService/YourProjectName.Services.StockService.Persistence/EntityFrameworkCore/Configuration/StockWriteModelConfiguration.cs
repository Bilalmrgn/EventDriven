using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using YourProjectName.Services.StockService.Domain.StockWriteModel;

namespace YourProjectName.Services.StockService.Persistence.EntityFrameworkCore.Configuration;
public class StockWriteModelConfiguration : IEntityTypeConfiguration<StockWriteModel>
{
    public void Configure(EntityTypeBuilder<StockWriteModel> builder)
    {
        builder.HasKey(x => x.ProductId);

        
        builder.Property(x => x.ProductId)
               .IsRequired();

        
        builder.Property(x => x.Quantity)
               .IsRequired();

        builder.HasIndex(x => x.ProductId)
               .IsUnique();
    }
}
