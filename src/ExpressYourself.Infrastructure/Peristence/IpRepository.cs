using ExpressYourself.Application.Abstractions;
using ExpressYourself.Application.Common.Dtos;
using ExpressYourself.Infrastructure.Context;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace ExpressYourself.Infrastructure.Peristence
{
    public class IpRepository : IIpRepository
    {
        //Ftiaxnoume to IIpRespository me to efcore
        private readonly ExpressYourselfDbContext _db;
        public IpRepository(ExpressYourselfDbContext db)
        {
            _db = db;
        }
        //Ftiaxnoume to report 'Poses ip exei kathe xora kai pote egine teleytaia fora update"
        public async Task<IReadOnlyList<CountryReport>>GetCountryReportAsync(
            IReadOnlyCollection<string>? countryTwoLetterCode
            )
        {
            //joins kathe ip me thn xora tou.to AsNoTracking to xrisimopoioume giati den tha kanoume 
            //kapoia allagi kai etsi glytonoume to kostos tou tracking.Mexri edo to
            //query einai IQueryable kai den exei paei sthn vasi
            var q = from ip in _db.IpAddresses.AsNoTracking()
                    join country in _db.Countries.AsNoTracking()
                    on ip.CountryTwoLetterCode equals country.TwoLetterCode
                    select new {ip,country};
            //kanoume apply to proairetiko filtro xoras 
            if (countryTwoLetterCode is { Count: > 0 }) {
                q = q.Where(x => countryTwoLetterCode.Contains(x.country.TwoLetterCode.Value));
            }
            //omadopoihsh ana xora kai ypologismos ton stroixeion
            var report = await q.GroupBy(x=>x.country.CountryName).Select(g=>new CountryReport
            {
                CountryName=g.Key,//kleidi omadopoihshs
                IpCount=g.Count(),//poses ip exei h omada
                LastUpdate=g.Max(x=>x.ip.LastUpdatedAt)//pote egine update
            }).ToListAsync();
            //to ToListAsync einai ayto pou kanei execute to query
            return report;
            
        }
    }
}
