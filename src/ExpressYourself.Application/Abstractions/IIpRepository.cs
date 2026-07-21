using ExpressYourself.Application.Common.Dtos;
using System;
using System.Collections.Generic;
using System.Text;

namespace ExpressYourself.Application.Abstractions
{
    public interface IIpRepository
    {
        Task<IReadOnlyList<CountryInfoDto>> GetCountryReportAsync(
        IReadOnlyCollection<string>? countryTwoLetterCodes);
    }
}
