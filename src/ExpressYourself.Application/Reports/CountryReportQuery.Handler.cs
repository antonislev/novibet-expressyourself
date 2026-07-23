using ExpressYourself.Application.Abstractions;
using ExpressYourself.Application.Dtos;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace ExpressYourself.Application.Reports
{
    public class GetCountryReportQueryHandler
        : IRequestHandler<CountryReportQuery, IReadOnlyList<CountryInfoDto>>
    {
        private readonly IIpReportRepository _reportRepository;

        public GetCountryReportQueryHandler(IIpReportRepository reportRepository)
        {
            _reportRepository = reportRepository ?? throw new ArgumentNullException(nameof(reportRepository));
        }

        public Task<IReadOnlyList<CountryInfoDto>> Handle(
            CountryReportQuery request,
            CancellationToken cancellationToken)
        {
            return _reportRepository.GetCountryReportAsync(request.CountryCodes, cancellationToken);
        }
    }
}
