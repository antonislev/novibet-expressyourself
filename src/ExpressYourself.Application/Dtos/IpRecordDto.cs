using ExpressYourself.Domain.Values;

namespace ExpressYourself.Application.Dtos;

// One row of the IpAddress table. Country details live in the Country table (and its own cache).
// A null code means the IP has no known country.
public sealed record IpRecordDto(string Address, CountryTwoLetterCode? CountryCode);
