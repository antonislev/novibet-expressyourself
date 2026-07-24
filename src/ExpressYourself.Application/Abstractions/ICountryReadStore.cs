using ExpressYourself.Domain.Entities;

namespace ExpressYourself.Application.Abstractions;
public interface ICountryReadStore
{
    Task<IReadOnlyList<Country>> GetAllAsync(CancellationToken ct);
}