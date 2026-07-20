using ExpressYourself.Application.Abstractions;
using ExpressYourself.Application.Common.Dtos;
using System;
using System.Collections.Generic;
using System.IO.Compression;
using System.Runtime.CompilerServices;
using System.Text;

namespace ExpressYourself.Application.Services
{
    internal class ReportService:IIpRepositoryMatrix
    {
        //Aplication layer.Edo ftiaxnoume ta dedomena prin ftasoun sto repository
        //milaei mono me IIpRepository (abstraction) kai oxi me to IpRepository
        private readonly IIpRepository _ipRepository;
        public ReportService(IIpRepository ipRepository)
        {
            _ipRepository = ipRepository;
        }
        //oi kodikoi ton xoron.Prota tou ftiaxnoume se mia morfi
        //kanonikh kai meta ta pername sto repository
        public Task<IReadOnlyList<CountryReport>> GetCountryReportAsync(IReadOnlyCollection<string>? countries)
        {
            var normal = NormalizeCodes(countries);
            return _ipRepository.GetCountryReportAsync(normal);
        }
        //katharizei thn lista me tous kodikous ton xoron
        //afairei ta null spaces,kanei trim kai ToUpperVAriant
        private static IReadOnlyCollection<string>? NormalizeCodes(IEnumerable<string>? countries) { 
            //null shmainei oti den dothike filtro.den xreiazetai katharisma
            if(countries is null ) return null;
            var normal = countries.Where(c=>!string.IsNullOrWhiteSpace(c)).Select(c=>c.Trim().ToUpperInvariant())
                                    .Where(c=>c.Length==2).Distinct().ToList();
            return normal;
        }
    }
}
