using System;
using System.Collections.Generic;
using Microsoft.AspNetCore.Mvc;
using Sperry.MxS.Core.Common.Constants.Routes.DataProvider;
using Sperry.MxS.Core.Common.Models.Ifs;
using Sperry.MxS.Core.Common.Models.Results;
using Sperry.MxS.DataProvider.Common.Interfaces;

namespace Sperry.MxS.DataProvider.Server.Controllers
{
    [Route(DataProviderRouteConstants.BaseUrl)]
    public class IfsController : Controller
    {
        private readonly ILogger _logger;
        private readonly IMxSIfsService _ifsService;

        public IfsController(ILoggerFactory loggerFactory, IMxSIfsService ifsService)
        {
            _logger = loggerFactory.CreateLogger<IfsController>();
            _ifsService = ifsService;
        }

        /// <summary>
        /// Uploads an IFS Excel file (containing the Input sheet with MWD and CI data),
        /// parses parameters and survey data, persists them to the database,
        /// and returns the IfsCalculationRequest ready for the Processor.
        /// </summary>
        [HttpPost]
        [Route(DataProviderRouteConstants.UploadIfsExcel)]
        public IActionResult UploadIfsExcel([FromForm] IFormFile file, [FromForm] Guid? sessionId = null, [FromForm] Guid? runId = null, [FromForm] Guid? wellId = null)
        {
            ResultObject<IfsUploadAndProcessResponse> result = new ();
            try
            {
                result = _ifsService.UploadIfsExcel(file, sessionId, runId, wellId);
                if (result.Success)
                {
                    return Ok(result);
                }
            }
            catch (Exception ex)
            {
                result = new ResultObject<IfsUploadAndProcessResponse>();
                var errorMsg = "Error uploading IFS Excel file";
                result.AddMessageWithException(errorMsg, ex);
                _logger.LogCritical(0, ex, errorMsg);
            }
            return BadRequest(result);
        }

        /// <summary>
        /// Returns the IFS session data shaped as an IfsCalculationRequest ready for Processor.
        /// Called internally by WebApp during the IFS workflow (Step 2).
        /// </summary>
        [HttpGet]
        [Route(DataProviderRouteConstants.GetIfsInputsForCalculation)]
        public IActionResult GetIfsInputsForCalculation([FromQuery] Guid sessionId)
        {
            var result = new ResultObject<IfsCalculationRequest>();
            try
            {
                result = _ifsService.GetIfsInputsForCalculation(sessionId);
                if (result.Success)
                {
                    return Ok(result);
                }
            }
            catch (Exception ex)
            {
                result = new ResultObject<IfsCalculationRequest>();
                var errorMsg = $"Error building IFS calculation request for session {sessionId}";
                result.AddMessageWithException(errorMsg, ex);
                _logger.LogCritical(0, ex, errorMsg);
            }
            return BadRequest(result);
        }

        /// <summary>
        /// Persists IFS calculation results (final survey + MWD reference) to the database.
        /// </summary>
        [HttpPost]
        [Route(DataProviderRouteConstants.SaveIfsResults)]
        public IActionResult SaveIfsResults([FromBody] SaveIfsResultsRequest request)
        {
            var result = new ResultObject<bool>();
            try
            {
                if (request.StoreInputData)
                {
                    result = _ifsService.SaveIfsResultsWithInputs(request);
                }
                else
                {
                    result = _ifsService.SaveIfsResults(request);
                }
                if (result.Success)
                {
                    return Ok(result);
                }
            }
            catch (Exception ex)
            {
                result = new ResultObject<bool>();
                var errorMsg = $"Error saving IFS results for session {request.SessionId}";
                result.AddMessageWithException(errorMsg, ex);
                _logger.LogCritical(0, ex, errorMsg);
            }
            return BadRequest(result);
        }

        /// <summary>
        /// Retrieves IFS sessions for a well, optionally filtered by run.
        /// </summary>
        [HttpGet]
        [Route(DataProviderRouteConstants.GetIfsSessionsByWell)]
        public IActionResult GetIfsSessionsByWell([FromQuery] Guid wellId, [FromQuery] Guid? runId)
        {
            var result = new ResultObject<List<IfsSession>>();
            try
            {
                result = _ifsService.GetIfsSessionsByWell(wellId, runId);
                if (result.Success)
                {
                    return Ok(result);
                }
            }
            catch (Exception ex)
            {
                result = new ResultObject<List<IfsSession>>();
                var errorMsg = $"Error retrieving IFS sessions for well {wellId}";
                result.AddMessageWithException(errorMsg, ex);
                _logger.LogCritical(0, ex, errorMsg);
            }
            return BadRequest(result);
        }

