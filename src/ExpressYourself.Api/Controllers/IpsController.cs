using ExpressYourself.Application.Abstractions;
using ExpressYourself.Application.Dtos;
using Microsoft.AspNetCore.Mvc;

namespace ExpressYourself.Api.Controllers;

[ApiController]
[Route("api/ips")]
public sealed class IpsController(IIpLookup lookup , IIpAdressPersistence persistence) : ControllerBase
{
    [HttpGet("{address}")]
    public async Task<IActionResult> Get(string address, CancellationToken ct)
    {
        var info = await lookup.LookupAsync(address, ct);
        return info.TwoLetterCode is null ? NotFound() : Ok(info);
    }

    [HttpPost]
    public async Task<IActionResult> Post([FromBody] IpInfoRequest request, CancellationToken ct)
    {
         var ipInfo = new IpInfoDto(
        request.Address,
        request.TwoLetterCode,
        request.ThreeLetterCode,
        request.CountryName);

        await persistence.Persist(ipInfo, ct);
        return Ok();
    }
}