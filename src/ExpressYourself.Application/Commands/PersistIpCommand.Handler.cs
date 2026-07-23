using ExpressYourself.Application.Abstractions;
using MediatR;

namespace ExpressYourself.Application.Ips;

public sealed class PersistIpCommandHandler : IRequestHandler<PersistIpCommand>
{
    private readonly IIpSource _source;                  // ← έλειπε αυτό
    private readonly IIpAdressPersistence _persistence;

    public PersistIpCommandHandler(IIpSource source, IIpAdressPersistence persistence)
    {
        _source = source;
        _persistence = persistence;
    }

    public async Task Handle(PersistIpCommand request, CancellationToken ct)
    {
        var resolved = await _source.LookupAsync(request.Address, ct);   // ip2c
        await _persistence.Persist(resolved!, ct);
    }
}