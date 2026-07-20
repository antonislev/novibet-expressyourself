using ExpressYourself.Application.Common.Dtos;
using System;
using System.Collections.Generic;
using System.Text;

namespace ExpressYourself.Application.Abstractions
{
    //interface segregation
    public interface IIpRepositoryMatrix
    {
        Task<IReadOnlyList<CountryReport>> GetCountryReportAsync(IReadOnlyCollection<string>? countries);
    }

}
