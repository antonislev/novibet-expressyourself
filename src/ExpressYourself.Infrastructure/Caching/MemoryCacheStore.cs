using ExpressYourself.Application.Abstractions;
using ExpressYourself.Application.Common.Dtos;
using Microsoft.Extensions.Caching.Memory;
using System.Diagnostics;

namespace ExpressYourself.Infrastructure.Caching;

public sealed class MemoryCacheStore(IMemoryCache cache) : ICacheStore
{
  
    public IpInfoDto? Get(string key) =>
        cache.TryGetValue(key, out IpInfoDto? value) ? value : null;

    public void Set(string key, IpInfoDto value, TimeSpan ttl) => cache.Set(key, value, ttl);

    public void Evict(string key) => cache.Remove(key);
}