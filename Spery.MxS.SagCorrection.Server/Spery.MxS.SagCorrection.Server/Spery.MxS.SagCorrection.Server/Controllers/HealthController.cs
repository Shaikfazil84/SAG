using System;
using Microsoft.AspNetCore.Mvc;

namespace Spery.MxS.SagCorrection.Server.Controllers
{
    /// <summary>Liveness/readiness endpoint. Also reports the process bitness, which is a hard
    /// requirement for the Regulus (MATLAB/MWArray) calculation path.</summary>
    [Route("api/[controller]")]
    [ApiController]
    public class HealthController : ControllerBase
    {
        [HttpGet]
        public IActionResult Get()
        {
            return Ok(new
            {
                status = "ok",
                is64BitProcess = Environment.Is64BitProcess,
                regulusRequiresMatlabRuntime = "R2023b",
                note = Environment.Is64BitProcess
                    ? "Process is x64; mechanical tools run anywhere, Regulus additionally needs the MATLAB Runtime installed."
                    : "WARNING: process is not x64; the Regulus/MATLAB calculation path will fail.",
            });
        }
    }
}
