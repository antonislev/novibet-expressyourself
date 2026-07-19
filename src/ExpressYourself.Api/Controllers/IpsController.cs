using ExpressYourself.Application.Abstractions;
using Microsoft.AspNetCore.Mvc;

namespace ExpressYourself.Api.Controllers;

[ApiController]
[Route("api/ips")]
public sealed class IpsController(IIpLookup lookup) : ControllerBase
{
    [HttpGet("{address}")]
    public async Task<IActionResult> Get(string address, CancellationToken ct)
    {
        var info = await lookup.LookupAsync(address, ct);
        return info.TwoLetterCode is null ? NotFound() : Ok(info);
    }
}