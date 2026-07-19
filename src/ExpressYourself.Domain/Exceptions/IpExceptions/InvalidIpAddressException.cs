using ExpressYourself.Domain.Exceptions.Enums;

namespace ExpressYourself.Domain.Exceptions.IpExceptions
{
    public sealed class InvalidIpAddressException : IpException
    {
        public override ErrorCodes ErrorCode => ErrorCodes.InvalidIpAddress;

        public string? Address { get; }
        public InvalidIpAddressException(string? address) : base($"{address} is not a valid IPV4 ip Address.")
        {
            Address = address;
        }

    }
}
