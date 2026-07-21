
using ExpressYourself.Application.Abstractions;
using ExpressYourself.Application.Dtos;
using ExpressYourself.Domain.Entities;
using ExpressYourself.Domain.Values;
using ExpressYourself.Infrastructure.Context;

namespace ExpressYourself.Infrastructure.Persistence.Jobs
{
    public class IpUpdate : IIpUpdate
    {
        private readonly ExpressYourselfDbContext _db;
        public IpUpdate(ExpressYourselfDbContext db)
        {
            _db = db;
        }
        public async Task AllIpUpdateDb(
         IReadOnlyList<IpInfoDto> newIps,Dictionary<string, Ip> dbIps,CancellationToken ct)
        {
            foreach (var newIp in newIps)
            {
                if (dbIps.TryGetValue(newIp.Address, out var existingIp))
                {
                    var newCountryCode = CreateCountryCode(newIp.TwoLetterCode);

                    if (existingIp.CountryTwoLetterCode != newCountryCode){existingIp.UpdateCountry(newCountryCode);} //It updates the FK where the Ip points

                    dbIps.Remove(newIp.Address); 
                }   
             }


            // Remaining dictionary items are deleted IPs
            if (dbIps.Count > 0)
            {
                _db.IpAddresses.RemoveRange(dbIps.Values);  
            }


            await _db.SaveChangesAsync(ct);//It sets one by one but we can bulk it with other way
        }


        private static CountryTwoLetterCode? CreateCountryCode(
            string? code)
        {
            if (string.IsNullOrWhiteSpace(code))
                return null;


            return CountryTwoLetterCode.Create(code);
        }
    }
}
