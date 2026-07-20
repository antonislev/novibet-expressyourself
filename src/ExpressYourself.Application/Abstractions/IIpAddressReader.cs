using ExpressYourself.Application.Dtos;

namespace ExpressYourself.Application.Abstractions;

public interface IIpAddressReader
{
    Task<IpInfoDto?> FindAsync(string address, CancellationToken ct);
}