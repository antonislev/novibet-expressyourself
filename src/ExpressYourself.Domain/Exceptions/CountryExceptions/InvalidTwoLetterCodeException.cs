namespace ExpressYourself.Domain.Exceptions.CountryExceptions
{
    public sealed class InvalidTwoLetterCodeException : CountryCodesExceptions
    {
        public override string ErrorCode => "INVALID_TWO_LETTER_CODE";

        public InvalidTwoLetterCodeException() : base($"Invalid Two Letter code."){ }

    }
}
