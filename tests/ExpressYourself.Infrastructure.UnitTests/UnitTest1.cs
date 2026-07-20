using FluentAssertions;
using ExpressYourself.Application.Abstractions;
using ExpressYourself.Domain.Entities;
using Moq;
using System.Timers;
using ExpressYourself.Application.Common.Dtos;
using ExpressYourself.Application.Services;

namespace ExpressYourself.Infrastructure.UnitTests;

public class ReportServiceTests
{
    private readonly Mock<IIpRepository> _ipRepositoryMock;
    private readonly ReportService _sut;

    public ReportServiceTests()
    {
        _ipRepositoryMock = new Mock<IIpRepository>();
        _sut = new ReportService(_ipRepositoryMock.Object);
    }

    [Fact]
    public async Task GetReportAsync_WithNullCountryCodes_ReturnsReportForAllCountries()
    {
        // Arrange
        var greece = Country.CreateNewCountry("GR", "GRC", "Greece");
        var italy = Country.CreateNewCountry("IT", "ITA", "Italy");

        var lastUpdatedGreece = new DateTime(2022, 10, 12, 8, 41, 37, DateTimeKind.Utc);
        var lastUpdatedItaly = new DateTime(2022, 10, 12, 7, 4, 51, DateTimeKind.Utc);

        var expected = new List<CountryReport>
        {
            new(greece.CountryName, 4, lastUpdatedGreece),
            new(italy.CountryName, 3, lastUpdatedItaly)
        };

        _ipRepositoryMock
            .Setup(r => r.GetCountryReportAsync(null))
            .ReturnsAsync(expected);

        // Act
        var result = await _sut.GetCountryReportAsync(null);

        // Assert
        result.Should().BeEquivalentTo(expected);
        _ipRepositoryMock.Verify(r => r.GetCountryReportAsync(null), Times.Once);
    }

    [Fact]
    public async Task GetReportAsync_WithSpecificCountryCodes_ReturnsReportOnlyForRequestedCountries()
    {
        // Arrange
        var requestedCodes = new[] { "GR", "CY" };

        var greece = Country.CreateNewCountry("GR", "GRC", "Greece");
        var cyprus = Country.CreateNewCountry("CY", "CYP", "Cyprus");

        var expected = new List<CountryReport>
        {
            new(greece.CountryName, 4, DateTime.UtcNow),
            new(cyprus.CountryName, 3, DateTime.UtcNow)
        };

        _ipRepositoryMock
            .Setup(r => r.GetCountryReportAsync(requestedCodes))
            .ReturnsAsync(expected);

        // Act
        var result = await _sut.GetCountryReportAsync(requestedCodes);

        // Assert
        result.Should().HaveCount(2);
        result.Select(r => r.CountryName).Should().BeEquivalentTo("GREECE", "CYPRUS");
        _ipRepositoryMock.Verify(r => r.GetCountryReportAsync(requestedCodes), Times.Once);
    }

    [Fact]
    public async Task GetReportAsync_WhenNoIpsExistForRequestedCountry_ReturnsEmptyList()
    {
        // Arrange
        var requestedCodes = new[] { "JP" };

        _ipRepositoryMock
            .Setup(r => r.GetCountryReportAsync(requestedCodes))
            .ReturnsAsync(new List<CountryReport>());

        // Act
        var result = await _sut.GetCountryReportAsync(requestedCodes);

        // Assert
        result.Should().BeEmpty();
    }
}