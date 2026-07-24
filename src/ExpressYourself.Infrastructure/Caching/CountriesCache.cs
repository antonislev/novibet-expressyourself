using System.Diagnostics.CodeAnalysis;
using ExpressYourself.Application.Abstractions;
using ExpressYourself.Domain.Entities;
using ExpressYourself.Domain.Values;

namespace ExpressYourself.Infrastructure.Caching
{

    public interface ICountriesCache
    {
        void AddOrUpdateCache(Country country);
        void RemoveCountry(CountryTwoLetterCode countryTwoLetterCode);
        bool TryGetCountry(CountryTwoLetterCode countryTwoLetterCode, [NotNullWhen(true)] out Country? country);
    }

    public class CountriesCache : ICountriesCache
    {
        private readonly string _cacheKey = "country:";
        private readonly ICache _cache;


        public CountriesCache(ICache cache) => _cache = cache;

        public void AddOrUpdateCache(Country country)
        {
            _cache.Set(GetHashKey(country.TwoLetterCode), country);
        }
        public void RemoveCountry(CountryTwoLetterCode countryTwoLetterCode)
        {
            _cache.Remove(GetHashKey(countryTwoLetterCode));
        }

        public bool TryGetCountry(CountryTwoLetterCode countryTwoLetterCode, [NotNullWhen(true)] out Country? country)
            => _cache.TryGet(GetHashKey(countryTwoLetterCode), out country);

        private string GetHashKey(CountryTwoLetterCode twoLetterCode)
            => $"{_cacheKey}{twoLetterCode}";

    }
}

