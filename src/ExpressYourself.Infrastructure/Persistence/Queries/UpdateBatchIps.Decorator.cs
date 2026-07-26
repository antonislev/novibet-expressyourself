using ExpressYourself.Application.Abstractions;
using ExpressYourself.Domain.Entities;

namespace ExpressYourself.Infrastructure.Persistence.Jobs
{
    public class CachedIpBatchUpdate : IIpBatchUpdate
    {
        private readonly IIpBatchUpdate _inner;
        private readonly ICacheStore _cache;

        public CachedIpBatchUpdate(IIpBatchUpdate inner, ICacheStore cache)
        {
            _inner = inner;
            _cache = cache;
        }

        public async Task UpdateBatch(IReadOnlyList<Ip> batch, CancellationToken ct)
        {
            await _inner.UpdateBatch(batch, ct);
            foreach(var ip in batch)
                _cache.Evict(ip.Address);
        }
    }
}