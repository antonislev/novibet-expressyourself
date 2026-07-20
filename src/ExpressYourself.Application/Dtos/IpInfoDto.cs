namespace ExpressYourself.Application.Dtos
{
    public sealed record IpInfoDto(
        string Address,
        string? TwoLetterCode,
        string? ThreeLetterCode,
        string? CountryName
        
        );
}
