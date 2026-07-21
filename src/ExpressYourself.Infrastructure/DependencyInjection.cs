using ExpressYourself.Application.Abstractions;
using ExpressYourself.Application.Services;
using ExpressYourself.Infrastructure.Caching;
using ExpressYourself.Infrastructure.Ip2c;
using ExpressYourself.Infrastructure.Lookup;
using ExpressYourself.Infrastructure.Peristence;
using ExpressYourself.Application.Dtos;
using ExpressYourself.Application.Ips;
using ExpressYourself.Infrastructure.Caching;
using ExpressYourself.Infrastructure.Ip2c;
using ExpressYourself.Infrastructure.Persistence;
using ExpressYourself.Infrastructure.Persistence.Commands;
using MediatR;
using Microsoft.Extensions.DependencyInjection;

namespace ExpressYourself.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services)
    {
        services.AddMemoryCache();
        services.AddSingleton(new CacheOptions());
        services.AddSingleton<ICacheStore, MemoryCacheStore>();

        services.AddHttpClient<IIpSource, Ip2cLookup>(c =>
        {
            c.BaseAddress = new Uri("https://ip2c.org/");
            c.Timeout = TimeSpan.FromSeconds(5);
        });
        services.AddScoped<IIpRepository, IpRepository>();
        services.AddScoped<IIpRepository, ReportService>();
        // Registration order IS the policy. Inner → outer. 
        services.AddScoped<IIpLookup>(sp => sp.GetRequiredService<IIpSource>());
        // services.Decorate<IIpLookup, DatabaseLookup>();   // ← the ONE line to add when the DB lands
        services.Decorate<IIpLookup, CacheLookup>();

        services.AddScoped<IIpAddressReader, IpAddressReader>();
        services.AddScoped<IIpAdressPersistence, IpAdressPersistence>();   // raw (χωρίς caching decorator)

        services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(typeof(LookupIpQuery).Assembly));
        services.AddScoped<IPipelineBehavior<LookupIpQuery, IpInfoDto>, CachingBehavior>();

        return services;
    }
}