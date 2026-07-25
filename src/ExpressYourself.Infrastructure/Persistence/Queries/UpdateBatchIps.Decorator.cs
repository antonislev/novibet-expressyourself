using ExpressYourself.Application.Abstractions;
using ExpressYourself.Domain.Entities;
using ExpressYourself.Infrastructure.Caching;

namespace ExpressYourself.Infrastructure.Persistence.Jobs
{
    public class CachedIpBatchUpdate : IIpBatchUpdate
    {
        private readonly IIpBatchUpdate _inner;
        private readonly IIpAddressCache _cache;

        public CachedIpBatchUpdate(IIpBatchUpdate inner, IIpAddressCache cache)
        {
            _inner = inner;
            _cache = cache;
        }

        public async Task UpdateBatch(IReadOnlyList<Ip> batch, CancellationToken ct)
        {
            await _inner.UpdateBatch(batch, ct);
            foreach(var c in batch)
                _cache.AddOrUpdateIp(c);
        }
    }
}