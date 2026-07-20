using ExpressYourself.Application.Dtos;
using ExpressYourself.Application.Abstractions;
using System.Net;
using ExpressYourself.Domain.Values;

namespace ExpressYourself.Infrastructure.Persistence;

public class CachingIpAddressPersistence : IIpAdressPersistence
{
    private readonly IIpAdressPersistence _inner;
    private readonly ICacheStore _cache;
    public CachingIpAddressPersistence(ICacheStore cache , IIpAdressPersistence inner)
    {
        _inner = inner;
        _cache = cache;
    }
    public async Task Persist(IpInfoDto ipRequest , CancellationToken ct)
    {
        await _inner.Persist(ipRequest , ct);
        _cache.Set(ipRequest.Address ,ipRequest , TimeSpan.FromMinutes(10));
    }
}