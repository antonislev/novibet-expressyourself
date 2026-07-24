<<<<<<< HEAD
﻿using ExpressYourself.Application.Abstractions;
=======
using ExpressYourself.Application;
using ExpressYourself.Application.Behaviors;
using ExpressYourself.Application.Abstractions;
>>>>>>> main
using ExpressYourself.Application.Queries;
using ExpressYourself.Infrastructure.Caching;
using ExpressYourself.Infrastructure.Ip2c;
using ExpressYourself.Infrastructure.Persistence;
using ExpressYourself.Infrastructure.Persistence.Commands;
using ExpressYourself.Infrastructure.Persistence.Jobs;
using ExpressYourself.Infrastructure.Persistence.Queries;
using Microsoft.Extensions.DependencyInjection;
using ExpressYourself.Application.Dtos;
using MediatR;

namespace ExpressYourself.Infrastructure;

public static class DependencyInjection
{
    
    public static IServiceCollection AddInfrastructure(this IServiceCollection services)
{
        services.AddMemoryCache();
<<<<<<< HEAD
        services.AddSingleton<ICacheStore, MemoryCacheStore>();
        services.AddScoped<IIpReportRepository, IpReportReader>();   // keep — ReportController needs it
=======
        services.AddSingleton<ICacheStore, MemoryCacheStore>(); // anti gia ICacheStore prepei na baloyme ICache

        //added one time the caches for the countries 
        //services.AddSingleton<ICountriesCache, CountriesCache>();

        //the same for the ipaddresses
        //services.AddSingleton<IIpAddressCache, IpAddressCache>();

>>>>>>> main
        services.AddHttpClient<IIpSource, Ip2cLookup>(c =>
        {
            c.BaseAddress = new Uri("https://ip2c.org/");
            c.Timeout = TimeSpan.FromSeconds(5);
        });

        services.AddScoped<IIpBatchUpdate, DbIpBatchUpdate>();
        services.AddScoped<IIpAddressReader, IpAddressReader>();
        services.AddScoped<IIpAdressPersistence, IpAdressPersistence>();
<<<<<<< HEAD
        services.AddScoped<ICountryAddStore, DbCountryAddStore>();
        services.AddScoped<ICountryFinder, DbCountryFinder>();

        return services;
    
=======
        services.AddScoped<ICountryAddStore , DbCountryAddStore>();
        services.AddScoped<ICountryFinder , DbCountryFinder>();
        services.AddScoped<IFetchAllIps, FetchAllIps>(); // raw (χωρίς caching decorator)

        // country stores (refresh job)
        services.AddScoped<ICountryReadStore, DbCountryReadStore>();
        services.AddScoped<ICountryBatchWriteStore, DbCountryBatchWriteStore>();

        services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(typeof(LookupIpQuery).Assembly));
        services.AddScoped<IPipelineBehavior<LookupIpQuery, IpInfoDto>, CachingBehavior>();

    return services;
>>>>>>> main
    }
}