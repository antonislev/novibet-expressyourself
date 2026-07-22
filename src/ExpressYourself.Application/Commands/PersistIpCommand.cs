using MediatR;

namespace ExpressYourself.Application.Ips;

public sealed record PersistIpCommand(
    string Address,
    string? TwoLetterCode,
    string? ThreeLetterCode,
    string? CountryName) : IRequest;   // void com