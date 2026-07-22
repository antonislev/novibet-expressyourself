using ExpressYourself.Application.Abstractions;
using ExpressYourself.Application.Dtos;
using ExpressYourself.Application.Caching;
using ExpressYourself.Application.Ips;
using MediatR;

namespace ExpressYourself.Application.Behaviors;

public sealed class CachingBehavior(ICacheStore cache, CacheOptions options)
    : IPipelineBehavior<LookupIpQuery, IpInfoDto>
{
    public async Task<IpInfoDto> Handle(
        LookupIpQuery request,
        RequestHandlerDelegate<IpInfoDto> next,   // MediatR 12: parameterless
        CancellationToken ct)
    {
        var cached = cache.Get(request.Address);   // IpInfoDto? (miss = null)
        if (cached is not null) return cached;

        var resolved = await next();
        cache.Set(request.Address, resolved,
            resolved.TwoLetterCode is null ? options.NegativeTtl : options.PositiveTtl);
        return resolved;
    }
}