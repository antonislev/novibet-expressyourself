using System.Diagnostics.CodeAnalysis;
using ExpressYourself.Application.Abstractions;
using ExpressYourself.Application.Caching;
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
        private readonly CacheOptions _cacheOptions;
        

        public CountriesCache(ICache cache, CacheOptions cacheOptions)
        {
            _cache = cache;
            _cacheOptions = cacheOptions;
        }

        public void AddOrUpdateCache(Country country)
        {
            var key = GetHashKey(country.TwoLetterCode);
            _cache.Set(key, country, _cacheOptions.PositiveTtl);
        }
        public void RemoveCountry(CountryTwoLetterCode countryTwoLetterCode)
        {
            _cache.Remove(TwoLetterCodeToString(countryTwoLetterCode));
        }

        public bool TryGetCountry(CountryTwoLetterCode countryTwoLetterCode, [NotNullWhen(true)] out Country? country)
            => _cache.TryGet(TwoLetterCodeToString(countryTwoLetterCode), out country);

        private string GetHashKey(CountryTwoLetterCode twoLetterCode) 
            => $"{_cacheKey}{twoLetterCode}";
        private string TwoLetterCodeToString(CountryTwoLetterCode countryTwoLetterCode) 
            => countryTwoLetterCode.ToString().Trim();
    }
}
