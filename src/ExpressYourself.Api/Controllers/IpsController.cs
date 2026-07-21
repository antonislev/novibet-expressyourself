using ExpressYourself.Application.Abstractions;
using ExpressYourself.Application.Dtos;
using ExpressYourself.Application.Ips;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace ExpressYourself.Api.Controllers;

[ApiController]
[Route("api/ips")]
public sealed class IpsController(ISender sender, IIpAdressPersistence persistence) : ControllerBase
{
    [HttpGet("{address}")]
    public async Task<IActionResult> Get(string address, CancellationToken ct)
    {
        var info = await sender.Send(new LookupIpQuery(address), ct);
        return info.TwoLetterCode is null ? NotFound() : Ok(info);   // info non-null πλέον
    }

    [HttpPost]
    public async Task<IActionResult> Post([FromBody] IpInfoRequest request, CancellationToken ct)
    {
        var ipInfo = new IpInfoDto(
            request.Address, request.TwoLetterCode, request.ThreeLetterCode, request.CountryName);
        await persistence.Persist(ipInfo, ct);
        return Ok();
    }
}