using ExpressYourself.Application.Abstractions;
using ExpressYourself.Application.Dtos;
using ExpressYourself.Infrastructure.Context;
using Microsoft.EntityFrameworkCore;

namespace ExpressYourself.Infrastructure.Persistence;

public sealed class IpAddressReader(ExpressYourselfDbContext db) : IIpAddressReader
{
    public async Task<IpInfoDto?> FindAsync(string address, CancellationToken ct)
    {
        var ip = await db.IpAddresses.AsNoTracking()
            .FirstOrDefaultAsync(i => i.Address == address, ct);
        if (ip is null) return null;

        if (ip.CountryTwoLetterCode is null)
            return new IpInfoDto(address, null, null, null);

        var code = ip.CountryTwoLetterCode.Value;
        var country = await db.Countries.AsNoTracking()
            .FirstOrDefaultAsync(c => c.TwoLetterCode == code, ct);

        return country is null
            ? new IpInfoDto(address, null, null, null)
            : new IpInfoDto(address,
                country.TwoLetterCode.ToString(),
                country.ThreeLetterCode.ToString(),
                country.CountryName);
    }
}