using System.Reflection;
using Carter;
using CSharpEssentials.AspNetCore;
using CSharpEssentials.RequestResponseLogging;
using Microsoft.Net.Http.Headers;
using YourProjectName.BuildingBlocks.Application.Shared.Constants;
using YourProjectName.BuildingBlocks.Presentation.Cors;
using YourProjectName.BuildingBlocks.Presentation.HealthChecks;
using YourProjectName.Services.Info;
using YourProjectName.Services.StockService.Application.ServiceRegistrations;
using YourProjectName.Services.StockService.Persistence.ServiceRegistrations;
using YourProjectName.BuildingBlocks.Presentation.SessionContexts;
using YourProjectName.BuildingBlocks.Presentation.Authentication;
using CSharpEssentials;
namespace YourProjectName.Services.StockService.WebAPI.ServiceRegistrations;

internal static class DependencyInjection
{
    internal static IServiceCollection AddServiceRegistrations(
        this IServiceCollection services,
        IHostEnvironment hostEnvironment,
        IConfiguration configuration)
    {
        //services.AddControllers();
        //services.AddRouting();
        services.AddCarter();
        services.AddHealthChecks();

        return services
            .AddAllAcceptCors()
            .AddHttpContextAccessor()
            .AddApplicationServices()
            .AddPersistenceServices(hostEnvironment, configuration)
            .AddSessionContext()
            .ConfigureHttpClients()
            .AddExceptionHandler<GlobalExceptionHandler>()
            .ConfigureModelValidatorResponse()
            .ConfigureSystemTextJson()
            .AddEnhancedProblemDetails()
            .AddAndConfigureApiVersioning()
            .AddSwagger<DefaultConfigureSwaggerOptions>(SecuritySchemes.JwtBearerTokenSecurity, Assembly.GetExecutingAssembly())
            .AddKeycloakJwtBearer(keycloakServiceId: ServiceKeys.Keycloak, realm: "products")
            .ConfigureTelemetries(hostEnvironment);
    }

    internal static WebApplication UseServices(
        this WebApplication app)
    {
        app.UseVersionableSwagger();
        app.AddRequestResponseLogging(opt =>
        {
            opt.IgnorePaths("/health");
            var loggingOptions = LoggingOptions.CreateAllFields();
            loggingOptions.HeaderKeys.Add(HeaderNames.AcceptLanguage);
            loggingOptions.HeaderKeys.Add(CustomHeaderNames.TenantId);
            opt.UseLogger(app.Services.GetRequiredService<ILoggerFactory>(), loggingOptions);
        });
        app.UseExceptionHandler();
        app.UseStatusCodePages();
        app.UseCors("all");
        //app.UseRouting();
        //app.MapControllers();
        app.MapCarter();
        app.UseAuthentication();
        app.UseAuthorization();
        app.UseDefaultHealthChecks();

        return app;
    }
}


