using ExpressYourself.Domain.Exceptions.CountryExceptions;
using System;
using System.Collections.Generic;
using System.Text;

namespace ExpressYourself.Application.Dtos
{
    public record CountryInfoDto(string CountryName, int AddressesCount, DateTime LastAddressUpdated);
}
