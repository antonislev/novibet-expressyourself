using ExpressYourself.Application.Abstractions;
using ExpressYourself.Application.Common.Dtos;
using Microsoft.Extensions.Caching.Memory;
using System.Diagnostics;

namespace ExpressYourself.Infrastructure.Caching;

public sealed class MemoryCacheStore(IMemoryCache cache) : ICacheStore
{
    public IpInfoDto? Get(string ip) =>
        cache.TryGetValue(ip, out IpInfoDto? info) ? info : null;

    public void Set(string ip, IpInfoDto info, TimeSpan ttl) => cache.Set(ip, info, ttl);

    public void Evict(string ip) => cache.Remove(ip);
}