        /// <summary>
        /// Computes the aggregate IFS status (NA/Unapproved/Approved/Stale) for a set of wells.
        /// </summary>
        [HttpPost] 
        [Route(DataProviderRouteConstants.GetIfsStatusByWells)]
        public IActionResult GetIfsStatusByWells([FromBody] List<Guid> wellIds)
        {
            var result = new ResultObject<List<IfsWellStatus>>();
            try
            {
                result = _ifsService.GetIfsStatusByWells(wellIds);
                if (result.Success)
                {
                    return Ok(result);
                }
            }
            catch (Exception ex)
            {
                result = new ResultObject<List<IfsWellStatus>>();
                const string errorMsg = "Error retrieving IFS status for wells";
                result.AddMessageWithException(errorMsg, ex);
                _logger.LogCritical(0, ex, errorMsg);
            }
            return BadRequest(result);
        }

        /// <summary>
        /// Retrieves both IFS final survey and MWD reference survey combined for a session.
        /// </summary>
        [HttpGet]
        [Route(DataProviderRouteConstants.GetIfsResults)]
        public IActionResult GetIfsResults([FromQuery] Guid sessionId)
        {
            var result = new ResultObject<IfsResultsResponse>();
            try
            {
                result = _ifsService.GetIfsResults(sessionId);
                if (result.Success)
                {
                    return Ok(result);
                }
            }
            catch (Exception ex)
            {
                result = new ResultObject<IfsResultsResponse>();
                var errorMsg = $"Error retrieving IFS results for session {sessionId}";
                result.AddMessageWithException(errorMsg, ex);
                _logger.LogCritical(0, ex, errorMsg);
            }
            return BadRequest(result);
        }

        /// <summary>
        /// Retrieves IFS results by InSite well ID and run number.
        /// Resolves string identifiers to Guids internally, finds the session, and returns results.
        /// Used by the Agent to fetch stored results without re-processing.
        /// </summary>
        [HttpGet]
        [Route(DataProviderRouteConstants.GetIfsResultsByWell)]
        public IActionResult GetIfsResultsByWell([FromQuery] string insiteWellId, [FromQuery] string runNumber)
        {
            var result = new ResultObject<IfsResultsResponse>();
            try
            {
                if (string.IsNullOrWhiteSpace(insiteWellId))
                {
                    result.AddError("insiteWellId is required");
                    return BadRequest(result);
                }

                if (string.IsNullOrWhiteSpace(runNumber))
                {
                    result.AddError("runNumber is required");
                    return BadRequest(result);
                }

                result = _ifsService.GetIfsResultsByWell(insiteWellId, runNumber);
                if (result.Success)
                {
                    return Ok(result);
                }
            }
            catch (Exception ex)
            {
                result = new ResultObject<IfsResultsResponse>();
                var errorMsg = $"Error retrieving IFS results for well '{insiteWellId}', run '{runNumber}'";
                result.AddMessageWithException(errorMsg, ex);
                _logger.LogCritical(0, ex, errorMsg);
            }
            return BadRequest(result);
        }

        /// <summary>
        /// Creates an IFS session by validating WellName/RunNumber, resolving their IDs,
        /// and persisting the session with limit config. Returns SessionId, WellId, RunId.
        /// </summary>
        [HttpPost]
        [Route(DataProviderRouteConstants.CreateIfsSession)]
        public IActionResult CreateIfsSession([FromBody] IfsProcessRequest request)
        {
            ResultObject<IfsSessionResponse> result = new ResultObject<IfsSessionResponse>();
            try
            {
                result = _ifsService.CreateIfsSession(request);
                if (result.Success)
                {
                    return Ok(result);
                }
            }
            catch (Exception ex)
            {
                result = new ResultObject<IfsSessionResponse>();
                string errorMsg = "Error creating IFS session";
                result.AddMessageWithException(errorMsg, ex);
                _logger.LogCritical(0, ex, errorMsg);
            }
            return BadRequest(result);
        }

        /// <summary>
        /// Returns IFS session configuration data (FileName, IncDiffLimit, DepthIncrement, MinNMeas, StartDepth)
        /// for a given well and run. Each run contains one IFS session/file.
        /// </summary>
        [HttpGet]
        [Route(DataProviderRouteConstants.GetIfsSessionConfig)]
        public IActionResult GetIfsSessionConfig([FromQuery] Guid wellId, [FromQuery] Guid runId)
        {
            var result = new ResultObject<IfsSession>();
            try
            {
                result = _ifsService.GetIfsSessionConfig(wellId, runId);
                if (result.Success)
                {
                    return Ok(result);
                }
            }
            catch (Exception ex)
            {
                result = new ResultObject<IfsSession>();
                var errorMsg = $"Error retrieving IFS session config for well {wellId}, run {runId}";
                result.AddMessageWithException(errorMsg, ex);
                _logger.LogCritical(0, ex, errorMsg);
            }
            return BadRequest(result);
        }

