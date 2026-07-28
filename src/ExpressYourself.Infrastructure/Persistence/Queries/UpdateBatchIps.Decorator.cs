using ExpressYourself.Application.Abstractions;
using ExpressYourself.Domain.Entities;
using ExpressYourself.Infrastructure.Persistence.Queries;

namespace ExpressYourself.Infrastructure.Persistence.Jobs
{
    public class CachedIpBatchUpdate : IIpBatchUpdate
    {
        private readonly IIpBatchUpdate _inner;
        private readonly ICountryFinder _countryFinder;

        public CachedIpBatchUpdate(IIpBatchUpdate inner, ICountryFinder countryFinder)
        {
            _inner = inner;
            _countryFinder = countryFinder;
        }

        public async Task UpdateBatch(IReadOnlyList<Ip> batch, CancellationToken ct)
        {
            await _inner.UpdateBatch(batch, ct);
            foreach (var ip in batch)
                if (ip.CountryTwoLetterCode is not null)
                    await _countryFinder.FindByCodeAsync(ip.CountryTwoLetterCode.Value, ct);
        }
    }
}