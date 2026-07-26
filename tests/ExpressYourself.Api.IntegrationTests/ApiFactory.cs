using ExpressYourself.Application.Abstractions;
using ExpressYourself.Infrastructure.Context;
using ExpressYourself.Infrastructure.Ip2c;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;                 // ← ConfigureTestServices
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;  // ← IDbContextOptionsConfiguration<>
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Hosting;

namespace ExpressYourself.Api.IntegrationTests;

public sealed class ApiFactory : WebApplicationFactory<Program>
{
    private readonly string _dbName = $"tests-{Guid.NewGuid()}";
    public Ip2cStubHandler Ip2c { get; } = new();

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.ConfigureTestServices(services =>
        {
            services.RemoveAll<DbContextOptions<ExpressYourselfDbContext>>();
            services.RemoveAll<IDbContextOptionsConfiguration<ExpressYourselfDbContext>>();

            services.AddDbContext<ExpressYourselfDbContext>(o => o.UseInMemoryDatabase(_dbName));

            services.AddHttpClient<IIpSource, Ip2cLookup>(c => c.BaseAddress = new Uri("https://ip2c.org/"))
                    .ConfigurePrimaryHttpMessageHandler(() => Ip2c);

            //αφαίρεσε το Quartz
            services.RemoveAll(typeof(IHostedService));
        });
    }
}