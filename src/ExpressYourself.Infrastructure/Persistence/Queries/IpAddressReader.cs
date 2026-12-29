using ExpressYourself.Application.Abstractions;
using ExpressYourself.Application.Dtos;
using ExpressYourself.Infrastructure.Context;
using Microsoft.EntityFrameworkCore;

namespace ExpressYourself.Infrastructure.Persistence;

public sealed class IpAddressReader(ExpressYourselfDbContext db) : IIpAddressReader
{
    public async Task<IpRecordDto?> FindAsync(string address, CancellationToken ct)
    {
        var ip = await db.IpAddresses.AsNoTracking()
            .FirstOrDefaultAsync(i => i.Address == address, ct);

        return ip is null ? null : new IpRecordDto(address, ip.CountryTwoLetterCode);
    }
}
