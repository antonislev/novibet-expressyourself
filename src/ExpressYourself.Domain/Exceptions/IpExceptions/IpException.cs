namespace ExpressYourself.Domain.Exceptions.IpExceptions
{
    public abstract class IpException : Exception
    {
        public abstract string ErrorCode { get; }

        protected IpException(string message) : base(message){ }
        protected IpException(string message, Exception innerException) : base(message, innerException){ }
    }
}
