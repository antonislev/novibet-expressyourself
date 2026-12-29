using ExpressYourself.Application.Abstractions;
using ExpressYourself.Application.Dtos;
using ExpressYourself.Domain.Entities;

namespace ExpressYourself.Infrastructure.Persistence.Commands;

public sealed class CachedIpPersistence : IIpAdressPersistence
{
    private readonly IIpAdressPersistence _inner;
    private readonly IIpCache _cache;

    public CachedIpPersistence(IIpAdressPersistence inner, IIpCache cache)
    {
        _inner = inner;
        _cache = cache;
    }

    public async Task Persist(Ip ip, CancellationToken ct)
    {
        await _inner.Persist(ip, ct);
        _cache.Set(new IpRecordDto(ip.Address, ip.CountryTwoLetterCode));
    }
}
