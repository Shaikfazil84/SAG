using DocumentFormat.OpenXml.Bibliography;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Sperry.MxS.Core.Common.Constants;
using Sperry.MxS.Core.Common.Constants.Routes;
using Sperry.MxS.Core.Common.Extensions;
using Sperry.MxS.Core.Common.Helpers;
using Sperry.MxS.Core.Common.Interfaces;
using Sperry.MxS.Core.Common.Models;
using Sperry.MxS.Core.Common.Models.Results;
using Sperry.MxS.WebApp.Common.Interfaces;
using Sperry.MxS.WebApp.Common.Models;

namespace Sperry.MxS.WebApp.Server.Controllers
{
    [Authorize]
    [Route(RouteMapConstants.BaseRoute)]
    public class ArchiveController : ControllerBase
    {
        private readonly ILogger _logger;
        private readonly IMxSArchiveService _archiveService;


        public ArchiveController(ILoggerFactory loggerFactory, IMxSArchiveService archiveService)
        {
            _logger = loggerFactory.CreateLogger<ArchiveController>();
            _archiveService = archiveService;
        }


        [HttpGet]
        [Route(MxSArchiveConstants.SyncObservatoryDataFromOriginalToarchive)]
        public IActionResult SyncObservatoryDataFromOriginalToarchive([FromQuery] DateTime? cutoffDate = null)
        {
            ResultObject result = new ResultObject();

            // Validate cutoff date
            DateTime archivingCutoff;
            if (cutoffDate.HasValue)
            {
                // Validate that the difference between today and cutoff date is at least 1 year (365 days)
                DateTime currentDateTime = DateTime.UtcNow;
                TimeSpan timeDifference = currentDateTime - cutoffDate.Value;

                if (timeDifference.TotalDays < 365)
                {
                    result.Success = false;
                    result.AddMessage($"Cutoff date must be at least 1 year old. Provided: {cutoffDate.Value:yyyy-MM-dd}, Current date: {currentDateTime:yyyy-MM-dd}, Days difference: {timeDifference.TotalDays:F0}");
                    _logger.LogCritical($"[WEBAPP-OBSERVATORY-SYNC] REJECTED - Cutoff date too recent, Provided: {cutoffDate.Value:yyyy-MM-dd HH:mm:ss} UTC, Current: {currentDateTime:yyyy-MM-dd HH:mm:ss} UTC, Difference: {timeDifference.TotalDays:F0} days (minimum 365 required)");
                    return BadRequest(result);
                }
                archivingCutoff = cutoffDate.Value;
            }
            else
            {
                // Default to Dec 31, 2024 if not provided
                archivingCutoff = new DateTime(2024, 12, 31, 23, 59, 59, DateTimeKind.Utc);
                _logger.LogCritical($"[WEBAPP-OBSERVATORY-SYNC] No cutoff date provided, using default: {archivingCutoff:yyyy-MM-dd HH:mm:ss} UTC");
            }

            try
            {
                _logger.LogCritical($"[WEBAPP-OBSERVATORY-SYNC] Calling archive service with cutoff: {archivingCutoff:yyyy-MM-dd HH:mm:ss} UTC");
                result = _archiveService.SyncObservatoryDataFromOriginalToarchive(archivingCutoff);
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogCritical(0, ex, $"Error on SyncDataFromOriginalToarchive with cutoff: {archivingCutoff:yyyy-MM-dd HH:mm:ss} UTC");
                result.AddException(ex);
            }
            return BadRequest(result);
        }

        [HttpGet]
        [Route(MxSArchiveConstants.MoveWellFromOriginalToArchive)]
        public IActionResult MoveWellFromOriginalToArchive([FromQuery] Guid wellId)
        {
            ResultObject result = new ResultObject();
            try
            {

                result = _archiveService.MoveWellFromOriginalToArchive(wellId);
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogCritical(0, ex, $"Error on SyncWellsFromMainDBToArchive for WellId: {wellId}");
                result.AddException(ex);
            }
            return BadRequest(result);
        }

