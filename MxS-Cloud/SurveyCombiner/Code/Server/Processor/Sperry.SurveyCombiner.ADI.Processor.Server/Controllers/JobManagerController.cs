using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Sperry.SurveyCombiner.ADI.Processor.Common.Interfaces;
using Sperry.SurveyCombiner.Core.Common.Constants;
using Sperry.SurveyCombiner.Core.Common.Models;

namespace Sperry.SurveyCombiner.ADI.Processor.Server.Controllers
{
    [Route(RouteMapConstants.JobManagerControllerRoute)]
    [ApiController]
    public class JobManagerController : ControllerBase
    {
        private readonly IJobManagerService _jobManagerService;
        public JobManagerController(IJobManagerService jobManagerService)
        {
            _jobManagerService = jobManagerService;
        }

        [HttpGet(RouteMapConstants.DatabaseWellsRoute)]
        public async Task<IActionResult> DatabaseWells([FromHeader] string databaseServerInfo)
        {
            SurveyCombinerResult<DatabaseWellsInformation> result = await _jobManagerService.DatabaseWells(databaseServerInfo);
            return result.Result != null ? Ok(result) : NotFound(result);
        }

        [HttpPost(RouteMapConstants.ProcessRoute)]
        public async Task<IActionResult> Process([FromBody] MemoryProcessPayload memoryProcessPayload)
        {
            SurveyCombinerResult<MemoryProcessResponse> result = await _jobManagerService.Process(memoryProcessPayload);
            return result.Result != null ? Ok(result) : BadRequest(result);
        }
    }
}
