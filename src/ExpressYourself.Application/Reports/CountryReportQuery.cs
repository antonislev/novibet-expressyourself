using ExpressYourself.Application.Dtos;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace ExpressYourself.Application.Reports
{
    public sealed record CountryReportQuery : IRequest<IReadOnlyList<CountryInfoDto>>
    {
        public IReadOnlyCollection<string>? CountryCodes { get; }

        public CountryReportQuery(IReadOnlyCollection<string>? countryCodes)
        {
            CountryCodes = countryCodes?
                .Where(c => !string.IsNullOrWhiteSpace(c))
                .Select(c => c.Trim().ToUpperInvariant())
                .Distinct()
                .ToArray();
        }
    }
    
}