        [HttpGet]
        [Route(MxSArchiveConstants.SyncWellsFromMainDBToArchive)]
        public IActionResult SyncWellsFromOriginalToArchive([FromQuery] DateTime? cutoffDate = null)
        {
            ResultObject result = new ResultObject();

            // Validate cutoff date
            DateTime archivingCutoff;
            if (cutoffDate.HasValue)
            {
                // Validate that the difference between today and cutoff date is at least 1 year (365 days)
                DateTime currentDateTime = DateTime.UtcNow;
                TimeSpan timeDifference = currentDateTime - cutoffDate.Value;

                if (timeDifference.TotalDays < 365)
                {
                    result.Success = false;
                    result.AddMessage($"Cutoff date must be at least 1 year old. Provided: {cutoffDate.Value:yyyy-MM-dd}, Current date: {currentDateTime:yyyy-MM-dd}, Days difference: {timeDifference.TotalDays:F0}");
                    _logger.LogCritical($"[WEBAPP-WELLS-SYNC] REJECTED - Cutoff date too recent, Provided: {cutoffDate.Value:yyyy-MM-dd HH:mm:ss} UTC, Current: {currentDateTime:yyyy-MM-dd HH:mm:ss} UTC, Difference: {timeDifference.TotalDays:F0} days (minimum 365 required)");
                    return BadRequest(result);
                }
                archivingCutoff = cutoffDate.Value;
            }
            else
            {
                // Default to Dec 31, 2024 if not provided
                archivingCutoff = new DateTime(2024, 12, 31, 23, 59, 59, DateTimeKind.Utc);
                _logger.LogCritical($"[WEBAPP-WELLS-SYNC] No cutoff date provided, using default: {archivingCutoff:yyyy-MM-dd HH:mm:ss} UTC");
            }

            try
            {
                _logger.LogCritical($"[WEBAPP-WELLS-SYNC] Calling archive service with cutoff: {archivingCutoff:yyyy-MM-dd HH:mm:ss} UTC");
                result = _archiveService.SyncWellsFromOriginalToArchive(archivingCutoff);
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogCritical(0, ex, $"Error on SyncWellsFromMainDBToArchive with cutoff: {archivingCutoff:yyyy-MM-dd HH:mm:ss} UTC");
                result.AddException(ex);
            }
            return BadRequest(result);
        }

        [HttpGet]
        [Route(MxSArchiveConstants.CheckArchiveServerVersion)]
        public IActionResult CheckArchiveServerVersion()
        {
            ResultObject<string> result = new ResultObject<string>();
            try
            {
                result = _archiveService.CheckVersion();
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogCritical(0, ex, "Error on Geting ServerVersion");
                result.AddException(ex);
            }
            return BadRequest(result);
        }
        [HttpDelete]
        [Route(MxSArchiveConstants.DeleteOBSReadingsDataInOriginal)]
        public IActionResult DeleteOBSReadingsDataInOriginal([FromQuery] DateTime? cutoffDate = null)
        {
            ResultObject result = new ResultObject();

            // Validate cutoff date
            DateTime deletionCutoff;
            if (cutoffDate.HasValue)
            {
                // Validate that the difference between today and cutoff date is at least 1 year (365 days)
                DateTime currentDateTime = DateTime.UtcNow;
                TimeSpan timeDifference = currentDateTime - cutoffDate.Value;

                if (timeDifference.TotalDays < 365)
                {
                    result.Success = false;
                    result.AddMessage($"Cutoff date must be at least 1 year old. Provided: {cutoffDate.Value:yyyy-MM-dd}, Current date: {currentDateTime:yyyy-MM-dd}, Days difference: {timeDifference.TotalDays:F0}");
                    _logger.LogCritical($"[WEBAPP-DELETE-OBS] REJECTED - Cutoff date too recent, Provided: {cutoffDate.Value:yyyy-MM-dd HH:mm:ss} UTC, Current: {currentDateTime:yyyy-MM-dd HH:mm:ss} UTC, Difference: {timeDifference.TotalDays:F0} days (minimum 365 required)");
                    return BadRequest(result);
                }
                deletionCutoff = cutoffDate.Value;
            }
            else
            {
                // Default to Dec 31, 2024 if not provided
                deletionCutoff = new DateTime(2024, 12, 31, 23, 59, 59, DateTimeKind.Utc);
                _logger.LogCritical($"[WEBAPP-DELETE-OBS] No cutoff date provided, using default: {deletionCutoff:yyyy-MM-dd HH:mm:ss} UTC");
            }

            _logger.LogCritical($"[WEBAPP-DELETE-OBS] Deleting observatory readings older than: {deletionCutoff:yyyy-MM-dd HH:mm:ss} UTC");

            try
            {
                result = _archiveService.DeleteArchiveDataInOriginal(deletionCutoff);
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogCritical(0, ex, $"Error on deleting the observatory readings with cutoff: {deletionCutoff:yyyy-MM-dd HH:mm:ss} UTC");
                result.AddException(ex);
            }
            return BadRequest(result);
        }
        [HttpDelete]
        [Route(MxSArchiveConstants.DeleteWellsInActiveDatabase)]
        public IActionResult DeleteWellsInActiveDatabase([FromQuery] DateTime? cutoffDate = null)
        {
            ResultObject result = new ResultObject();

            // Validate cutoff date
            DateTime deletionCutoff;
            if (cutoffDate.HasValue)
            {
                // Validate that the difference between today and cutoff date is at least 1 year (365 days)
                DateTime currentDateTime = DateTime.UtcNow;
                TimeSpan timeDifference = currentDateTime - cutoffDate.Value;

                if (timeDifference.TotalDays < 365)
                {
                    result.Success = false;
                    result.AddMessage($"Cutoff date must be at least 1 year old. Provided: {cutoffDate.Value:yyyy-MM-dd}, Current date: {currentDateTime:yyyy-MM-dd}, Days difference: {timeDifference.TotalDays:F0}");
                    _logger.LogCritical($"[WEBAPP-DELETE-WELLS] REJECTED - Cutoff date too recent, Provided: {cutoffDate.Value:yyyy-MM-dd HH:mm:ss} UTC, Current: {currentDateTime:yyyy-MM-dd HH:mm:ss} UTC, Difference: {timeDifference.TotalDays:F0} days (minimum 365 required)");
                    return BadRequest(result);
                }
                deletionCutoff = cutoffDate.Value;
            }
            else
            {
                // Default to Dec 31, 2024 if not provided
                deletionCutoff = new DateTime(2024, 12, 31, 23, 59, 59, DateTimeKind.Utc);
                _logger.LogCritical($"[WEBAPP-DELETE-WELLS] No cutoff date provided, using default: {deletionCutoff:yyyy-MM-dd HH:mm:ss} UTC");
            }

            _logger.LogCritical($"[WEBAPP-DELETE-WELLS] Deleting wells older than: {deletionCutoff:yyyy-MM-dd HH:mm:ss} UTC");

            try
            {
                result = _archiveService.DeleteWellsInActiveDatabase(deletionCutoff);
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogCritical(0, ex, $"Error on deleting the wells in Active Database with cutoff: {deletionCutoff:yyyy-MM-dd HH:mm:ss} UTC");
                result.AddException(ex);
            }
            return BadRequest(result);
        }

