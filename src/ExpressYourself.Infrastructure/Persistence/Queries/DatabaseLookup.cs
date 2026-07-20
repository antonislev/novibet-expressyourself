using ExpressYourself.Application.Abstractions;
using ExpressYourself.Application.Common.Dtos;
using ExpressYourself.Application.Dtos;
using ExpressYourself.Infrastructure.Context;
using ExpressYourself.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace ExpressYourself.Infrastructure.Lookup;

// Cache -> Database -> Ip2c. DB hit answers locallyi
// an kanei miss ginetai delate sto gateway kai reuse IpAdressPersistence gia na kanoume store to result (backfilling masterclass)
public sealed class DatabaseLookup(
    IIpLookup inner,
    IpAdressPersistence persistence,          
    ExpressYourselfDbContext db) : IIpLookup
{
    public async Task<IpInfoDto?> LookupAsync(string address, CancellationToken ct = default)
    {
        var local = await ReadAsync(address, ct);
        if (local is not null) return local;

        var resolved = await inner.LookupAsync(address, ct);   
        if (resolved is not null)
            await persistence.Persist(resolved, ct);           
        return resolved;
    }

    private async Task<IpInfoDto?> ReadAsync(string address, CancellationToken ct)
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