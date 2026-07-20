using ExpressYourself.Application.Abstractions;
using MediatR;
using Microsoft.AspNetCore.Hosting.Server;
using Microsoft.AspNetCore.Mvc;
namespace ExpressYourself.Api.Controllers
{
    [ApiController]
    [Route("api/Matrix")]
    public class MatrixController : ControllerBase
    {
        private readonly ISender _medaitor;
        private readonly IIpRepositoryMatrix _ipRepositoryMatrix;
        public MatrixController(ISender mediator, IIpRepositoryMatrix ipRepositoryMatrix)
        {
            _medaitor = mediator;
            _ipRepositoryMatrix = ipRepositoryMatrix;
        }
        [HttpPost("Matrix")]
        public async Task<IActionResult> GetCountryReport([FromBody] string[]? countries)
        {
            var report = await _ipRepositoryMatrix.GetCountryReportAsync(countries);
            return Ok(report);
        }

    }
}
