using ExpressYourself.Application.Abstractions;
using ExpressYourself.Domain.Entities;
using ExpressYourself.Infrastructure.Caching;

namespace ExpressYourself.Infrastructure.Persistence.Commands;

public class CachedCountryBatchWriteStore : ICountryBatchWriteStore
{
    private readonly ICountryBatchWriteStore _inner;
    private readonly ICountriesCache _cache;

    public CachedCountryBatchWriteStore(ICountryBatchWriteStore inner, ICountriesCache cache)
    {
        _inner = inner;
        _cache = cache;
    }

    public async Task CreateBatchAsync(IReadOnlyList<Country> batch, CancellationToken ct)
    {
        await _inner.CreateBatchAsync(batch, ct);
        foreach(var c in batch)
            _cache.AddOrUpdateCache(c);
    }
}