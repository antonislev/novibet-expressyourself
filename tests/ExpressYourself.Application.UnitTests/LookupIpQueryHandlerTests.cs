using ExpressYourself.Application.Abstractions;
using ExpressYourself.Application.Dtos;
using ExpressYourself.Application.Ips;
using Moq;

namespace ExpressYourself.Application.UnitTests;

public class LookupIpQueryHandlerTests
{
    private readonly Mock<IIpAddressReader> _reader = new();
    private readonly Mock<IIpSource> _source = new();
    private readonly Mock<IIpAdressPersistence> _persistence = new();

    private LookupIpQueryHandler Sut() => new(_reader.Object, _source.Object, _persistence.Object);

    [Fact]
    public async Task DbHit_ReturnsFromDb_SkipsIp2cAndPersist()
    {
        var stored = new IpInfoDto("8.8.8.8", "US", "USA", "United States");
        _reader.Setup(r => r.FindAsync("8.8.8.8", It.IsAny<CancellationToken>()))
               .ReturnsAsync(stored);

        var result = await Sut().Handle(new LookupIpQuery("8.8.8.8"), CancellationToken.None);

        Assert.Same(stored, result);
        _source.Verify(s => s.LookupAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()), Times.Never);
        _persistence.Verify(p => p.Persist(It.IsAny<IpInfoDto>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task DbMiss_CallsIp2c_AndPersistsOnce()
    {
        _reader.Setup(r => r.FindAsync("8.8.8.8", It.IsAny<CancellationToken>()))
               .ReturnsAsync((IpInfoDto?)null);
        var resolved = new IpInfoDto("8.8.8.8", "US", "USA", "United States");
        _source.Setup(s => s.LookupAsync("8.8.8.8", It.IsAny<CancellationToken>()))
               .ReturnsAsync(resolved);

        var result = await Sut().Handle(new LookupIpQuery("8.8.8.8"), CancellationToken.None);

        Assert.Same(resolved, result);
        _source.Verify(s => s.LookupAsync("8.8.8.8", It.IsAny<CancellationToken>()), Times.Once);
        _persistence.Verify(p => p.Persist(resolved, It.IsAny<CancellationToken>()), Times.Once);
    }
}