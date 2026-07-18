using ExpressYourself.Domain.Exceptions;

namespace ExpressYourself.Domain;

public class Country
{
    public Guid Id { get; private set; }
    public string TwoLetterCode { get; private set; } = default!;
    public string ThreeLetterCode { get; private set; } = default!;
    public string CountryName { get; private set; } = default!;

    private Country(){ } //ef core constructor

    private Country(Guid id, string twolettercode, string threelettercode, string countryname) // constructor
    {
        Id = id;
        TwoLetterCode = twolettercode;
        ThreeLetterCode = threelettercode;
        CountryName = countryname;
    }

    public static Country CreateNewCountry(string twolettercode, string threelettercode, string countryname)
    {
        if (string.IsNullOrWhiteSpace(twolettercode) || twolettercode.Length == 2)
            throw new InvalidTwoLetterCodeException(); // custome exception

        if (string.IsNullOrWhiteSpace(threelettercode) || threelettercode.Length == 3) 
            throw new InvalidThreeLetterCodeException();          // custome exception

        if (string.IsNullOrWhiteSpace(countryname))
            throw new InvalidCountryNameException(countryname);   // custome exception

        return new Country(Guid.NewGuid(), twolettercode, threelettercode, countryname);

    }

}
