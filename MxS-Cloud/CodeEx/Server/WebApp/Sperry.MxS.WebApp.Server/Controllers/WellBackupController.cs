using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Sperry.MxS.Core.Common.Constants;
using Sperry.MxS.Core.Common.Constants.Routes;
using Sperry.MxS.Core.Common.Models.Results;
using Sperry.MxS.Core.Common.Models;
using Sperry.MxS.Core.Common.Interfaces;
using Sperry.MxS.WebApp.Common.Interfaces;
using System.Collections.Generic;

namespace Sperry.MxS.WebApp.Server.Controllers
{
    [Authorize]
    [Route(RouteMapConstants.BaseRoute)]
    public class WellBackupController : ControllerBase
    {
        private readonly IMxSWellBackupService _wellBackupService;
        private readonly ILogger _logger;

        public WellBackupController(IMxSWellBackupService wellBackupService,ILoggerFactory loggerFactory)
        {
            _wellBackupService = wellBackupService;
            _logger =  loggerFactory.CreateLogger<WellBackupController>();
        }

        [HttpPost]
        [Route(MxSWellBAckupConstants.SaveWellForBackup)]
        public IActionResult SaveWellForBackup([FromBody] SaveUndoPayload undoPayload)
        {
            ResultObject<bool> result = new ResultObject<bool>();
            try
            {
                result = _wellBackupService.SaveWellForBackup(undoPayload);
                if (result.Success)
                {
                    return Ok(result);
                }
            }
            catch (Exception ex)
            {
                _logger.LogCritical(ex, "An error occurred while attempting to save the well backup");
                result.AddException(ex);
            }
            return BadRequest(result);
        }


        [HttpGet]
        [Route(MxSWellBAckupConstants.GetAllWellBackups)]
        public IActionResult GetAllWellBackups()
        {
            ResultObject<List<WellBackup>> result = new ResultObject<List<WellBackup>>();
            try
            {
                result = _wellBackupService.GetAllWellBackups();
                if (result != null)
                {
                    return Ok(result);
                }
            }
            catch (Exception ex)
            {
                _logger.LogCritical(ex, "An error occurred while retrieving well backups");
                result.AddException(ex);
            }
            return BadRequest(result);
        }


        [HttpGet]
        [Route(MxSWellBAckupConstants.GetWellBackupDetails)]
        public IActionResult GetWellBackupDetails(Guid id)
        {
            ResultObject <List<WellDetailsBackup>> result = new ResultObject<List<WellDetailsBackup>>();
            try
            {
                result = _wellBackupService.GetWellBackupDetails(id);
                if (result != null)
                {
                    return Ok(result);
                }
            }
            catch (Exception ex)
            {
                _logger.LogCritical(ex, "An error occurred while retrieving well backup details");
                result.AddException(ex);
            }
            return BadRequest(result);
        }

        [HttpDelete]
        [Route(MxSWellBAckupConstants.SaveBackupWellToMain)]
        public IActionResult SaveBackupWellToMain(Guid detailId,Guid wellId)
        {
            ResultObject<bool> result = new ResultObject<bool>();
            try
            {
                result = _wellBackupService.SaveBackupWellToMain(GetAccessToken(Request),detailId,wellId);
                if(result != null)
                {
                    return Ok(result);
                }
            }
            catch (Exception ex)
            {
                _logger.LogCritical(ex, "An exception occurred while saving the well to main");
            }
            return BadRequest(result);
        }
    }
}
