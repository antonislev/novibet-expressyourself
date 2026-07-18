using ExpressYourself.Domain.Exceptions.CountryExceptions;
namespace ExpressYourself.Domain.Values;

public readonly record struct CountryTowLetterCode
{
    public string Value { get; }

    private CountryTowLetterCode(string value) => Value = value;

    public static CountryTowLetterCode Create(string input)
    {
        var code = input ?? throw new InvalidTwoLetterCodeException();

        if (code.Length != 2 || !code.All(char.IsAsciiLetterUpper))
            throw new InvalidTwoLetterCodeException();
        return new CountryTowLetterCode(code);
    }
    public override string ToString() => Value;
}