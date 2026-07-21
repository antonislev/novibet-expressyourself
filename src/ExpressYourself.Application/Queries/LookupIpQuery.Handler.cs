using ExpressYourself.Application.Abstractions;
using ExpressYourself.Application.Dtos;
using MediatR;

namespace ExpressYourself.Application.Ips;

public sealed class LookupIpQueryHandler(
    IIpAddressReader reader,
    IIpSource source,
    IIpAdressPersistence persistence)
    : IRequestHandler<LookupIpQuery, IpInfoDto>
{
    public async Task<IpInfoDto> Handle(LookupIpQuery request, CancellationToken ct)
    {
        var local = await reader.FindAsync(request.Address, ct);   // IpInfoDto? (miss = null)
        if (local is not null) return local;

        var resolved = await source.LookupAsync(request.Address, ct);   // πάντα DTO
        await persistence.Persist(resolved!, ct);   // η Persist κάνει skip τα unknown μόνη της
        return resolved!;
    }
}