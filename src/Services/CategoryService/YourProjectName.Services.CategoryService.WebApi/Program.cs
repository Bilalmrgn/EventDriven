using YourProjectName.BuildingBlocks.Database.Migrator;
using YourProjectName.Services.CategoryService.Persistence.EntityFrameworkCore.Contexts;
using YourProjectName.Services.CategoryService.WebApi.ServiceRegistrations;
using YourProjectName.Services.Info;

WebApplicationBuilder builder = WebApplication.CreateBuilder(args);

builder.Services.AddServiceRegistrations(builder.Environment, builder.Configuration);
builder.AddSeqEndpoint(ServiceKeys.Seq);

WebApplication app = builder.Build();

if (app.Environment.IsDevelopment())
    await app.MigrateAsync<ApplicationWriteDbContext>();

app.UseServices();

await app.RunAsync();
