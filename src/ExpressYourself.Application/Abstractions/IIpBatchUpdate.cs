using ExpressYourself.Application.Dtos;
namespace ExpressYourself.Application.Abstractions;

public interface IIpBatchUpdate
{
    Task UpdateBatch(IReadOnlyList<IpInfoDto> BatchIpsRequest,CancellationToken ct);
}
