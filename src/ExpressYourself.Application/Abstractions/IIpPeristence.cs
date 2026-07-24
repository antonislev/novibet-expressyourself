using ExpressYourself.Domain.Entities;
namespace ExpressYourself.Application.Abstractions;

public interface IIpAdressPersistence
{
    Task Persist(Ip ip, CancellationToken ct);
}