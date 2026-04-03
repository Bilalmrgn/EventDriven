using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using YourProjectName.BuildingBlocks.Application.DependencyInjections;

namespace YourProjectName.Services.StockService.Application.ServiceRegistrations;
public static class DependencyInjection
{
    public static IServiceCollection AddApplicationServices(
        this IServiceCollection services)
    {
        return services
            .AddDateTimeProvider()
            .AddMediatR(configure =>
            {
                configure.RegisterServicesFromAssembly(ApplicationAssemblyReference.Assembly);
                configure.AddDefaultBehaviors();
            })
            .AddValidatorsFromAssembly(ApplicationAssemblyReference.Assembly, includeInternalTypes: true);
    }
}
