    using ExpressYourself.Domain.Entities;
using ExpressYourself.Infrastructure.Context;
using ExpressYourself.Application.Abstractions;

namespace ExpressYourself.Infrastructure.Persistence.Jobs
{
    public class DbIpBatchUpdate :IIpBatchUpdate
    {
        private readonly ExpressYourselfDbContext _db;
        public DbIpBatchUpdate(ExpressYourselfDbContext db)
        {
            _db = db;
        }
        public async Task UpdateBatch(IReadOnlyList<Ip> batch,CancellationToken ct)
        {
            _db.IpAddresses.UpdateRange(batch);
            await _db.SaveChangesAsync(ct);
        }
    }
}