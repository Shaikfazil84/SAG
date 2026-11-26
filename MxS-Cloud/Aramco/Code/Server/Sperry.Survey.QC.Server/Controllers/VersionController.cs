using Microsoft.AspNetCore.Mvc;
using Microsoft.VisualBasic;
using Sperry.Survey.QC.Common.Constants;

namespace Sperry.Survey.QC.Server.Controllers
{
    [Route(SurveyQCConstants.VersionControllerRoute)]
    [ApiController]
    public class VersionController : ControllerBase
    {
        private static Version? _version = null;

        public VersionController()
        {
            if (_version == null)
            {
                _version = GetType().Assembly.GetName().Version;
            }
        }

        [HttpGet]
        [Route(nameof(GetVersion))]
        public IActionResult GetVersion()
        {
            try
            {
                if (_version != null)
                    return Ok(_version.ToString());
                else
                    return BadRequest("Getting Version is failed!");
            }
            catch
            { }
            return BadRequest();
        }
    }
}
