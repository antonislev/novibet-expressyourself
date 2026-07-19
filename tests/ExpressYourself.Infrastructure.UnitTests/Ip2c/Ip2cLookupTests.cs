using System.Net;
using ExpressYourself.Application.Common.Dtos;
using ExpressYourself.Infrastructure.Ip2c;
using ExpressYourself.Infrastructure.Ip2c.Exceptions;
using Xunit;

namespace ExpressYourself.Infrastructure.UnitTests.Ip2c;

public class Ip2cLookupTests
{
    private static Ip2cLookup Gateway(StubHttpMessageHandler handler) =>
        new(new HttpClient(handler) { BaseAddress = new Uri("https://ip2c.org/") });

    [Fact]
    public async Task LookupAsync_Found_ReturnsCountryDto()
    {
        var gateway = Gateway(StubHttpMessageHandler.Returns("1;US;USA;United States"));

        var dto = await gateway.LookupAsync("8.8.8.8");

        Assert.Equal("8.8.8.8", dto.Address);
        Assert.Equal("US", dto.TwoLetterCode);
        Assert.Equal("USA", dto.ThreeLetterCode);
        Assert.Equal("United States", dto.CountryName);
    }

    [Fact]
    public async Task LookupAsync_Unknown_ReturnsDtoWithNullCountry()
    {
        var gateway = Gateway(StubHttpMessageHandler.Returns("2;;;"));

        var dto = await gateway.LookupAsync("10.0.0.1");

        Assert.Equal("10.0.0.1", dto.Address);
        Assert.Null(dto.TwoLetterCode);      
        Assert.Null(dto.ThreeLetterCode);
        Assert.Null(dto.CountryName);
    }

    [Fact]
    public async Task LookupAsync_StatusZero_ThrowsContractException()
    {
        var gateway = Gateway(StubHttpMessageHandler.Returns("0;;;"));

        var ex = await Assert.ThrowsAsync<Ip2cContractException>(
            () => gateway.LookupAsync("1.2.3.4"));
        Assert.Equal("1.2.3.4", ex.Address);
    }

    [Fact]  
    public async Task LookupAsync_TruncatedFound_ThrowsContractException()
    {
        var gateway = Gateway(StubHttpMessageHandler.Returns("1;GR"));

        await Assert.ThrowsAsync<Ip2cContractException>(
            () => gateway.LookupAsync("5.5.5.5"));
    }

    [Fact]  
    public async Task LookupAsync_HttpError_ThrowsHttpRequestException()
    {
        var gateway = Gateway(StubHttpMessageHandler.Returns("", HttpStatusCode.InternalServerError));

        await Assert.ThrowsAsync<HttpRequestException>(
            () => gateway.LookupAsync("9.9.9.9"));
    }

    [Fact]
    public async Task LookupAsync_CallsIp2cWithAddressPath()
    {
        var handler = StubHttpMessageHandler.Returns("1;US;USA;United States");
        var gateway = Gateway(handler);

        await gateway.LookupAsync("8.8.8.8");

        Assert.Equal(HttpMethod.Get, handler.LastRequest!.Method);
        Assert.Equal("https://ip2c.org/8.8.8.8", handler.LastRequest.RequestUri!.ToString());
    }
}