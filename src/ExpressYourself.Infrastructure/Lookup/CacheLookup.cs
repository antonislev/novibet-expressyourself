using ExpressYourself.Application.Abstractions;
using ExpressYourself.Application.Common.Dtos;
using ExpressYourself.Infrastructure.Caching;

namespace ExpressYourself.Infrastructure.Lookup;

public sealed class CacheLookup(IIpLookup inner, ICacheStore cache, CacheOptions options) : IIpLookup
{
    public async Task<IpInfoDto?> LookupAsync(string address, CancellationToken ct = default)
    {
        if (cache.TryGet(address, out var cached))
            return cached;                          // hit — cached value may itself be null

        var resolved = await inner.LookupAsync(address, ct);

        cache.Set(address, resolved,
            resolved is null ? options.NegativeTtl : options.PositiveTtl);   // 5min vs 24h
        return resolved;
    }
}