using ExpressYourself.Application.Ips;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace ExpressYourself.Api.Controllers;

[ApiController]
[Route("api/ips")]
public sealed class IpsController : ControllerBase
{
    private readonly ISender _sender;

    public IpsController(ISender sender)
    {
        _sender = sender;
    }

    [HttpGet("{address}")]
    public async Task<IActionResult> Get(string address, CancellationToken ct)
    {
        var info = await _sender.Send(new LookupIpQuery(address), ct);
        return info.TwoLetterCode is null ? NotFound() : Ok(info);
    }

    [HttpPost]
    public async Task<IActionResult> Post([FromBody] IpInfoRequest request, CancellationToken ct)
    {
        await _sender.Send(new PersistIpCommand(
            request.Address, request.TwoLetterCode,
            request.ThreeLetterCode, request.CountryName), ct);
        return Ok();
    }
}