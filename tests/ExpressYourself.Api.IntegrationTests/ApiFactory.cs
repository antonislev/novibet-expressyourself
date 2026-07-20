using ExpressYourself.Application.Abstractions;
using ExpressYourself.Infrastructure.Ip2c;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;

namespace ExpressYourself.Api.IntegrationTests;
//DI WIRING

public sealed class ApiFactory : WebApplicationFactory<Program>
{
    public Ip2cStubHandler Ip2c { get; } = new();

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.ConfigureTestServices(services =>
        {
            services.AddHttpClient<IIpSource, Ip2cLookup>(c => c.BaseAddress = new Uri("https://ip2c.org/"))
                    .ConfigurePrimaryHttpMessageHandler(() => Ip2c);
        });
    }
}