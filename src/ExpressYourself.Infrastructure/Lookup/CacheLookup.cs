using ExpressYourself.Application.Abstractions;
using ExpressYourself.Application.Common.Dtos;
using ExpressYourself.Infrastructure.Caching;

namespace ExpressYourself.Infrastructure.Lookup;

public sealed class CacheLookup(IIpLookup inner, ICacheStore cache, CacheOptions options) : IIpLookup
{
    public async Task<IpInfoDto?> LookupAsync(string address, CancellationToken ct = default)
    {
        var cached = cache.Get(address);
        if (cached is not null) return cached;
        var resolved = await inner.LookupAsync(address, ct);
        cache.Set(address, resolved,
            resolved.TwoLetterCode is null ? options.NegativeTtl : options.PositiveTtl);
        return resolved; ;
    }
}