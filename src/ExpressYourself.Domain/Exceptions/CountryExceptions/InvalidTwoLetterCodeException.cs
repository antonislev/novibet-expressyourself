using ExpressYourself.Domain.Exceptions.Enums;

namespace ExpressYourself.Domain.Exceptions.CountryExceptions
{
    public sealed class InvalidTwoLetterCodeException : CountryCodesExceptions
    {
        public override ErrorCodes ErrorCode => ErrorCodes.InvalidTwoLetterCode;

        public string TwoLetterCode { get; }
        public InvalidTwoLetterCodeException(string twolettercode) : base($"Invalid Two Letter code.")
        {
            TwoLetterCode = twolettercode;
        }

    }
}
