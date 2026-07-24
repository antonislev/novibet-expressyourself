using System;
using System.Collections.Generic;
using System.Text;

namespace ExpressYourself.Application.Caching
{
    public sealed class CacheOptions
    {
        public TimeSpan PositiveTtl { get; init; } = TimeSpan.FromHours(24);
        public TimeSpan NegativeTtl { get; init; } = TimeSpan.FromMinutes(5);
    }
}
