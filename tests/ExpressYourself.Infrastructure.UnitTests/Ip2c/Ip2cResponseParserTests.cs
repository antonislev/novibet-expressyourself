using ExpressYourself.Infrastructure.Ip2c;
using Xunit;

namespace ExpressYourself.Infrastructure.UnitTests.Ip2c;

public class Ip2cResponseParserTests
{
    [Fact]
    public void Parse_Found_ReturnsAllFields()
    {
        var r = Ip2cResponseParser.Parse("1;GR;GRC;Greece");

        Assert.Equal(Ip2cStatus.Found, r.Status);
        Assert.Equal("GR", r.Code2);
        Assert.Equal("GRC", r.Code3);
        Assert.Equal("Greece", r.Name);
    }

    [Fact]
    public void Parse_Unknown_ReturnsUnknownWithNulls()
    {
        var r = Ip2cResponseParser.Parse("2;;;");

        Assert.Equal(Ip2cStatus.Unknown, r.Status);
        Assert.Null(r.Code2);
        Assert.Null(r.Code3);
        Assert.Null(r.Name);
    }

    [Fact]
    public void Parse_StatusZero_ReturnsInvalid()
    {
        var r = Ip2cResponseParser.Parse("0;;;");
        Assert.Equal(Ip2cStatus.Invalid, r.Status);
    }

    [Fact]  
    public void Parse_FoundButTruncated_ReturnsInvalid()
    {
        var r = Ip2cResponseParser.Parse("1;GR");

        Assert.Equal(Ip2cStatus.Invalid, r.Status);
        Assert.Null(r.Code2);
    }

    [Fact]
    public void Parse_FoundWithExtraFields_StillFound()
    {
        var r = Ip2cResponseParser.Parse("1;GR;GRC;Greece;junk");

        Assert.Equal(Ip2cStatus.Found, r.Status);
        Assert.Equal("GR", r.Code2);
    }

    [Theory]
    [InlineData("")]                    // empty 
    [InlineData("x;GR;GRC;Greece")]     // non-numeric status
    [InlineData("3;GR;GRC;Greece")]     // status ektos tou enum
    [InlineData("99")]                  // trashh
    public void Parse_MalformedOrUnknownStatus_ReturnsInvalid(string body)
    {
        var r = Ip2cResponseParser.Parse(body);
        Assert.Equal(Ip2cStatus.Invalid, r.Status);
    }
}