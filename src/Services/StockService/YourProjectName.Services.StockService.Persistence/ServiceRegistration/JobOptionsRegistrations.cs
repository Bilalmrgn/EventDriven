using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Extensions.DependencyInjection;
using YourProjectName.Services.StockService.Persistence.Jobs.PeriodicMessagePublisher;

namespace YourProjectName.Services.StockService.Persistence.ServiceRegistration;
public static class JobOptionsRegistrations
{
    public static IServiceCollection ConfigureJobOptions(
        this IServiceCollection services
    )
    {
        services.ConfigureOptions<PeriodicMessagePublisherJobSetup>();
        return services;
    }
}
