using ExpressYourself.Domain.Entities;
using ExpressYourself.Infrastructure.Context;

namespace ExpressYourself.Infrastructure.Persistence.Queries;
public class DbCountryAddStore : ICountryAddStore
{
    private readonly ExpressYourselfDbContext _db;
    public DbCountryAddStore(ExpressYourselfDbContext db) => _db = db;

    public async Task AddAsync(Country c , CancellationToken ct)
    {
        await _db.Countries.AddAsync(c , ct);
        await _db.SaveChangesAsync(ct);
    }
}