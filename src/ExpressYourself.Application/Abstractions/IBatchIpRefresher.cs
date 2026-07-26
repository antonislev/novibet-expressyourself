using ExpressYourself.Domain.Entities;
public interface IIpBatchRefresher
{
    Task<int> ProcessBatchAsync(IReadOnlyList<Ip> batch, CancellationToken ct);
}