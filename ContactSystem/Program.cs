using ContactSystem.API;
using ContactSystem.Application;
using ContactSystem.Infrastructure;
using ContactSystem.Infrastructure.Data.Seeding;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddApi(builder.Configuration);
builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);

var app = builder.Build();

app.UseApi();
app.UseGlobalExceptionHandling();

using (var serviceScope = app.Services.CreateScope())
{
    var seeder = serviceScope.ServiceProvider.GetRequiredService<IDataSeeder>();
    await seeder.SeedAsync();
}

app.Run();