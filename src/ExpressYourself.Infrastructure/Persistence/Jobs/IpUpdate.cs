
using ExpressYourself.Application.Abstractions;
using ExpressYourself.Application.Dtos;
using ExpressYourself.Domain.Entities;
using ExpressYourself.Domain.Values;
using ExpressYourself.Infrastructure.Caching;
using ExpressYourself.Infrastructure.Context;
using Microsoft.EntityFrameworkCore;

namespace ExpressYourself.Infrastructure.Persistence.Jobs
{
    public class IpUpdate : IIpUpdate
    {
        private readonly ExpressYourselfDbContext _db;
        private readonly ICacheStore _cache;
        private readonly CacheOptions _cacheOptions;

        public IpUpdate(
            ExpressYourselfDbContext db,
            ICacheStore cache,
            CacheOptions cacheOptions)
        {
            _db = db;
            _cache = cache;
            _cacheOptions = cacheOptions;
        }

        public async Task AllIpUpdateDb(
            IReadOnlyList<IpInfoDto> newIps,
            Dictionary<string, Ip> dbIps,
            CancellationToken ct)
        {
            // Load countries once
            var countryLookup = (await _db.Countries
                    .AsNoTracking()
                    .ToListAsync(ct))
                .ToDictionary(
                    c => c.TwoLetterCode.Value,
                    c => c.TwoLetterCode);

            foreach (var newIp in newIps)
            {
                if (!dbIps.TryGetValue(newIp.Address, out var existingIp))
                    continue;

                CountryTwoLetterCode? country = null;

                if (!string.IsNullOrWhiteSpace(newIp.TwoLetterCode) &&
                    countryLookup.TryGetValue(
                        newIp.TwoLetterCode.ToUpperInvariant(),
                        out var foundCountry))
                {
                    country = foundCountry;
                }

                existingIp.UpdateCountry(country);
            }

            await _db.SaveChangesAsync(ct);

            // Refresh cache after the database commit
            foreach (var newIp in newIps)
            {
                _cache.Evict(newIp.Address);

                var ttl = newIp.TwoLetterCode is null
                    ? _cacheOptions.NegativeTtl
                    : _cacheOptions.PositiveTtl;

                _cache.Set(
                    newIp.Address,
                    newIp,
                    ttl);
            }
        }
    }
}
