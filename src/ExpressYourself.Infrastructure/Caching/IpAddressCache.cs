using ExpressYourself.Application.Abstractions;
using ExpressYourself.Application.Caching;
using ExpressYourself.Domain.Entities;
using System.Diagnostics.CodeAnalysis;

namespace ExpressYourself.Infrastructure.Caching
{
    public interface IIpAddressCache
    {
        void AddOrUpdateIp(Ip ip);
        void RemoveIp(string address);
        bool TryGetIp(string address, [NotNullWhen(true)] out Ip? ip);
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

        public void AddOrUpdateIp(Ip ip) =>
            _cache.Set(GetHashKey(ip.Address), ip, _cacheoptions.PositiveTtl);

        public void RemoveIp(string address) => _cache.Remove(GetHashKey(address));

        public bool TryGetIp(string address, [NotNullWhen(true)] out Ip? ip)
            => _cache.TryGet(GetHashKey(address), out ip) && ip is not null;

        private string GetHashKey(string address) => $"{key}{address}";
    }
}