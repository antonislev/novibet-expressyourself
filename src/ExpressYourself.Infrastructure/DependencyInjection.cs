using ExpressYourself.Application.Abstractions;
using ExpressYourself.Application.Queries;
using ExpressYourself.Infrastructure.Caching;
using ExpressYourself.Infrastructure.Ip2c;
using ExpressYourself.Infrastructure.Persistence;
using ExpressYourself.Infrastructure.Persistence.Commands;
using ExpressYourself.Infrastructure.Persistence.Queries;
using Microsoft.Extensions.DependencyInjection;

namespace ExpressYourself.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services)
    {
        services.AddMemoryCache();
        services.AddSingleton<ICacheStore, MemoryCacheStore>();
        services.AddScoped<IIpReportRepository, IpReportReader>();   // keep — ReportController needs it
        services.AddHttpClient<IIpSource, Ip2cLookup>(c =>
        {
            c.BaseAddress = new Uri("https://ip2c.org/");
            c.Timeout = TimeSpan.FromSeconds(5);
        });

        services.AddScoped<IIpAddressReader, IpAddressReader>();
        services.AddScoped<IIpAdressPersistence, IpAdressPersistence>();
        services.AddScoped<ICountryAddStore, DbCountryAddStore>();
        services.AddScoped<ICountryFinder, DbCountryFinder>();

        return services;
    
    }
}