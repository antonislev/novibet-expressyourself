using MediatR;

namespace ExpressYourself.Application.Ips;

public sealed record PersistIpCommand(
    string Address) : IRequest;   // void com