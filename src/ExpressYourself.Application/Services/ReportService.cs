using ExpressYourself.Application.Abstractions;
using ExpressYourself.Application.Dtos;

namespace ExpressYourself.Application.Services
{
    public class ReportService: IIpReportRepository
    {
        //Aplication layer.Edo ftiaxnoume ta dedomena prin ftasoun sto repository
        //milaei mono me IIpReportRepository (abstraction) kai oxi me to IpRepository
        private readonly IIpReportRepository _ipRepository;
        public ReportService(IIpReportRepository ipRepository)
        {
            _ipRepository = ipRepository;
        }
        //oi kodikoi ton xoron.Prota tou ftiaxnoume se mia morfi
        //kanonikh kai meta ta pername sto repository
        public Task<IReadOnlyList<CountryInfoDto>> GetCountryReportAsync(IReadOnlyCollection<string>? countries)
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
