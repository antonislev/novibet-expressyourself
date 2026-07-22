using ExpressYourself.Application.Dtos;
using ExpressYourself.Domain.Entities;
using ExpressYourself.Domain.Values;
using ExpressYourself.Infrastructure.Context;
using ExpressYourself.Application.Abstractions;
using Microsoft.EntityFrameworkCore;

namespace ExpressYourself.Infrastructure.Persistence.Jobs
{
    public class DbIpBatchUpdate :IIpBatchUpdate
    {
        private readonly ExpressYourselfDbContext _db;
        public DbIpBatchUpdate(ExpressYourselfDbContext db)
        {
            _db = db;
        }

        public async Task UpdateBatch(IReadOnlyList<IpInfoDto> BatchIpsRequest,CancellationToken ct)
        {
            var existingCodes = (await _db.Countries.AsNoTracking()
                .Select(c => c.TwoLetterCode).ToListAsync(ct)).ToHashSet();

            foreach (var ip in BatchIpsRequest)
            {                

                if (ip.TwoLetterCode is null)
                {
                    _db.IpAddresses.Remove(Ip.CreateNewIp(ip.Address, null));
                    continue;
                }

                var towletterCode = CountryTwoLetterCode.Create(ip.TwoLetterCode!);
                if (!existingCodes.Contains(towletterCode))
                {
                    var newCountry = Country.CreateNewCountry(ip.TwoLetterCode! , ip.ThreeLetterCode! , ip.CountryName!);
                    existingCodes.Add(towletterCode);
                    await _db.Countries.AddAsync(newCountry);
                }
                _db.IpAddresses.Update(Ip.CreateNewIp(ip.Address , towletterCode));
            }
            await _db.SaveChangesAsync(ct);
        }
    }
}