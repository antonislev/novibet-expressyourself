namespace ExpressYourself.Domain.Exceptions.CountryExceptions
{
    public sealed class InvalidCountryNameException : CountryCodesExceptions
    {
        public override string ErrorCode =>  "INVALID_COUNTRY_NAME";
        public string CountryName { get; }
        public InvalidCountryNameException(string countryname) : base($"Invalid Country Name{countryname}")
        {
            CountryName = countryname;
        }
    }
}
