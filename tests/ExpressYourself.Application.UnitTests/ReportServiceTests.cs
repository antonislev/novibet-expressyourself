using ExpressYourself.Application.Abstractions;
using ExpressYourself.Application.Dtos;
using ExpressYourself.Application.Reports;
using ExpressYourself.Domain.Entities;
using Moq;
using System.Reflection.Metadata;
using FluentAssertions;
public class CountryReportQueryHandlerTests
{
    private readonly Mock<IIpReportRepository> _ipRepositoryMock;
    private readonly GetCountryReportQueryHandler _sut;

    public CountryReportQueryHandlerTests()
    {
        _ipRepositoryMock = new Mock<IIpReportRepository>();
        _sut = new GetCountryReportQueryHandler(_ipRepositoryMock.Object);
    }

    [Fact]
    public async Task Handle_WithNullCountryCodes_ReturnsReportForAllCountries()
    {
        // Arrange
        var greece = Country.CreateNewCountry("GR", "GRC", "Greece");
        var italy = Country.CreateNewCountry("IT", "ITA", "Italy");
        var lastUpdatedGreece = new DateTime(2022, 10, 12, 8, 41, 37, DateTimeKind.Utc);
        var lastUpdatedItaly = new DateTime(2022, 10, 12, 7, 4, 51, DateTimeKind.Utc);
        var expected = new List<CountryInfoDto>
        {
            new(greece.CountryName, 4, lastUpdatedGreece),
            new(italy.CountryName, 3, lastUpdatedItaly)
        };
        _ipRepositoryMock
            .Setup(r => r.GetCountryReportAsync(null, It.IsAny<CancellationToken>()))
            .ReturnsAsync(expected);

        var query = new CountryReportQuery(null);

        // Act
        var result = await _sut.Handle(query, CancellationToken.None);

        // Assert
        result.Should().BeEquivalentTo(expected);
        _ipRepositoryMock.Verify(r => r.GetCountryReportAsync(null, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_WhenNoIpsExistForRequestedCountry_ReturnsEmptyList()
    {
        // Arrange
        var requestedCodes = new[] { "JP" };
        _ipRepositoryMock
            .Setup(r => r.GetCountryReportAsync(requestedCodes, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<CountryInfoDto>());

        var query = new CountryReportQuery(requestedCodes);

        // Act
        var result = await _sut.Handle(query, CancellationToken.None);

        // Assert
        result.Should().BeEmpty();
    }
}