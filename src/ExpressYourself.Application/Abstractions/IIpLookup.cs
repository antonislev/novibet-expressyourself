using ExpressYourself.Application.Common.Dtos;
using System;
using System.Collections.Generic;
using System.Text;

namespace ExpressYourself.Application.Abstractions
{
    public interface IIpLookup
    {
        Task<IpInfoDto?> LookupAsync(string address, CancellationToken ct = default);
    }
    public interface IIpSource : IIpLookup; //innermost source wste to DI container na kanei wrap IIplookup
}
