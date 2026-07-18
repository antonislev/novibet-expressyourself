using ExpressYourself.Application.Abstractions;
using ExpressYourself.Application.Common.Dtos;
using Microsoft.Extensions.Caching.Memory;

namespace ExpressYourself.Infrastructure.Caching;

public sealed class MemoryCacheStore(IMemoryCache cache) : ICacheStore
{
    // Wrapper so a cached null ("unknown IP") is distinguishable from "not cached".
    private sealed record Entry(IpInfoDto? Value);

    public bool TryGet(string key, out IpInfoDto? value)
    {
        if (cache.TryGetValue(key, out Entry? entry) && entry is not null)
        {
            value = entry.Value;
            return true;
        }
        value = null;
        return false;
    }

    public void Set(string key, IpInfoDto? value, TimeSpan ttl)
        => cache.Set(key, new Entry(value), ttl);

    public void Evict(string key) => cache.Remove(key);
}