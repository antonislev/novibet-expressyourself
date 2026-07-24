using ExpressYourself.Application.Abstractions;
using ExpressYourself.Application.Caching;
using ExpressYourself.Application.Dtos;
using ExpressYourself.Application.Queries;
using MediatR;

namespace ExpressYourself.Application.Behaviors;

public sealed class CachingBehavior : IPipelineBehavior<LookupIpQuery, IpInfoDto>
{
    private readonly ICacheStore _cache;
    private readonly CacheOptions _options;

    public CachingBehavior(ICacheStore cache, CacheOptions options)
    {
        _cache = cache;
        _options = options;
    }

    public async Task<IpInfoDto> Handle(
        LookupIpQuery request,
        RequestHandlerDelegate<IpInfoDto> next,
        CancellationToken ct)
    {
        var cached = _cache.Get(request.Address);
        if (cached is not null) return cached;

        var resolved = await next();
        _cache.Set(request.Address, resolved,
            resolved.TwoLetterCode is null ? _options.NegativeTtl : _options.PositiveTtl);
        return resolved;
    }
}