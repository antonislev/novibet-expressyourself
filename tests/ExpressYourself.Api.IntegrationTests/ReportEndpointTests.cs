using System.Net;
using System.Net.Http.Json;
using ExpressYourself.Application.Dtos;

namespace ExpressYourself.Api.IntegrationTests;

public class ReportEndpointTests : IClassFixture<ApiFactory>
{
    private readonly ApiFactory _factory;
    private readonly HttpClient _client;

    public ReportEndpointTests(ApiFactory factory)
    {
        _factory = factory;
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task Get_Report_Returns200WithCountryData()
    {
        var res = await _client.GetAsync("/api/Report/Report");

        Assert.Equal(HttpStatusCode.OK, res.StatusCode);
        var dto = await res.Content.ReadFromJsonAsync<List<CountryInfoDto>>();
        Assert.NotNull(dto);
    }

    [Fact]
    public async Task Get_ReportWithCountryCodes_ReturnsOnlyRequestedCountries()
    {
        var res = await _client.GetAsync("/api/Report/Report?countryCodes=US");

        Assert.Equal(HttpStatusCode.OK, res.StatusCode);
        var dto = await res.Content.ReadFromJsonAsync<List<CountryInfoDto>>();
        Assert.NotNull(dto);
        Assert.All(dto!, c => Assert.Equal("US", c.CountryName));
    }

    [Fact]
    public async Task Get_ReportWithUnknownCountryCode_ReturnsEmptyList()
    {
        var res = await _client.GetAsync("/api/Report/Report?countryCodes=ZZ");

        Assert.Equal(HttpStatusCode.OK, res.StatusCode);
        var dto = await res.Content.ReadFromJsonAsync<List<CountryInfoDto>>();
        Assert.NotNull(dto);
        Assert.Empty(dto!);
    }
}