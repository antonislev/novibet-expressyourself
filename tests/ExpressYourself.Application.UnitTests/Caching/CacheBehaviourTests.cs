using ExpressYourself.Application.Abstractions;
using ExpressYourself.Application.Dtos;
using ExpressYourself.Application.Queries;
using ExpressYourself.Application.Caching;
using ExpressYourself.Application.Behaviors;
using MediatR;
using Moq;

namespace ExpressYourself.Infrastructure.UnitTests.Caching;

public class CachingBehaviorTests
{
    private readonly Mock<ICacheStore> _cache = new();
    private readonly CacheOptions _options = new();   // real: PositiveTtl 24h / NegativeTtl 5min

    private CachingBehavior Sut() => new(_cache.Object, _options);

    [Fact]
    public async Task CacheHit_ReturnsCached_SkipsHandler_AndDoesNotSet()
    {
        var cached = new IpInfoDto("8.8.8.8", "US", "USA", "United States");
        _cache.Setup(c => c.Get("8.8.8.8")).Returns(cached);

        var nextCalled = false;
        RequestHandlerDelegate<IpInfoDto> next = () => { nextCalled = true; return Task.FromResult(cached); };

        var result = await Sut().Handle(new LookupIpQuery("8.8.8.8"), next, CancellationToken.None);

        Assert.Same(cached, result);
        Assert.False(nextCalled);   // ο handler ΔΕΝ κλήθηκε
        _cache.Verify(c => c.Set(It.IsAny<string>(), It.IsAny<IpInfoDto>(), It.IsAny<TimeSpan>()), Times.Never);
    }

    [Fact]
    public async Task CacheMiss_KnownCountry_CallsHandler_CachesWithPositiveTtl()
    {
        _cache.Setup(c => c.Get("8.8.8.8")).Returns((IpInfoDto?)null);
        var resolved = new IpInfoDto("8.8.8.8", "US", "USA", "United States");
        RequestHandlerDelegate<IpInfoDto> next = () => Task.FromResult(resolved);

        var result = await Sut().Handle(new LookupIpQuery("8.8.8.8"), next, CancellationToken.None);

        Assert.Same(resolved, result);
        _cache.Verify(c => c.Set("8.8.8.8", resolved, _options.PositiveTtl), Times.Once);
    }

    [Fact]
    public async Task CacheMiss_UnknownCountry_CachesWithNegativeTtl()
    {
        _cache.Setup(c => c.Get("10.0.0.1")).Returns((IpInfoDto?)null);
        var resolved = new IpInfoDto("10.0.0.1", null, null, null);   // unknown → negative
        RequestHandlerDelegate<IpInfoDto> next = () => Task.FromResult(resolved);

        var result = await Sut().Handle(new LookupIpQuery("10.0.0.1"), next, CancellationToken.None);

        Assert.Same(resolved, result);
        _cache.Verify(c => c.Set("10.0.0.1", resolved, _options.NegativeTtl), Times.Once);
    }
}