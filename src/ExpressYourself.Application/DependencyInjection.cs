using ExpressYourself.Application.Behaviors;
using ExpressYourself.Application.Caching;
using ExpressYourself.Application.Dtos;
using ExpressYourself.Application.Queries;
using ExpressYourself.Application.Services;
using FluentValidation;
using MediatR;
using Microsoft.Extensions.DependencyInjection;

namespace ExpressYourself.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddSingleton(new CacheOptions());   // μετακομίζει εδώ (Application type)

        services.AddMediatR(cfg =>
        {
            cfg.RegisterServicesFromAssembly(typeof(DependencyInjection).Assembly);
            cfg.AddOpenBehavior(typeof(LoggingBehavior<,>));      // 1ο: logs τα πάντα
            cfg.AddOpenBehavior(typeof(ValidationBehavior<,>));   // 2ο: κόβει bad input
        });

        services.AddValidatorsFromAssembly(typeof(DependencyInjection).Assembly);

        // Closed behavior: caching ΜΟΝΟ only gia LookupIpQuery
        services.AddScoped<IPipelineBehavior<LookupIpQuery, IpInfoDto>, CachingBehavior>();
        services.AddScoped<IIpBatchRefresher , IpBatchRefresher>(); 


        return services;
    }
}