namespace ExpressYourself.Domain.Exceptions.CountryExceptions
{
    public sealed class InvalidThreeLetterCodeException : CountryCodesExceptions
    {
        public override string ErrorCode => "INVALID_THREE_LETTER_CODE";

        public InvalidThreeLetterCodeException() : base($"Invalid Three Letter Code."){ }
    }
}
