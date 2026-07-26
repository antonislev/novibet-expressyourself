using ExpressYourself.Application.Abstractions;
using ExpressYourself.Application.Dtos;
using ExpressYourself.Infrastructure.Context;
using Microsoft.EntityFrameworkCore;

namespace ExpressYourself.Infrastructure.Persistence;

public sealed class IpAddressReader(ExpressYourselfDbContext db, ICountryFinder countryFinder) : IIpAddressReader
{
    public async Task<IpInfoDto?> FindAsync(string address, CancellationToken ct)
    {
        var ip = await db.IpAddresses.AsNoTracking()
            .FirstOrDefaultAsync(i => i.Address == address, ct);
        if (ip is null) return null;

        if (ip.CountryTwoLetterCode is null)
            return new IpInfoDto(address, null, null, null);

        var country = await countryFinder.FindByCodeAsync(ip.CountryTwoLetterCode.Value, ct);

        return country is null
            ? new IpInfoDto(address, null, null, null)
            : new IpInfoDto(address,
                country.TwoLetterCode.ToString(),
                country.ThreeLetterCode.ToString(),
                country.CountryName);
    }
}