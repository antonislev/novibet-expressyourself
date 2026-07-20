
using ExpressYourself.Application.Common.Enum;


namespace ExpressYourself.Application.Common.Dtos
{
    public record IpInfoUpdatesDto
    (
        string Address,
        IpStatus Status,
        string? TwoLetterCode,
        string? ThreeLetterCode,
        string? CountryName
        
        );
    
}
