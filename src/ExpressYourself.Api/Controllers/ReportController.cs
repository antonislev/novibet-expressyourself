using ExpressYourself.Application.Abstractions;
using ExpressYourself.Application.Dtos;
using ExpressYourself.Application.Reports;
using MediatR;
using Microsoft.AspNetCore.Hosting.Server;
using Microsoft.AspNetCore.Mvc;
namespace ExpressYourself.Api.Controllers
{
    [ApiController]
    [Route("api/Report")]
    public class ReportController : ControllerBase
    {
        private readonly ISender _medaitor;
        private readonly IIpReportRepository _ipRepositoryMatrix;
        public ReportController(ISender mediator, IIpReportRepository ipRepositoryMatrix)
        {
            _medaitor = mediator;
            _ipRepositoryMatrix = ipRepositoryMatrix;
        }
        [HttpPost("Report")]
        public async Task<ActionResult<IReadOnlyList<CountryInfoDto>>> Get(
            [FromQuery] string[]? countryCodes,
            CancellationToken cancellationToken)
        {
            var query = new CountryReportQuery(countryCodes);
            var result = await _medaitor.Send(query, cancellationToken);
            return Ok(result);
        }

    }
}
