using ExpressYourself.Domain.Exceptions.Enums;

namespace ExpressYourself.Domain.Exceptions.CountryExceptions
{
    public sealed class InvalidThreeLetterCodeException : CountryCodesExceptions
    {
        public override ErrorCodes ErrorCode => ErrorCodes.InvalidThreeLetterCode;

        public string ThreeLetterCode { get; }

        public InvalidThreeLetterCodeException(string threeLetterCode) : base($"Invalid Three Letter Code.")
        {
            ThreeLetterCode = threeLetterCode;
        }
    }
}
