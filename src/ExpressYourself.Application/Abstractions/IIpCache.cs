using ExpressYourself.Application.Dtos;
namespace ExpressYourself.Application.Abstractions;

public interface IIpCache
{
    IpRecordDto? Get(string ip); // null = not in the cache
    void Set(IpRecordDto record, TimeSpan? ttl = null); // null ttl = positive TTL
    void Evict(string ip);
}
