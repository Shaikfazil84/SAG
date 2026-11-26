using System.Collections.Generic;
using Microsoft.AspNetCore.Mvc;
using Serilog;
using SagCorrection.Algorithm.Models;
using Spery.MxS.SagCorrection.Server.Mapping;
using Spery.MxS.SagCorrection.Server.Models;
using Spery.MxS.SagCorrection.Server.Services;
using Spery.MxS.SagCorrection.Server.Validation;

namespace Spery.MxS.SagCorrection.Server.Controllers
{
    /// <summary>Sag-correction calculation API.</summary>
    [Route("api/[controller]")]
    [ApiController]
    public class SagCorrectionController : ControllerBase
    {
        private readonly ISagCorrectionRunner _runner;

        public SagCorrectionController(ISagCorrectionRunner runner)
        {
            _runner = runner;
        }

        /// <summary>
        /// Runs a sag correction over the supplied survey. Returns 200 with the full result
        /// whenever the calculation ran, including stations the engine could not solve
        /// (<see cref="SagStationStatus.NoSolution"/>) — matching the desktop MaxBHA behavior.
        /// Returns 400 for invalid requests and 500 for unexpected/engine failures.
        /// </summary>
        [HttpPost("correct")]
        [ProducesResponseType(typeof(SagCorrectionResultDto), 200)]
        [ProducesResponseType(400)]
        [ProducesResponseType(500)]
        public ActionResult<SagCorrectionResultDto> Correct([FromBody] SagCorrectionRequestDto request)
        {
            IList<string> errors = SagCorrectionRequestValidator.Validate(request);
            if (errors.Count > 0)
                return BadRequest(new { title = "The request is invalid.", status = 400, errors });

            SagCorrectionRequest domain = SagCorrectionMapper.ToDomain(request);
            SagCorrectionResult result = _runner.Run(domain);

            if (!result.Success)
            {
                Log.Warning("Sag correction returned a domain failure: {Message}", result.Message);
                return BadRequest(new { title = "The sag correction could not be performed.", status = 400, detail = result.Message });
            }

            return Ok(SagCorrectionMapper.ToDto(result));
        }
    }
}
