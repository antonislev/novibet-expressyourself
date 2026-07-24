using ExpressYourself.Domain.Entities;
public interface ICountryAddStore
{
    Task AddAsync(Country c , CancellationToken ct);
}