namespace ExpressYourself.Domain.Exceptions.IpExceptions
{
    public sealed class IpNotResolvedException : IpException
    {
        public override string ErrorCode => "INVALID_RESOLVE";

        public string Address { get; }

        public IpNotResolvedException(string address) : base($"Ip2c could not revole the following ip address informations for {address}.")
        {
            Address = address;
        }

    }
}
