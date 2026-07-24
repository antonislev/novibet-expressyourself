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


//base with the chris new cache 

//public class MemoryCacheStore : ICache
//{
//   private readonly IMemoryCache _cache;
//    private readonly CacheOptions _cacheOptions;

//    public MemoryCacheStore(IMemoryCache cache, CacheOptions options)
//    {
//        _cache = cache;
//        _cacheOptions = options;
//    }

//    public void Remove(string key) => _cache.Remove(key);

//    public void Set<T>(string key, T value, TimeSpan? ttl = null)
//    {
//        _cache.Set(key, value, ttl ?? _cacheOptions.PositiveTtl);
//    }

//    public bool TryGet<T>(string key, out T? value)
//    {
//         return  _cache.TryGetValue(key, out value);
//    }
//}