using ExpressYourself.Application.Abstractions;
using ExpressYourself.Application.Dtos;
using ExpressYourself.Infrastructure.Persistence;
using Moq;
using Xunit;

namespace ExpressYourself.Tests.Unit;

public class CachingIpAddressPersistenceTests
{
    private readonly Mock<IIpAdressPersistence> _inner = new();
    private readonly Mock<ICacheStore> _cache = new();
    private readonly CachingIpAddressPersistence _sut;

    public CachingIpAddressPersistenceTests()
    {
        _sut = new CachingIpAddressPersistence(_cache.Object, _inner.Object);
    }

    private static IpInfoDto CreateDto(string address = "178.59.10.1") =>
        new(address, "GR", "GRC", "Greece");

    [Fact]
    public async Task Persist_CallsInner_WithSameDtoAndToken()
    {
        var dto = CreateDto();
        using var cts = new CancellationTokenSource();

        await _sut.Persist(dto, cts.Token);

        _inner.Verify(i => i.Persist(dto, cts.Token), Times.Once);
    }

    [Fact]
    public async Task Persist_CachesDto_KeyedByAddress()
    {
        var dto = CreateDto("10.0.0.1");

        await _sut.Persist(dto, CancellationToken.None);

        _cache.Verify(c => c.Set("10.0.0.1", dto, It.IsAny<TimeSpan>()), Times.Once);
    }

    [Fact]
    public async Task Persist_WhenInnerThrows_DoesNotCache()
    {
        var dto = CreateDto();
        _inner.Setup(i => i.Persist(It.IsAny<IpInfoDto>(), It.IsAny<CancellationToken>()))
              .ThrowsAsync(new InvalidOperationException("db down"));

        await Assert.ThrowsAsync<InvalidOperationException>(
            () => _sut.Persist(dto, CancellationToken.None));

        _cache.Verify(c => c.Set(It.IsAny<string>(), It.IsAny<IpInfoDto>(), It.IsAny<TimeSpan>()),
                      Times.Never);
    }
}