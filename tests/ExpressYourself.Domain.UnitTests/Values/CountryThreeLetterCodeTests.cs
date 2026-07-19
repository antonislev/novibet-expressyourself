using ExpressYourself.Domain.Exceptions.CountryExceptions;
using ExpressYourself.Domain.Values;
using Xunit;

namespace ExpressYourself.Domain.UnitTests.Values;

public class CountryThreeLetterCodeTests
{
    [Theory]
    [InlineData("GRC")]
    [InlineData("USA")]
    public void Create_WithValidCode_StoresValue(string input)
    {
        // Arrange
        var expected = input;

        // Act
        var code = CountryThreeLetterCode.Create(input);

        // Assert
        Assert.Equal(expected, code.Value);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("GR")]        // too short
    [InlineData("GREC")]      // too long
    [InlineData("grc")]       // lowercase
    [InlineData("GR1")]       // digit
    [InlineData(" GRC")]      // whitespace
    [InlineData(" 123 ")] 
    public void Create_WithInvalidCode_Throws(string? input)
    {

        void CreateCode() => CountryThreeLetterCode.Create(input!);

        // Act & Assert
        Assert.Throws<InvalidThreeLetterCodeException>(CreateCode);
    }

    [Fact]
    public void Equality_IsValueBased()
    {
        // Arrange
        var a = CountryThreeLetterCode.Create("GRC");
        var b = CountryThreeLetterCode.Create("GRC");

        // Act
        var areEqual = a.Equals(b);

        // Assert
        Assert.True(areEqual);
    }
}