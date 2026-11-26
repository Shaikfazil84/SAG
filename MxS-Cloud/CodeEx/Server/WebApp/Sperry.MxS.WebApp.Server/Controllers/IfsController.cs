using System;
using System.Collections.Generic;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Sperry.MxS.Core.Common.Constants.Routes;
using Sperry.MxS.Core.Common.Models.Ifs;
using Sperry.MxS.Core.Common.Models.Results;
using Sperry.MxS.WebApp.Common.Interfaces;

namespace Sperry.MxS.WebApp.Server.Controllers
{
    [Authorize]
    [Route(IfsRouteConstants.BaseRoute)]
    public class IfsController : ControllerBase
    {
        private readonly ILogger _logger;
        private readonly IMxSIfsService _ifsService;

        public IfsController(IMxSIfsService ifsService, ILoggerFactory loggerFactory)
        {
            _logger = loggerFactory.CreateLogger<IfsController>();
            _ifsService = ifsService;
        }

        /// <summary>
        /// Upload IFS Excel, optionally merge with existing session inputs,
        /// deduplicate based on TimeDate + Depth, sort, and return the result.
        /// Does not persist the merged data.
        /// </summary>
        [HttpPost]
        [Route(IfsRouteConstants.UploadAndProcessIfs)]
        public IActionResult UploadAndProcessIfs(IFormFile file, [FromForm] Guid? sessionId = null, [FromForm] Guid? runId = null, [FromForm] Guid? wellId = null)
        {
            var result = new ResultObject<IfsUploadAndProcessResponse>();
            try
            {
                if (file == null || file.Length == 0)
                {
                    result.AddError("No file uploaded or file is empty");
                    return BadRequest(result);
                }

                result = _ifsService.UploadAndProcessIfs(GetAccessToken(Request), file, sessionId, runId, wellId);
                if (result.Success && result.Data != null)
                {
                    return Ok(result);
                }
            }
            catch (Exception ex)
            {
                result.AddException(ex);
                _logger.LogCritical(0, ex, "Error in IFS upload and process workflow");
            }
            return BadRequest(result);
        }

        /// <summary>
        /// New IFS API: Accepts MWD/CI data, well info (WellName, RunNumber, RecordName),
        /// and limit config as JSON. Validates well/run, creates session, runs calculation,
        /// and persists results. When StoreInputData is true, the raw input data is also saved.
        /// </summary>
        [HttpPost]
        [Route(IfsRouteConstants.ProcessIfs)]
        public IActionResult ProcessIfs([FromBody] IfsProcessRequest request)
        {
            ResultObject<IfsCalculationResponse> result = new ResultObject<IfsCalculationResponse>();
            try
            {
                if (request == null)
                {
                    result.AddError("Request body is required");
                    return BadRequest(result);
                }

                if (request.Inputs == null)
                {
                    result.AddError("Inputs are required");
                    return BadRequest(result);
                }


                if (string.IsNullOrWhiteSpace(request.WellInfo?.RunNumber))
                {
                    result.AddError("RunNumber is required");
                    return BadRequest(result);
                }

                if (string.IsNullOrWhiteSpace(request.WellInfo?.InsiteWellId) && !request.WellInfo.WellId.HasValue)
                {
                    result.AddError("Either InsiteWellId or WellId is required");
                    return BadRequest(result);
                }

                result = _ifsService.ProcessIfs(GetAccessToken(Request), request);
                if (result.Success)
                {
                    return Ok(result);
                }
            }
            catch (Exception ex)
            {
                result.AddException(ex);
                _logger.LogCritical(0, ex, "Error in IFS ProcessIfs workflow");
            }
            return BadRequest(result);
        }

