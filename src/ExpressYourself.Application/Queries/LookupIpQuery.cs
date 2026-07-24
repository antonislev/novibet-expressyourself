using ExpressYourself.Application.Dtos;
using MediatR;

namespace ExpressYourself.Application.Queries;

public sealed record LookupIpQuery(string Address) : IRequest<IpInfoDto>;   // non-null