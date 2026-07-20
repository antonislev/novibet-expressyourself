using System;
using System.Collections.Generic;
using System.Text;

namespace ExpressYourself.Application.Common.Dtos
{
    public record CountryReport() {
        public string CountryName { get; set; } = default!;
        public int IpCount { get; set; }
        public DateTime LastUpdate { get; set; }
    };
}
