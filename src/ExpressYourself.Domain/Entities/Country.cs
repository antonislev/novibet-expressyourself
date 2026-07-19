using ExpressYourself.Domain.Exceptions.CountryExceptions;
using ExpressYourself.Domain.Values;

namespace ExpressYourself.Domain.Entities;
public class Country
{
    public CountryTwoLetterCode TwoLetterCode { get; } // primary key
    public CountryThreeLetterCode ThreeLetterCode { get; }
    public string CountryName { get; } = null!;
    public DateTime? IpLastUpdatedAt { get; }

    private Country(){ } //ef core DONT DELETE IT AND DONT CHANGE IT ! 

    private Country(CountryTwoLetterCode twolettercode,  CountryThreeLetterCode threelettercode, string countryname) // constructor
    {
        TwoLetterCode = twolettercode;
        ThreeLetterCode = threelettercode;
        CountryName = countryname;
        IpLastUpdatedAt = null;
    }

    public static Country CreateNewCountry(string twolettercode, string threelettercode, string countryname)
    {
        if (string.IsNullOrWhiteSpace(countryname))
            throw new  InvalidCountryNameException(countryname);

        var twoLetterCode = CountryTwoLetterCode.Create(twolettercode);
        var threeLetterCode = CountryThreeLetterCode.Create(threelettercode);

        string countryName = countryname.Trim().ToUpperInvariant();
        return new Country(twoLetterCode, threeLetterCode ,countryName);
    }

}