        /// <summary>
        /// External User IFS submit: accepts the parsed preview grid (columns + selected rows)
        /// plus well/run identifiers. Runs validation and unit conversion, builds the ProcessIfs
        /// payload and processes it server-side (mirrors ThirdPartySubmitSurveys).
        /// </summary>
        [HttpPost]
        [Route(IfsRouteConstants.SubmitIfsSurveys)]
        public IActionResult SubmitIfsSurveys([FromBody] IfsSubmitSurveysRequest request)
        {
            ResultObject<IfsCalculationResponse> result = new ResultObject<IfsCalculationResponse>();
            try
            {
                if (request == null || request.ImportGridData == null)
                {
                    result.AddError("Request body is required");
                    return BadRequest(result);
                }

                result = _ifsService.SubmitIfsSurveys(GetAccessToken(Request), request);
                if (result.Success)
                {
                    return Ok(result);
                }
            }
            catch (Exception ex)
            {
                result.AddException(ex);
                _logger.LogCritical(0, ex, "Error in IFS SubmitIfsSurveys workflow");
            }
            return BadRequest(result);
        }

        /// <summary>
        /// Internal User IFS submit: accepts the selected upload rows plus WellId + RunId.
        /// Runs validation and unit conversion, builds the ProcessIfs payload and processes it server-side.
        /// </summary>
        [HttpPost]
        [Route(IfsRouteConstants.SubmitIfsUploadRows)]
        public IActionResult SubmitIfsUploadRows([FromBody] IfsSubmitUploadRowsRequest request)
        {
            ResultObject<IfsCalculationResponse> result = new ResultObject<IfsCalculationResponse>();
            try
            {
                if (request == null || request.Rows == null)
                {
                    result.AddError("Request body is required");
                    return BadRequest(result);
                }

                result = _ifsService.SubmitIfsUploadRows(GetAccessToken(Request), request);
                if (result.Success)
                {
                    return Ok(result);
                }
            }
            catch (Exception ex)
            {
                result.AddException(ex);
                _logger.LogCritical(0, ex, "Error in IFS SubmitIfsUploadRows workflow");
            }
            return BadRequest(result);
        }

        /// <summary>
        /// Retrieve both IFS final survey and MWD reference survey combined for a session.
        /// Returns a single response with both datasets.
        /// </summary>
        [HttpGet]
        [Route(IfsRouteConstants.GetIfsResults)]
        public IActionResult GetIfsResults([FromQuery] Guid sessionId)
        {
            var result = new ResultObject<IfsResultsResponse>();
            try
            {
                result = _ifsService.GetIfsResults(GetAccessToken(Request), sessionId);
                if (result.Success)
                {
                    return Ok(result);
                }
            }
            catch (Exception ex)
            {
                result.AddException(ex);
                _logger.LogCritical(0, ex, "Error retrieving IFS results for session {SessionId}", sessionId);
            }
            return BadRequest(result);
        }

        /// <summary>
        /// Retrieve IFS results by InSite well ID and run number.
        /// Used by the Agent to fetch stored results without re-processing.
        /// </summary>
        [HttpGet]
        [Route(IfsRouteConstants.GetIfsResultsByWell)]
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

