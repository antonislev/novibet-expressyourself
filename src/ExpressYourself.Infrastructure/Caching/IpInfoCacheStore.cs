using ExpressYourself.Application.Abstractions;
using ExpressYourself.Application.Dtos;

namespace ExpressYourself.Infrastructure.Caching;

public sealed class IpInfoCacheStore : ICacheStore
{
    private const string Prefix = "ipinfo:";
    private readonly ICache _cache;

    public IpInfoCacheStore(ICache cache) => _cache = cache;

    public IpInfoDto? Get(string ip)
        => _cache.TryGet<IpInfoDto>(Prefix + ip, out var dto) ? dto : null;

    public void Set(string ip, IpInfoDto info, TimeSpan ttl)
        => _cache.Set(Prefix + ip, info, ttl);

    public void Evict(string ip) => _cache.Remove(Prefix + ip);
}