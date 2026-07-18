
using ExpressYourself.Domain.Exceptions.CountryExceptions;
using ExpressYourself.Domain.Exceptions.IpExceptions;
using System.Diagnostics.CodeAnalysis;
using System.Net;
using System.Net.Sockets;

namespace ExpressYourself.Domain
{
    public class Ip
    {
        public string Address { get; } //primary key
        public string? CountryTwoLetterCode { get; private set; } //fk apo country *could be null*
        public DateTime LastUpdatedAt { get; private set; }


        private Ip(string address, string? countrytwolettercode, DateTime lastupdatedat) // constructor
        {
            Address = address;
            CountryTwoLetterCode = countrytwolettercode;
            LastUpdatedAt = lastupdatedat;
        }

        public static Ip CreateNewIp(string? address, string? countrytwolettercode)
        {

            if (!IsValidIpv4Address(address))
                throw new InvalidIpAddressException(address); // χρησιμοποιουμε την helper method IsValidIPV4Address που υλοποιήσαμε;

            countrytwolettercode = NormalizeAndValidateCountryCode(countrytwolettercode);

            return new Ip(address!, countrytwolettercode!, Date());

        }

        public void UpdateCountry(string? newCountry)
        {

            CountryTwoLetterCode = NormalizeAndValidateCountryCode(newCountry)!; // input au => AU
            LastUpdatedAt = Date();
        }

        private static bool IsValidIpv4Address(string? address)
        {
            if (string.IsNullOrWhiteSpace(address))
                return false;

            return IPAddress.TryParse(address, out var ipv4) && ipv4.AddressFamily == AddressFamily.InterNetwork && ipv4.ToString() == address;  //με την βοηθεια της IPAddress interface class checkari το address αν ειναι σε μορφη που θελουμε ipv4 τοτε επστρεψε true;
        }


        private static string? NormalizeAndValidateCountryCode([NotNullWhen(true)] string? code) // [NotNullWhen(true)] εγγυαται πως το code που θα λαβει δεν θα ειναι τυπου null 
        {
            if (string.IsNullOrWhiteSpace(code))
                throw new InvalidTwoLetterCodeException();

            code = code.Trim().ToUpper();

            if (code.Length != 2)
                throw new InvalidTwoLetterCodeException();

            return code;
        }

        private static DateTime Date() => DateTime.UtcNow;
    }
}
