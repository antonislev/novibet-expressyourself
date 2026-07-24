using ExpressYourself.Application.Abstractions;
using ExpressYourself.Domain.Entities;
using ExpressYourself.Infrastructure.Context;

namespace ExpressYourself.Infrastructure.Persistence.Commands;

public class DbCountryBatchWriteStore :ICountryBatchWriteStore
{
    private readonly ExpressYourselfDbContext _db;
    public DbCountryBatchWriteStore(ExpressYourselfDbContext db) => _db = db;

    public async Task CreateBatchAsync(IReadOnlyList<Country> batch, CancellationToken ct)
    {
        await _db.Countries.AddRangeAsync(batch, ct);
        await _db.SaveChangesAsync(ct);
    }
}