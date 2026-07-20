using ExpressYourself.Infrastructure.Ip2c;
using Xunit;

namespace ExpressYourself.Api.IntegrationTests;

public class Ip2cRealServiceTests
{
    [ExternalFact]                                    
    public async Task RealIp2c_KnownIp_ReturnsTwoLetterCountry()
    {
        using var http = new HttpClient { BaseAddress = new Uri("https://ip2c.org/") };
        var gateway = new Ip2cLookup(http);

        var dto = await gateway.LookupAsync("8.8.8.8");

        Assert.False(string.IsNullOrWhiteSpace(dto.TwoLetterCode));
        Assert.Equal(2, dto.TwoLetterCode!.Length);
    }
}