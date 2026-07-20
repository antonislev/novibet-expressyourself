namespace ExpressYourself.Api.DTO
{
    public sealed record IpInfoDto(
      string Address,
      string? CountryTwoLetterCode,
      string? CountryThreeLetterCode,
      string? CountryName);

}
