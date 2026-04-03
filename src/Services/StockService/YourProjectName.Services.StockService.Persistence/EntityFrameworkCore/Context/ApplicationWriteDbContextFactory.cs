using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using YourProjectName.Services.StockService.Persistence.Context;

namespace YourProjectName.Services.StockService.Persistence.EntityFrameworkCore.Context;

public class ApplicationWriteDbContextFactory : IDesignTimeDbContextFactory<ApplicationWriteDbContext>
{
    public ApplicationWriteDbContext CreateDbContext(string[] args)
    {
        var optionsBuilder = new DbContextOptionsBuilder<ApplicationWriteDbContext>();
        
        // Bu sadece tasarım anında (migration oluştururken) kullanılır.
        // Npgsql paketinin yüklü olduğundan ve UseNpgsql metodunun görünür olduğundan emin olun.
        optionsBuilder.UseNpgsql("Host=localhost;Database=dummy;Username=postgres;Password=postgres", 
            x => x.MigrationsAssembly("YourProjectName.Services.StockService.Persistence"));

        return new ApplicationWriteDbContext(optionsBuilder.Options);
    }


}

