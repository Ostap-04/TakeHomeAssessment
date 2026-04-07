using ContactSystem.Application.Repositories.Interfaces;
using ContactSystem.Infrastructure.Data;
using ContactSystem.Infrastructure.Data.Seeding;
using ContactSystem.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace ContactSystem.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddDbContext<IGraniteDataContext, GraniteDataContext>(options =>
            options.UseInMemoryDatabase("InMemoryDatabase"));

        services.AddScoped<IContactsRepository, ContactsRepository>();
        services.AddScoped<IOfficesRepository, OfficesRepository>();

        services.AddScoped<IDataSeeder, GraniteDataSeeder>();

        return services;
    }
}
