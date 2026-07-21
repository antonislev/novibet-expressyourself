
using ExpressYourself.Application.Dtos;
using ExpressYourself.Domain.Entities;

namespace ExpressYourself.Application.Abstractions
{
    public interface IIpUpdate
    {
        Task AllIpUpdateDb(IReadOnlyList<IpInfoDto> newIps,Dictionary<string, Ip> dbIps,CancellationToken ct);
    }
}
