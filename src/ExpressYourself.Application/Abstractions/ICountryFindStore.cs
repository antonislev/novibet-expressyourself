using ExpressYourself.Domain.Values;
using ExpressYourself.Domain.Entities;
public interface ICountryFinder
{
    Task<Country?> FindByCodeAsync(CountryTwoLetterCode code, CancellationToken ct);
}