        [HttpDelete]
        [Route(MxSArchiveConstants.DeleteWellsInArchiveDatabase)]
        public IActionResult DeleteWellsInArchiveDatabase()
        {
            ResultObject result = new ResultObject();
            try
            {
                result = _archiveService.DeleteWellsInArchiveDatabase();
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogCritical(0, ex, "Error on deleting the wells in Archive Database");
                result.AddException(ex);
            }
            return BadRequest(result);
        }
        [HttpDelete]
        [Route(MxSArchiveConstants.DeleteObsReadingsInArchive)]
        public IActionResult DeleteObsReadingsInArchive()
        {
            ResultObject result = new ResultObject();
            try
            {
                result = _archiveService.DeleteObsReadingsInArchive();
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogCritical(0, ex, "Error on deleting the wells in Archive Database");
                result.AddException(ex);
            }
            return BadRequest(result);
        }

        [HttpGet]
        [Route(MxSArchiveConstants.GetArchiveWell)]
        public IActionResult GetArchiveWell([FromQuery] Guid archiveWellId)
        {
            ResultObject<byte[]> result = new ResultObject<byte[]>();
            try
            {
                result = _archiveService.GetArchiveWell(archiveWellId);
                if (result != null && result.Success)
                {
                    ResultObject<Well> resultwell = new ResultObject<Well>();
                    resultwell.Data = GZipCompression.DecompressAndDeserialize<Well>(result.Data);
                    return Ok(resultwell);
                }
            }
            catch (Exception ex)
            {
                _logger.LogCritical(ex, "Exception occured in GetArchiveWell");
                result.AddException(ex);
            }
            return BadRequest(result);
        }

        [HttpGet]
        [Route(MxSArchiveConstants.GetArchiveWellList)]
        public IActionResult GetArchiveWellList()
        {
            ResultObject<List<Well>> result = new ResultObject<List<Well>>();
            try
            {
                result = _archiveService.GetArchiveWells();
                if (result != null && result.Success)
                {
                    return Ok(result);
                }
            }
            catch (Exception ex)
            {
                _logger.LogCritical(ex, "Exception occured in GetArchiveWellList");
                result.AddException(ex);
            }
            return BadRequest(result);
        }

        [HttpGet]
        [Route(MxSArchiveConstants.GetArchiveWellCount)]
        public IActionResult GetArchiveWellCount()
        {
            ResultObject<int> result = new ResultObject<int>();
            try
            {
                result = _archiveService.GetArchiveWellCount();
                if (result != null && result.Success)
                {
                    return Ok(result);
                }
            }
            catch (Exception ex)
            {
                _logger.LogCritical(ex, "Exception occured in GetArchiveWellCount");
                result.AddException(ex);
            }
            return BadRequest(result);
        }

        [HttpPost]
        [Route(MxSArchiveConstants.SaveArchiveWell)]
        public IActionResult SaveArchiveWellToMainDB([FromBody] Guid wellId)
        {
            ResultObject<bool> result = new ResultObject<bool>();
            try
            {
                result = _archiveService.SaveArchiveWell(wellId);
                if (result.Success)
                {
                    return Ok(result);
                }
                else
                {
                    result.AddMessage("Failed to move the archived well to the main database. Please check if the well already exists in the main database");
                }
            }
            catch (Exception ex)
            {
                _logger.LogCritical(ex, "Exception occured while saving the archive well");
            }
            return BadRequest(result);
        }
    }
}
