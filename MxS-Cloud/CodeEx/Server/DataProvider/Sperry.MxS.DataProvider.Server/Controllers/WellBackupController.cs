using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Sperry.MxS.Core.Common.Constants;
using Sperry.MxS.Core.Common.Interfaces;
using Sperry.MxS.Core.Common.Models.Results;
using Sperry.MxS.Core.Common.Models;
using Sperry.MxS.Core.Common.Constants.Routes.DataProvider;
using Sperry.MxS.DataProvider.Common.Interfaces;
using Microsoft.Extensions.Logging;
using Microsoft.AspNetCore.Http.HttpResults;
using DocumentFormat.OpenXml.Office2016.Drawing.ChartDrawing;

namespace Sperry.MxS.DataProvider.Server.Controllers
{
    [Route(DataProviderRouteConstants.BaseUrl)]
    public class WellBackupController : ControllerBase
    {
        private readonly IMxSWellBackupService _wellBackupService;
        private readonly ILogger _logger;
        public WellBackupController(IMxSWellBackupService mxSWellBackupService, ILoggerFactory logger)
        {
            _wellBackupService = mxSWellBackupService;
            _logger = logger.CreateLogger<WellBackupController>();

        }

        [HttpPost]
        [Route(DataProviderRouteConstants.SaveWellForUndo)]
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
                _logger.LogCritical(ex, " An exception occured while try to save the well");
                result.AddException(ex);
            }
            return BadRequest(result);
        }

        [HttpGet]
        [Route(DataProviderRouteConstants.GetAllWellBackups)]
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
                _logger.LogCritical(ex, "An exception occurred while retrieving all well backups.");
                result.AddException(ex);
            }
            return BadRequest(result);
        }


        [HttpGet]
        [Route(DataProviderRouteConstants.WellDetailsBackup)]
        public IActionResult GetWellDetailsBackup(Guid wellId)
        {
            ResultObject<List<WellDetailsBackup>> result = new ResultObject<List<WellDetailsBackup>>();
            try
            {
                result = _wellBackupService.GetAllWellDetailsBackups(wellId);
                if(result!= null)
                {
                    return Ok(result);
                }
            }
            catch (Exception ex)
            {
                _logger.LogCritical(ex, "An exception occurred while retrieving WellDetailsBackup.");
                result.AddException(ex);
            }
            return BadRequest(result);
        }

        [HttpGet]
        [Route(DataProviderRouteConstants.SaveBackupWellToMain)]
        public IActionResult SaveBackupWellToMain(string userName,Guid detailId, Guid wellId)
        {
            ResultObject<bool> result = new ResultObject<bool>();
            try
            {
                result = _wellBackupService.SaveBackupWellToMain(userName, detailId, wellId);
                if (result != null)
                {
                    return Ok(result);
                }
            }
            catch (Exception ex)
            {
                _logger.LogCritical(ex, "An exception occurred while performing save undo ");
                result.AddException(ex);
            }
            return BadRequest(result);
        }
    }
}
