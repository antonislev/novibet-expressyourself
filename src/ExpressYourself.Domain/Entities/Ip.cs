using ExpressYourself.Domain.Exceptions.IpExceptions;
using ExpressYourself.Domain.Values;

using System.Diagnostics.CodeAnalysis;
using System.Net;
using System.Net.Sockets;

namespace ExpressYourself.Domain.Entities
{
    public class Ip
    {
        public string Address { get; } //primary key
        public CountryTwoLetterCode? CountryTwoLetterCode { get; private set; } //fk apo country *could be null*
        public DateTime LastUpdatedAt { get; private set; }


        private Ip(){ } //F Core requires this for materialization  do not remove, do not add logic

        private Ip(string address, CountryTwoLetterCode? countrytwolettercode, DateTime lastupdatedat) // constructor
        {
            Address = address;
            CountryTwoLetterCode = countrytwolettercode;
            LastUpdatedAt = lastupdatedat;
        }

        public static Ip CreateNewIp(string address, CountryTwoLetterCode? countrytwolettercode)
        {

            if (!IsValidIpv4Address(address))
                throw new InvalidIpAddressException(address);

            return new Ip(address, countrytwolettercode, DateTime.UtcNow);

        }

        public void UpdateCountry(CountryTwoLetterCode? newCountry)
        {
            CountryTwoLetterCode = newCountry;
            LastUpdatedAt = DateTime.UtcNow;
        }

        private static bool IsValidIpv4Address(string? address)
        {
            if (string.IsNullOrWhiteSpace(address))
                return false;

            return IPAddress.TryParse(address, out var ipv4) && ipv4.AddressFamily == AddressFamily.InterNetwork && ipv4.ToString() == address;
        }
    }
}
