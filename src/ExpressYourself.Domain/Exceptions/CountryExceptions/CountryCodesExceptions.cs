using ExpressYourself.Domain.Exceptions.Enums;

namespace ExpressYourself.Domain.Exceptions.CountryExceptions
{
    public abstract class CountryCodesExceptions : Exception
    {
        public abstract ErrorCodes ErrorCode { get; }

        protected CountryCodesExceptions(string? message) : base(message){ }

        protected CountryCodesExceptions(string? message, Exception? innerException) : base(message, innerException) { }
    }
}
