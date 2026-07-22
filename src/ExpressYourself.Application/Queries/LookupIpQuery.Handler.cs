using ExpressYourself.Application.Abstractions;
using ExpressYourself.Application.Dtos;
using MediatR;

namespace ExpressYourself.Application.Ips;

public sealed class LookupIpQueryHandler : IRequestHandler<LookupIpQuery, IpInfoDto>
{
    private readonly IIpAddressReader _reader;
    private readonly IIpSource _source;
    private readonly IIpAdressPersistence _persistence;

    public LookupIpQueryHandler(
        IIpAddressReader reader,
        IIpSource source,
        IIpAdressPersistence persistence)
    {
        _reader = reader;
        _source = source;
        _persistence = persistence;
    }

    public async Task<IpInfoDto> Handle(LookupIpQuery request, CancellationToken ct)
    {
        var local = await _reader.FindAsync(request.Address, ct);   // miss = null
        if (local is not null) return local;

        var resolved = await _source.LookupAsync(request.Address, ct);
        await _persistence.Persist(resolved!, ct);
        return resolved!;
    }
}