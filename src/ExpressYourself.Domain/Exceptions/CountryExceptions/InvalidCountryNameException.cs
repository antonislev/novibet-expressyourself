using ExpressYourself.Domain.Exceptions.Enums;

namespace ExpressYourself.Domain.Exceptions.CountryExceptions
{
    public sealed class InvalidCountryNameException : CountryCodesExceptions
    {
        public override ErrorCodes ErrorCode =>  ErrorCodes.InvalidCountryName;
        public string CountryName { get; }
        public InvalidCountryNameException(string countryname) : base($"Invalid Country Name{countryname}")
        {
            CountryName = countryname;
        }
    }
}
