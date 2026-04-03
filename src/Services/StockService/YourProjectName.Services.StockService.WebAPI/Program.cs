using YourProjectName.BuildingBlocks.Database.Migrator;
using YourProjectName.Services.StockService.Persistence.Context;
using YourProjectName.Services.Info;
using YourProjectName.Services.StockService.WebAPI.ServiceRegistrations;

WebApplicationBuilder builder = WebApplication.CreateBuilder(args);

builder.Services.AddServiceRegistrations(builder.Environment, builder.Configuration);
builder.AddSeqEndpoint(ServiceKeys.Seq);

WebApplication app = builder.Build();

if (app.Environment.IsDevelopment())
    await app.MigrateAsync<ApplicationWriteDbContext>();

app.UseServices();

await app.RunAsync();
