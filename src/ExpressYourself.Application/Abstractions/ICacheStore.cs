using ExpressYourself.Application.Common.Dtos;
using System;
using System.Collections.Generic;
using System.Text;

namespace ExpressYourself.Application.Abstractions
{
    public interface ICacheStore
    {
        
        bool TryGet(string key, out IpInfoDto? value);

        void Set(string key, IpInfoDto? value, TimeSpan ttl);

        void Evict(string key);   
    }
}
