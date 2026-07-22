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


    [HttpPost("{address}")]
    public async Task<IActionResult> Post(string address, CancellationToken ct)
    {
        await _sender.Send(new PersistIpCommand(address), ct);
        return Ok();
    }




}