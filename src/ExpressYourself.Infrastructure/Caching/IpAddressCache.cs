
using ExpressYourself.Application.Abstractions;
using ExpressYourself.Application.Caching;
using ExpressYourself.Application.Dtos;
using System.Diagnostics.CodeAnalysis;

namespace ExpressYourself.Infrastructure.Caching
{
    public interface IIpAddressCache
    {
        void AddOrUpdateIp(IpInfoDto ipInfoDto);
        void RemoveIp(string address);
        bool TryGetIp(string address, [NotNullWhen(true)] out IpInfoDto? ipInfoDto);
    }

    public class IpAddressCache : IIpAddressCache
    {
        private readonly string key = "ipaddress:";
        private readonly ICache _cache;
        private readonly CacheOptions _cacheoptions;

        public IpAddressCache(ICache cache, CacheOptions options)
        {
            _cache = cache;
            _cacheoptions = options;
        }
        public void AddOrUpdateIp(IpInfoDto ipInfoDto)
        {
            var ttl = ipInfoDto.TwoLetterCode is null
                ? _cacheoptions.NegativeTtl : _cacheoptions.PositiveTtl;

            var key = GetHashKey(ipInfoDto.Address);

            _cache.Set(key, ipInfoDto, ttl);
        }

        public void RemoveIp(string address)
        {
            _cache.Remove(GetHashKey(address));
        }

        public bool TryGetIp(string address, [NotNullWhen(true)] out IpInfoDto? ipInfoDto)
            => _cache.TryGet(GetHashKey(address), out ipInfoDto);

        private string GetHashKey(string address) => $"{key}{address}";
    }
}
