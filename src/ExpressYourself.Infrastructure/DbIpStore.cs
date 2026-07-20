using ExpressYourself.Application;
using ExpressYourself.Application.Common.Dtos;
using ExpressYourself.Application.Common.Enum;
using ExpressYourself.Domain.Entities;
using ExpressYourself.Domain.Values;
using ExpressYourself.Infrastructure.Context;


namespace ExpressYourself.Infrastructure
{

    public sealed class DbIpStore(ExpressYourselfDbContext dbContext) : IDbIpStore
    {
        public async Task ApplyAsync(
            IpInfoUpdatesDto info,
            CancellationToken cancellationToken = default)
        {
            var ip = await dbContext.IpAddresses
                .FindAsync(
                    new object[] { info.Address },
                    cancellationToken);


            if (ip is null)
                return;


            // Invalid = 0
            // Unknown = 2
            // Remove IP completely (tell me if you want to keep the ip and perpuslly put them on null)
            if (info.Status == IpStatus.InvalidInput ||
                info.Status == IpStatus.UnknownIp)
            {
                dbContext.IpAddresses.Remove(ip);

                await dbContext.SaveChangesAsync(cancellationToken);
                return;
            }


            // Found = 1 it's valid so keep going 
            if (info.TwoLetterCode is null)
                return;

            var code = CountryTwoLetterCode.Create(
                info.TwoLetterCode);


            // If you don't find changes do nothing
            if (ip.CountryTwoLetterCode == code)
                return;

            var country = await dbContext.Countries
                .FindAsync(
                    new object[] { code },
                    cancellationToken);


            if (country is null)
            {
                country = new Country(
                    code,
                    CountryThreeLetterCode.Create(
                        info.ThreeLetterCode!),
                    info.CountryName!);

                dbContext.Countries.Add(country);
            }


            ip.UpdateCountry(code); //I used your method on the line Domain.Ip line 35 to resolve the encapsulation problem


            // LastUpdatedAt handled by database
            await dbContext.SaveChangesAsync(cancellationToken);
        }
    }
}
