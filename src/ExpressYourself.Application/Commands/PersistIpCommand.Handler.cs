using ExpressYourself.Application.Abstractions;
using MediatR;

namespace ExpressYourself.Application.Commands
{
    public sealed record PersistIpCommand(
        string Address,
        string TwoLetterCode,
        string ThreeLetterCode,
        string CountryName
    ) : IRequest;
}using ExpressYourself.Application.Dtos;
using MediatR;

namespace ExpressYourself.Application.Ips;

public sealed class PersistIpCommandHandler : IRequestHandler<PersistIpCommand>
{
    private readonly IIpAdressPersistence _persistence;

    public PersistIpCommandHandler(IIpAdressPersistence persistence)
    {
        _persistence = persistence;
    }

    public Task Handle(PersistIpCommand request, CancellationToken ct)
        => _persistence.Persist(
            new IpInfoDto(request.Address, request.TwoLetterCode,
                          request.ThreeLetterCode, request.CountryName), ct);
}