using ContactSystem.Application.Mapping;
using ContactSystem.Application.Services;
using ContactSystem.Application.Services.Interfaces;
using Microsoft.Extensions.DependencyInjection;

namespace ContactSystem.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<IContactsService, ContactsService>();
        services.AddScoped<IOfficesService, OfficesService>();

        services.AddAutoMapper(cfg => { }, typeof(DependencyInjection).Assembly);
        return services;
    }
}