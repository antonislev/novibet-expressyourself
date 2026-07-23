using ExpressYourself.Application.Abstractions;
using ExpressYourself.Application.Dtos;
using ExpressYourself.Domain.Values;
using ExpressYourself.Infrastructure.Context;
using Microsoft.EntityFrameworkCore;

namespace ExpressYourself.Infrastructure.Persistence;

public class IpReportReader : IIpReportRepository
{
    private readonly ExpressYourselfDbContext _db;
    public IpReportReader(ExpressYourselfDbContext db)
    {
        _db = db;
    }

    public async Task<IReadOnlyList<CountryInfoDto>> GetCountryReportAsync(
        IReadOnlyCollection<string>? countryTwoLetterCode, CancellationToken cancellationToken = default)
    {
        var q = from ip in _db.IpAddresses.AsNoTracking()
                join country in _db.Countries.AsNoTracking()
                    on ip.CountryTwoLetterCode equals country.TwoLetterCode
                select new { ip, country };

        if (countryTwoLetterCode is { Count: > 0 })
        {
            // metatrepw se value objects OUTSIDE tou query.
            // Το EF implements converter se kathe stixio = IN ('GR','IT').
            // ara den xreiazetai .Value in LINQ .
            var codes = countryTwoLetterCode
                .Where(c => c.Length == 2 && c.All(char.IsAsciiLetterUpper))   // guard: not accepted = ignored
                .Select(CountryTwoLetterCode.Create)
                .ToList();

            q = q.Where(x => codes.Contains(x.country.TwoLetterCode));
        }

        return await q
            .GroupBy(x => x.country.CountryName)
            .Select(g => new CountryInfoDto(
                g.Key,
                g.Count(),
                g.Max(x => x.ip.LastUpdatedAt)))
            .ToListAsync(cancellationToken);
    }
}