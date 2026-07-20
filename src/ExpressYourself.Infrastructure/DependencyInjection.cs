using ExpressYourself.Application.Abstractions;
using ExpressYourself.Infrastructure.Caching;
using ExpressYourself.Infrastructure.Ip2c;
using ExpressYourself.Infrastructure.Lookup;
using ExpressYourself.Infrastructure.Persistence;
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

        services.AddScoped<IpAdressPersistence>(); // inner, concrete
        services.AddScoped<IIpAdressPersistence>(sp =>
            new CachingIpAddressPersistence(
                sp.GetRequiredService<ICacheStore>(),
                sp.GetRequiredService<IpAdressPersistence>()));
        // Registration order IS the policy. Inner → outer. 
        services.AddScoped<IIpLookup>(sp => sp.GetRequiredService<IIpSource>());
        // services.Decorate<IIpLookup, DatabaseLookup>();   // ← the ONE line to add when the DB lands
        services.Decorate<IIpLookup, CacheLookup>();

        return services;
    }
}