                result = _ifsService.GetIfsResultsByWell(GetAccessToken(Request), insiteWellId, runNumber);
                if (result.Success)
                {
                    return Ok(result);
                }
            }
            catch (Exception ex)
            {
                result.AddException(ex);
                _logger.LogCritical(0, ex, "Error retrieving IFS results for well '{InsiteWellId}', run '{RunNumber}'", insiteWellId, runNumber);
            }
            return BadRequest(result);
        }

        /// <summary>
        /// Retrieve IFS sessions for a well, optionally filtered by run.
        /// </summary>
        [HttpGet]
        [Route(IfsRouteConstants.GetIfsSessionsByWell)]
        public IActionResult GetIfsSessionsByWell([FromQuery] Guid wellId, [FromQuery] Guid? runId)
        {
            var result = new ResultObject<List<IfsSession>>();
            try
            {
                result = _ifsService.GetIfsSessionsByWell(GetAccessToken(Request), wellId, runId);
                if (result.Success)
                {
                    return Ok(result);
                }
            }
            catch (Exception ex)
            {
                result.AddException(ex);
                _logger.LogCritical(0, ex, "Error retrieving IFS sessions for well {WellId}", wellId);
            }
            return BadRequest(result);
        }

        /// <summary>
        /// Returns the aggregate IFS status (NA/Unapproved/Approved/Stale) for a set of wells (dashboard indicator).
        /// </summary>
        [HttpPost]
        [Route(IfsRouteConstants.GetIfsStatusByWells)]
        public IActionResult GetIfsStatusByWells([FromBody] List<Guid> wellIds)
        {
            var result = new ResultObject<List<IfsWellStatus>>();
            try
            {
                result = _ifsService.GetIfsStatusByWells(GetAccessToken(Request), wellIds);
                if (result.Success)
                {
                    return Ok(result);
                }
            }
            catch (Exception ex)
            {
                result.AddException(ex);
                _logger.LogCritical(0, ex, "Error retrieving IFS status for wells");
            }
            return BadRequest(result);
        }


        [HttpGet]
        [Route(IfsRouteConstants.GetIfsSessionConfig)]
        public IActionResult GetIfsSessionConfig([FromQuery] Guid wellId, [FromQuery] Guid runId)
        {
            var result = new ResultObject<IfsSession>();
            try
            {
                result = _ifsService.GetIfsSessionConfig(GetAccessToken(Request), wellId, runId);
                if (result.Success)
                {
                    return Ok(result);
                }
            }
            catch (Exception ex)
            {
                result.AddException(ex);
                _logger.LogCritical(0, ex, "Error retrieving IFS session config for well {WellId}, run {RunId}", wellId, runId);
            }
            return BadRequest(result);
        }

        /// <summary>
        /// Realtime IFS processing endpoint: Accepts a single new MWD or CI row from the Agent.
        /// The row is stored in DataProvider, all existing rows are aggregated from DB,
        /// the full dataset is sent to Processor for calculation, results are persisted,
        /// and SignalR broadcasts notify connected clients.
        /// </summary>
        [HttpPost]
        [Route(IfsRouteConstants.ProcessRealtimeIfsRow)]
        public IActionResult ProcessRealtimeIfsRow([FromBody] IfsRealtimeRowRequest request)
        {
            ResultObject<IfsCalculationResponse> result = new ResultObject<IfsCalculationResponse>();
            try
            {
                if (request == null)
                {
                    result.AddError("Request body is required");
                    return BadRequest(result);
                }

                if (string.IsNullOrWhiteSpace(request.WellInfo?.InsiteWellId))
                {
                    result.AddError("InsiteWellId is required");
                    return BadRequest(result);
                }

                if (string.IsNullOrWhiteSpace(request.WellInfo?.RunNumber))
                {
                    result.AddError("RunNumber is required");
                    return BadRequest(result);
                }

                if (request.LimitConfig == null)
                {
                    result.AddError("LimitConfig is required");
                    return BadRequest(result);
                }

                result = _ifsService.ProcessRealtimeIfsRow(GetAccessToken(Request), request);
                if (result.Success && result.Data != null)
                {
                    return Ok(result);
                }
            }
            catch (Exception ex)
            {
                result.AddException(ex);
                _logger.LogCritical(0, ex, "Error in IFS ProcessRealtimeIfsRow workflow");
            }
            return BadRequest(result);
        }

        /// <summary>
        /// Updates IFS session config (IncDiffLimit, DepthIncrement, MinNMeas, StartDepth, TieMWD)
        /// in both MS-SQL and InSite, then re-processes IFS with the updated parameters.
        /// Returns the new calculation response.
        /// </summary>
        [HttpPost]
        [Route(IfsRouteConstants.UpdateIfsSessionConfig)]
        public IActionResult UpdateIfsSessionConfig([FromBody] IfsUpdateConfigRequest request)
        {
            ResultObject<IfsCalculationResponse> result = new ResultObject<IfsCalculationResponse>();
            try
            {
                if (request == null)
                {
                    result.AddError("Request body is required");
                    return BadRequest(result);
                }

                if (request.SessionId == Guid.Empty)
                {
                    result.AddError("SessionId is required");
                    return BadRequest(result);
                }

                result = _ifsService.UpdateIfsSessionConfig(GetAccessToken(Request), request);
                if (result.Success)
                {
                    return Ok(result);
                }
            }
            catch (Exception ex)
            {
                result.AddException(ex);
                _logger.LogCritical(0, ex, "Error in IFS UpdateIfsSessionConfig for session {SessionId}", request?.SessionId);
            }
            return BadRequest(result);
        }

        /// <summary>
        /// Re-processes IFS for the given session using current raw surveys from DB.
        /// Called after raw survey edit/delete to update IFS results tables and UI.
        /// Does not modify raw survey data — only re-runs IFS calculation and updates IFS results.
        /// </summary>
        [HttpPost]
        [Route(IfsRouteConstants.ReprocessIfs)]
        public IActionResult ReprocessIfs([FromQuery] Guid sessionId)
        {
            ResultObject<IfsCalculationResponse> result = new ResultObject<IfsCalculationResponse>();
            try
            {
                if (sessionId == Guid.Empty)
                {
                    result.AddError("SessionId is required");
                    return BadRequest(result);
                }

                result = _ifsService.ReprocessIfs(GetAccessToken(Request), sessionId);
                if (result.Success)
                {
                    return Ok(result);
                }
            }
            catch (Exception ex)
            {
                result.AddException(ex);
                _logger.LogCritical(0, ex, "Error in IFS ReprocessIfs for session {SessionId}", sessionId);
            }
            return BadRequest(result);
        }

        [HttpPost]
        [Route(IfsRouteConstants.SetIfsInputEnabled)]
        public IActionResult SetIfsInputEnabled([FromBody] List<IfsInputEnabledUpdate> updates)
        {
            ResultObject<bool> result = new ResultObject<bool>();
            try
            {
                if (updates == null || updates.Count == 0)
                {
                    result.AddError("At least one input update is required");
                    return BadRequest(result);
                }

                result = _ifsService.SetIfsInputEnabled(GetAccessToken(Request), updates);
                if (result.Success)
                {
                    return Ok(result);
                }
            }
            catch (Exception ex)
            {
                result.AddException(ex);
                _logger.LogCritical(0, ex, "Error in IFS SetIfsInputEnabled");
            }
            return BadRequest(result);
        }
        [HttpPost]
        [Route(IfsRouteConstants.DeleteIfsInput)]
        public IActionResult DeleteIfsInputs([FromBody] List<Guid> inputIds)
        {
            var result = new ResultObject<bool>();
            try
            {
                result = _ifsService.DeleteIfsInputs(GetAccessToken(Request), inputIds);
                if (result.Success)
                    return Ok(result);
            }
            catch (Exception ex)
            {
                result.AddException(ex);
                _logger.LogCritical(0, ex, "Error in IFS DeleteIfsInputs");
            }
            return BadRequest(result);
        }

        [HttpPost]
        [Route(IfsRouteConstants.ApproveIfsSession)]
        public IActionResult ApproveIfsSession([FromQuery] Guid sessionId, [FromQuery] bool isApproved, [FromQuery] Guid wellId)
        {
            var result = new ResultObject<bool>();
            try
            {
                string approvedBy = Request.HttpContext?.User?.Identity?.Name ?? "";
                result = _ifsService.ApproveIfsSession(GetAccessToken(Request), sessionId, isApproved, approvedBy, wellId);
                if (result.Success)
                    return Ok(result);
            }
            catch (Exception ex)
            {
                result.AddException(ex);
                _logger.LogCritical(0, ex, "Error in IFS ApproveIfsSession");
            }
            return BadRequest(result);
        }
    }
}