        /// <summary>
        /// Returns lightweight well/run identifiers (UnitSystem, InsiteWellId, RunNumber, SerialNumber)
        /// resolved directly from WellId + RunId, avoiding the heavy GetThirdPartyIfsResult load.
        /// </summary>
        [HttpGet]
        [Route(DataProviderRouteConstants.GetIfsWellRunInfo)]
        public IActionResult GetIfsWellRunInfo([FromQuery] Guid wellId, [FromQuery] Guid runId)
        {
            var result = new ResultObject<IfsWellRunInfo>();
            try
            {
                result = _ifsService.GetWellRunInfo(wellId, runId);
                if (result.Success)
                {
                    return Ok(result);
                }
            }
            catch (Exception ex)
            {
                result = new ResultObject<IfsWellRunInfo>();
                var errorMsg = $"Error retrieving IFS well/run info for well {wellId}, run {runId}";
                result.AddMessageWithException(errorMsg, ex);
                _logger.LogCritical(0, ex, errorMsg);
            }
            return BadRequest(result);
        }

        /// <summary>
        /// Stores a single new IFS row (MWD or CI) from Agent realtime input,
        /// then returns the full IfsCalculationRequest built from all stored rows
        /// for that session so the caller can send it to the Processor.
        /// Handles idempotency — duplicate rows (same depth + type) are ignored.
        /// </summary>
        [HttpPost]
        [Route(DataProviderRouteConstants.StoreIfsRealtimeRow)]
        public IActionResult StoreIfsRealtimeRow([FromBody] IfsRealtimeRowRequest request, [FromQuery] bool resolveByWellId = false)
        {
            var result = new ResultObject<IfsCalculationRequest>();
            try
            {
                result = _ifsService.StoreIfsRealtimeRow(request, resolveByWellId);
                if (result.Success)
                {
                    return Ok(result);
                }
            }
            catch (Exception ex)
            {
                result = new ResultObject<IfsCalculationRequest>();
                var errorMsg = "Error processing IFS realtime row";
                result.AddMessageWithException(errorMsg, ex);
                _logger.LogCritical(0, ex, errorMsg);
            }
            return BadRequest(result);
        }

        /// <summary>
        /// Updates IFS session configuration parameters in the database.
        /// Returns the updated IfsSession entity.
        /// </summary>
        [HttpPost]
        [Route(DataProviderRouteConstants.UpdateIfsSessionConfig)]
        public IActionResult UpdateIfsSessionConfig([FromBody] IfsUpdateConfigRequest request)
        {
            var result = new ResultObject<IfsSession>();
            try
            {
                result = _ifsService.UpdateIfsSessionConfig(request);
                if (result.Success)
                {
                    return Ok(result);
                }
            }
            catch (Exception ex)
            {
                result = new ResultObject<IfsSession>();
                var errorMsg = $"Error updating IFS session config for session {request?.SessionId}";
                result.AddMessageWithException(errorMsg, ex);
                _logger.LogCritical(0, ex, errorMsg);
            }
            return BadRequest(result);
        }

        [HttpPost]
        [Route(DataProviderRouteConstants.SetIfsInputEnabled)]
        public IActionResult SetIfsInputEnabled([FromBody] List<IfsInputEnabledUpdate> updates)
        {
            var result = new ResultObject<List<IfsStaleInfo>>();
            try
            {
                if (updates == null || updates.Count == 0)
                {
                    result.AddError("At least one input update is required");
                    return BadRequest(result);
                }

                result = _ifsService.SetIfsInputEnabled(updates);
                if (result.Success)
                {
                    return Ok(result);
                }
            }
            catch (Exception ex)
            {
                result = new ResultObject<List<IfsStaleInfo>>();
                var errorMsg = "Error toggling Enabled on IFS inputs";
                result.AddMessageWithException(errorMsg, ex);
                _logger.LogCritical(0, ex, errorMsg);
            }
            return BadRequest(result);
        }

        [HttpPost]
        [Route(DataProviderRouteConstants.DeleteIfsInput)]
        public IActionResult DeleteIfsInputs([FromBody] List<Guid> inputIds)
        {
            var result = new ResultObject<List<IfsStaleInfo>>();
            try
            {
                result = _ifsService.DeleteIfsInput(inputIds);
                if (result.Success)
                    return Ok(result);
            }
            catch (Exception ex)
            {
                result.AddMessageWithException("Error deleting IFS inputs", ex);
            }
            return BadRequest(result);
        }

        [HttpPost]
        [Route(DataProviderRouteConstants.ApproveIfsSession)]
        public IActionResult ApproveIfsSession([FromQuery] Guid sessionId, [FromQuery] bool isApproved, [FromQuery] string approvedBy)
        {
            var result = new ResultObject<bool>();
            try
            {
                result = _ifsService.ApproveIfsSession(sessionId, isApproved, approvedBy);
                if (result.Success)
                    return Ok(result);
            }
            catch (Exception ex)
            {
                result.AddMessageWithException("Error updating IFS session approval", ex);
                _logger.LogCritical(0, ex, "Error updating IFS session approval");
            }
            return BadRequest(result);
        }
    }
}
