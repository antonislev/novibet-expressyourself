using ExpressYourself.Application.Dtos;
using MediatR;

namespace ExpressYourself.Application.Reports;

public sealed record CountryReportQuery(IReadOnlyCollection<string>? CountryCodes)
    : IRequest<IReadOnlyList<CountryInfoDto>>;