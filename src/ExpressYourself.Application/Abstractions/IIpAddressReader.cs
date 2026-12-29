using ExpressYourself.Application.Dtos;

namespace ExpressYourself.Application.Abstractions;

public interface IIpAddressReader
{
    Task<IpRecordDto?> FindAsync(string address, CancellationToken ct);
}