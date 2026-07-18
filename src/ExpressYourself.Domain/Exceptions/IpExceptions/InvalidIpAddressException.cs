namespace ExpressYourself.Domain.Exceptions.IpExceptions
{
    public sealed class InvalidIpAddressException : IpException
    {
        public override string ErrorCode => "INVALID_IP_ADDRESS";

        public string? Address { get; }
        public InvalidIpAddressException(string? address) : base($"{address} is not a valid IPV4 ip Address.")
        {
            Address = address;
        }

    }
}
