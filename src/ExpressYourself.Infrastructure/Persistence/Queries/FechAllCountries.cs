using ExpressYourself.Domain.Entities;
using ExpressYourself.Infrastructure.Context;
using Microsoft.EntityFrameworkCore;
using ExpressYourself.Application.Abstractions;

namespace ExpressYourself.Infrastructure.Persistence.Queries;
public class DbCountryReadStore:ICountryReadStore
{
    private readonly ExpressYourselfDbContext _db;
    public DbCountryReadStore(ExpressYourselfDbContext db) => _db = db;
    public async Task<IReadOnlyList<Country>> GetAllAsync(CancellationToken ct)
    {
        return await _db.Countries.AsNoTracking().ToListAsync(ct);
    }
}