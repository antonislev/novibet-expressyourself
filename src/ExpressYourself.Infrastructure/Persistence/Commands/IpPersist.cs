using ExpressYourself.Domain.Entities;
using ExpressYourself.Infrastructure.Context;
using ExpressYourself.Application.Dtos;
using ExpressYourself.Application.Abstractions;
using System.Net;
using ExpressYourself.Domain.Values;

namespace ExpressYourself.Infrastructure.Persistence.Commands;

public class IpAdressPersistence : IIpAdressPersistence
{
    private readonly ExpressYourselfDbContext _db;
    public IpAdressPersistence(ExpressYourselfDbContext db)
    {
        _db = db;
    }
    public async Task Persist(IpInfoDto ipRequest , CancellationToken ct)
    {
        if (ipRequest.TwoLetterCode is null)
            return;

        var twoLetterCodecode = CountryTwoLetterCode.Create(ipRequest.TwoLetterCode);
        var country = _db.Countries.FirstOrDefault(c => c.TwoLetterCode == twoLetterCodecode);

        if (country is null)
        {
            var newCountry = Country.CreateNewCountry(
                ipRequest.TwoLetterCode,
                ipRequest.ThreeLetterCode!,
                ipRequest.CountryName!);

            await _db.Countries.AddAsync(newCountry , ct);
        }

        var newIp = Ip.CreateNewIp(ipRequest.Address, twoLetterCodecode);
        await _db.IpAddresses.AddAsync(newIp , ct);
        await _db.SaveChangesAsync(ct);
    }
}