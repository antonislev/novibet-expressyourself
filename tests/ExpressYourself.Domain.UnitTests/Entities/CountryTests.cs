using ExpressYourself.Domain.Entities;
using ExpressYourself.Domain.Exceptions.CountryExceptions;
using Xunit;

namespace ExpressYourself.Domain.UnitTests.Entities;

public class CountryTests
{
    [Fact]
    public void CreateNewCountry_WithValidInput_SetsAllAttributes()
    {
        // Arrange
        var expectedTwoLetterCode = "GR";
        var expectedThreeLetterCode = "GRC";
        var expectedCountryName = "GREECE";
        DateTime? expectedUpdatedAt = null;

        // Act
        var country = Country.CreateNewCountry("GR", "GRC", "Greece");

        // Assert
        Assert.Equal(expectedTwoLetterCode, country.TwoLetterCode.Value);
        Assert.Equal(expectedThreeLetterCode, country.ThreeLetterCode.Value);
        Assert.Equal(expectedCountryName, country.CountryName);
         Assert.Equal(expectedUpdatedAt, country.IpLastUpdatedAt);
    }

    [Fact]
    public void CreateNewCountry_TrimsAndUppercasesCountryName()
    {
        // Arrange
        var expectedCountryName = "GREECE";

        // Act
        var country = Country.CreateNewCountry("GR", "GRC", "  greece  ");

        // Assert
        Assert.Equal(expectedCountryName, country.CountryName);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void CreateNewCountry_WithInvalidCountryName_Throws(string? countryname)
    {
        // Arrange
        var act = () => Country.CreateNewCountry("GR", "GRC", countryname!);

        // Act & Assert
        Assert.Throws<InvalidCountryNameException>(act);
    }

    [Fact]
    public void CreateNewCountry_WithInvalidTwoLetterCode_Throws()
    {
        // Arrange
        var act = () => Country.CreateNewCountry("gr", "GRC", "Greece");

        // Act & Assert
        Assert.Throws<InvalidTwoLetterCodeException>(act);
    }

    [Fact]
    public void CreateNewCountry_WithInvalidThreeLetterCode_Throws()
    {
        // Arrange
        var act = () => Country.CreateNewCountry("GR", "grc", "Greece");

        // Act & Assert
        Assert.Throws<InvalidThreeLetterCodeException>(act);
    }
}