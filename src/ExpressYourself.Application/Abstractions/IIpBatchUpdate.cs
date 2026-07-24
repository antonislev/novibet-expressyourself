using ExpressYourself.Application.Dtos;
namespace ExpressYourself.Application.Abstractions;
using ExpressYourself.Domain.Entities;

public interface IIpBatchUpdate
{
    Task UpdateBatch(IReadOnlyList<Ip> BatchIpsRequest,CancellationToken ct);
}
