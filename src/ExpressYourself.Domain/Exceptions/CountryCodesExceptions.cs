namespace ExpressYourself.Domain.Exceptions
{
    public abstract class CountryCodesExceptions : Exception
    {
        public abstract string ErrorCode { get; }

        public CountryCodesExceptions(string? message) : base(message){ }

        public CountryCodesExceptions(string? message, Exception? innerException) : base(message, innerException) { }
    }
}
