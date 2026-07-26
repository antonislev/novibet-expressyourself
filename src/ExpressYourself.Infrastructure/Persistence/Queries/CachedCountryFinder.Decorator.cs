using ExpressYourself.Application.Abstractions;
using ExpressYourself.Domain.Entities;
using ExpressYourself.Domain.Values;
using ExpressYourself.Infrastructure.Caching;

namespace ExpressYourself.Infrastructure.Persistence.Queries;

public sealed class CachedCountryFinder : ICountryFinder
{
    private readonly ICountryFinder _inner;
    private readonly ICountriesCache _cache;

    public CachedCountryFinder(ICountryFinder inner, ICountriesCache cache)
    {
        _inner = inner;
        _cache = cache;
    }

    public async Task<Country?> FindByCodeAsync(CountryTwoLetterCode code, CancellationToken ct)
    {
        if (_cache.TryGetCountry(code, out var cached))
            return cached;

        var country = await _inner.FindByCodeAsync(code, ct);
        if (country is not null)
            _cache.AddOrUpdateCache(country);

        return country;
    }
}