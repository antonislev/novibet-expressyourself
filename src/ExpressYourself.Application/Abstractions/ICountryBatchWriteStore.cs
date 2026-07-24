using ExpressYourself.Domain.Entities;
namespace ExpressYourself.Application.Abstractions;
public interface ICountryBatchWriteStore
{
    Task CreateBatchAsync(IReadOnlyList<Country> batch, CancellationToken ct);
}