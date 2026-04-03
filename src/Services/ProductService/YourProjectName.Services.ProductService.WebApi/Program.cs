using YourProjectName.BuildingBlocks.Database.Migrator;
using YourProjectName.Services.Info;
using YourProjectName.Services.ProductService.Persistence.EntityFrameworkCore.Contexts;
using YourProjectName.Services.ProductService.WebApi.ServiceRegistrations;

WebApplicationBuilder builder = WebApplication.CreateBuilder(args);

builder.Services.AddServiceRegistrations(builder.Environment, builder.Configuration);
builder.AddSeqEndpoint(ServiceKeys.Seq);

WebApplication app = builder.Build();

if (app.Environment.IsDevelopment())
    await app.MigrateAsync<ApplicationWriteDbContext>();

app.UseServices();

await app.RunAsync();
