using ExpressYourself.Application.Abstractions;
using ExpressYourself.Application.Caching;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging;

namespace ExpressYourself.Infrastructure.Caching;

public class MemoryCacheStore : ICache
{
    private readonly IMemoryCache _cache;
    private readonly CacheOptions _cacheOptions;
    private readonly ILogger<MemoryCacheStore> _logger;

    public MemoryCacheStore(
        IMemoryCache cache,
        CacheOptions options,
        ILogger<MemoryCacheStore> logger)
    {
        _cache = cache;
        _cacheOptions = options;
        _logger = logger;
    }

    public void Remove(string key)
    {
        _cache.Remove(key);
        _logger.LogInformation("Cache EVICT {Key}", key);
    }

    public void Set<T>(string key, T value, TimeSpan? ttl = null)
    {
        var effectiveTtl = ttl ?? _cacheOptions.PositiveTtl;
        _cache.Set(key, value, effectiveTtl);
        _logger.LogInformation("Cache SET {Key} ttl={Ttl}", key, effectiveTtl);
    }

    public bool TryGet<T>(string key, out T? value)
    {
        var hit = _cache.TryGetValue(key, out value);
        _logger.LogInformation("Cache {Result} {Key}", hit ? "HIT" : "MISS", key);
        return hit;
    }
}