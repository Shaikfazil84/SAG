using Microsoft.AspNetCore.Mvc;
using System;

namespace Sperry.Survey.QC.Witsml.Server.Controllers
{
    [Route("api/v1/[controller]")]
    [ApiController]
    public class VersionController
    {
        private static Version _version = null;

        public VersionController()
        {
            if (_version == null)
            {
                _version = GetType().Assembly.GetName().Version;
            }
        }

        [HttpGet]
        [Route(nameof(GetVersion))]
        public string GetVersion()
        {
            try
            {
                if (_version != null)
                    return _version.ToString();
                else
                    return "Getting Version is failed!";
            }
            catch
            { }
            return "Getting Version is failed!";
        }
    }
}
