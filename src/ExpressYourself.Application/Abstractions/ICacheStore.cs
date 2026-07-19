using ExpressYourself.Application.Common.Dtos;
using System;

namespace ExpressYourself.Application.Abstractions;

public interface ICacheStore
{
    IpInfoDto? Get(string ip);                          // null = den iparxei stin cache
    void Set(string ip, IpInfoDto info, TimeSpan ttl);
    void Evict(string ip);
}
