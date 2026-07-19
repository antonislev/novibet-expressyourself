using ExpressYourself.Domain.Exceptions.CountryExceptions;

namespace ExpressYourself.Domain.Entities;

public class Country
{
    public string TwoLetterCode { get; } = null!; // primary key
    public string ThreeLetterCode { get; } = null!;
    public string CountryName { get; } = null!;

    private Country(string twolettercode, string threelettercode, string countryname) // constructor
    {
        TwoLetterCode = twolettercode;
        ThreeLetterCode = threelettercode;
        CountryName = countryname;
    }

    public static Country CreateNewCountry(string twolettercode, string threelettercode, string countryname)
    {
        twolettercode = twolettercode.Trim().ToUpper(); // gr => GR
        threelettercode = threelettercode.Trim().ToUpper();
        countryname = countryname.Trim().ToUpperInvariant();

        if (string.IsNullOrWhiteSpace(twolettercode) || twolettercode.Length != 2)
            throw new InvalidTwoLetterCodeException(twolettercode); // custome exception

        if (string.IsNullOrWhiteSpace(threelettercode) || threelettercode.Length != 3)
            throw new InvalidThreeLetterCodeException(threelettercode);          // custome exception

        if (string.IsNullOrWhiteSpace(countryname))
            throw new InvalidCountryNameException(countryname);   // custome exception

        return new Country(twolettercode, threelettercode, countryname);

    }

}
