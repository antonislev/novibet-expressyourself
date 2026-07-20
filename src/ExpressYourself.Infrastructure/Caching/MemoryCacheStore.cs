using ExpressYourself.Application.Abstractions;
using ExpressYourself.Application.Dtos;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging;

namespace ExpressYourself.Infrastructure.Caching;

public sealed class MemoryCacheStore(IMemoryCache cache, ILogger<MemoryCacheStore> logger) : ICacheStore
{
    public IpInfoDto? Get(string ip)
    {
        if (cache.TryGetValue(ip, out IpInfoDto? info))
        {
            logger.LogInformation("Cache hit for {Ip}", ip);
            return info;
        }

        logger.LogInformation("Cache miss for {Ip}", ip);
        return null;
    }
    public void Set(string ip, IpInfoDto info, TimeSpan ttl)
    {
        cache.Set(ip, info, ttl);
        logger.LogInformation("Cached {Ip} with TTL {Ttl}", ip, ttl);
    }

    public void Evict(string ip)
    {
        cache.Remove(ip);
        logger.LogDebug("Evicted {Ip} from cache", ip);
    }
}