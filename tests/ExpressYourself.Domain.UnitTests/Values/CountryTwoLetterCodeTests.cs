using ExpressYourself.Domain.Exceptions.CountryExceptions;
using ExpressYourself.Domain.Values;
using Xunit;

namespace ExpressYourself.Domain.UnitTests.Values;

public class CountryTwoLetterCodeTests
{
    [Theory]
    [InlineData("GR")]
    [InlineData("US")]
    [InlineData("XZ")]
    public void Create_WithValidCode_StoresValue(string input)
    {
        // Arrange
        var expected = input;

        // Act
        var code = CountryTwoLetterCode.Create(input);

        // Assert
        Assert.Equal(expected, code.Value);
    }

    [Theory]
    [InlineData(null)]        // null input
    [InlineData("")]          // empty
    [InlineData("G")]         // too short
    [InlineData("GRC")]       // too long
    [InlineData("gr")]        // lowercase — strict, no normalization
    [InlineData("G1")]        // digit
    [InlineData("G!")]        // symbol
    [InlineData("ΓΡ")]        // non-ASCII letters
    [InlineData(" GR")]       // whitespace — no trimming
    public void Create_WithInvalidCode_Throws(string? input)
    {
        // Arrange
        void CreateCode() => CountryTwoLetterCode.Create(input!);

        // Act & Assert
        Assert.Throws<InvalidTwoLetterCodeException>(CreateCode);
    }

    [Fact]
    public void Equality_IsValueBased()
    {
        // Arrange
        var a = CountryTwoLetterCode.Create("GR");
        var b = CountryTwoLetterCode.Create("GR");

        // Act
        var areEqual = a == b;

        // Assert
        Assert.True(areEqual);
    }

    [Fact]
    public void ToString_ReturnsValue()
    {
        // Arrange
        var code = CountryTwoLetterCode.Create("GR");

        // Act
        var result = code.ToString();

        // Assert
        Assert.Equal("GR", result);
    }
}