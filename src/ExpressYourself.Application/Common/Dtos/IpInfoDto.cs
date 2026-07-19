using System;
using System.Collections.Generic;
using System.Text;

namespace ExpressYourself.Application.Common.Dtos
{
    
    public sealed record IpInfoDto(

        string Address,
        string? TwoLetterCode,
        string? ThreeLetterCode,
        string? CountryName
        
        );
}
