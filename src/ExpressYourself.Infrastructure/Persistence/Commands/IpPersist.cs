using ExpressYourself.Domain.Entities;
using ExpressYourself.Infrastructure.Context;
using ExpressYourself.Application.Abstractions;
namespace ExpressYourself.Infrastructure.Persistence.Commands;

public class IpAdressPersistence : IIpAdressPersistence
{
    private readonly ExpressYourselfDbContext _db;
    public IpAdressPersistence(ExpressYourselfDbContext db)
    {
        _db = db;
    }
    public async Task Persist(Ip ip, CancellationToken ct)
    {
        await _db.IpAddresses.AddAsync(ip, ct);
        await _db.SaveChangesAsync(ct);
    }
}