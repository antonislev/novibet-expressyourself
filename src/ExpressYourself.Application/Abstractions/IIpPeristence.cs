using ExpressYourself.Application.Dtos;
namespace ExpressYourself.Application.Abstractions;

public interface IIpAdressPersistence
{
    Task Persist(IpInfoDto ipRequest , CancellationToken ct);
}