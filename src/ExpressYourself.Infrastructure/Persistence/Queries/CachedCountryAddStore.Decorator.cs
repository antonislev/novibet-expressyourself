using ExpressYourself.Application.Abstractions;
using ExpressYourself.Domain.Entities;
using ExpressYourself.Infrastructure.Caching;

namespace ExpressYourself.Infrastructure.Persistence.Queries;

public sealed class CachedCountryAddStore : ICountryAddStore
{
    private readonly ICountryAddStore _inner;
    private readonly ICountriesCache _cache;

    public CachedCountryAddStore(ICountryAddStore inner, ICountriesCache cache)
    {
        _inner = inner;
        _cache = cache;
    }

    public async Task AddAsync(Country country, CancellationToken ct)
    {
        await _inner.AddAsync(country, ct);
        _cache.AddOrUpdateCache(country); // μπαίνει στο cache αμέσως, ο finder κάνει hit μετά
    }
}