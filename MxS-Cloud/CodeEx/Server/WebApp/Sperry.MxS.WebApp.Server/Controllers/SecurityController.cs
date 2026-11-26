using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Sperry.MxS.Core.Common.Constants.Routes;
using Sperry.MxS.Core.Common.Models.Results;
using Sperry.MxS.WebApp.Common.Interfaces;

namespace Sperry.MxS.WebApp.Server.Controllers
{
    [Authorize]
    [Route(SecurityRouteConstants.BaseRoute)]
    public class SecurityController : ControllerBase
    {
        private readonly IMxSPayloadEncryptionService _payloadEncryptionService;

        public SecurityController(IMxSPayloadEncryptionService payloadEncryptionService)
        {
            _payloadEncryptionService = payloadEncryptionService;
        }

        [HttpGet]
        [Route(SecurityRouteConstants.PublicKey)]
        public IActionResult GetPublicKey()
        {
            ResultObject<PayloadEncryptionKey> result = new ResultObject<PayloadEncryptionKey>
            {
                Data = new PayloadEncryptionKey
                {
                    Enabled = _payloadEncryptionService.IsEnabled,
                    PublicKey = _payloadEncryptionService.GetPublicKey()
                }
            };
            return Ok(result);
        }

        public class PayloadEncryptionKey
        {
            public bool Enabled { get; set; }

            public string PublicKey { get; set; }
        }
    }
}
