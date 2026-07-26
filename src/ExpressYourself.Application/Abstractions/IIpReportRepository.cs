using ExpressYourself.Application.Dtos;
using System;
using System.Collections.Generic;
using System.Text;

namespace ExpressYourself.Application.Abstractions
{
    public interface IIpReportRepository
    {
        Task<IReadOnlyList<CountryInfoDto>> GetCountryReportAsync(
            IReadOnlyCollection<string>? countryTwoLetterCodes, CancellationToken ct);
    }
}
