namespace ExpressYourself.Domain.Exceptions.IpExceptions
{
    public sealed class InvalidTwoLetterCodeException : IpException
    {
        public override string ErrorCode => "INVALID_TWO_LETTER_COUNTRY_CODE";

        public string TwoLetterCode { get; }

        public InvalidTwoLetterCodeException(string twolettercode) : base($"{twolettercode} is not a valid two letter country code.")
        {
            TwoLetterCode = twolettercode;
        }
    }
}
