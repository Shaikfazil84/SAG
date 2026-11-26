using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Serilog;
using Sperry.Survey.QC.Common.Constants;
using Sperry.Survey.QC.Common.Interfaces;
using Sperry.Survey.QC.Common.Models.Witsml;

namespace Sperry.Survey.QC.Server.Controllers
{
    [Route(SurveyQCConstants.WitsmlControllerRoute)]
    [ApiController]
    public class WitsmlController : ControllerBase
    {
        private readonly IWitsmlService _witsmlService;
        public WitsmlController(IWitsmlService witsmlService)
        {
            _witsmlService = witsmlService;
        }

        [HttpGet(SurveyQCConstants.GetWitsmlConfiguration)]
        public IActionResult GetWitsmlConfiguration()
        {
            try
            {
                var result = _witsmlService.GetWitsmlConfiguration();
                return Ok(result);
            }
            catch (Exception ex)
            {
                Log.Error(ex, $"Failed to retrieve WITSML configuration: {ex.Message}");
                return BadRequest(ex.Message);
            }
        }

        [HttpPost(SurveyQCConstants.UpdateWitsmlConfiguration)]
        public IActionResult UpdateWitsmlConfiguration(WitsmlConnectionInfo witsmlConnectionInfo)
        {
            try
            {
                return Ok(_witsmlService.UpdateWitsmlConfiguration(witsmlConnectionInfo));
            }
            catch (Exception ex)
            {
                Log.Error(ex, $"Failed to update WITSML configuration: {ex.Message}");
                return BadRequest(ex.Message);
            }
        }
    }
}
