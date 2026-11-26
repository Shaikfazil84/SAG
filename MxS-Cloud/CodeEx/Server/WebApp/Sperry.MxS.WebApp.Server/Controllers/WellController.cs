using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Sperry.MxS.Core.Common.Constants;
using Sperry.MxS.Core.Common.Constants.Routes;
using Sperry.MxS.Core.Common.Enums;
using Sperry.MxS.Core.Common.Extensions;
using Sperry.MxS.Core.Common.Helpers;
using Sperry.MxS.Core.Common.Models.Results;
using Sperry.MxS.Core.Common.Models.Surveys;
using Sperry.MxS.Core.Common.Models;
using Sperry.MxS.Core.Common.Requests;
using Sperry.MxS.WebApp.Common.Extensions;
using Sperry.MxS.WebApp.Common.Interfaces;
using Sperry.MxS.Core.Common.ObsoleteResponses;
using Sperry.MxS.Core.Common.Models.JsonDiff;
using Microsoft.Extensions.Logging;
using Sperry.MxS.Core.Common.Interfaces.Repositories;
using Newtonsoft.Json;
using Sperry.MxS.Core.Common.Results;

namespace Sperry.MxS.WebApp.Server.Controllers
{
    [Authorize]
    [Route(WellRouteConstants.BaseRoute)]
    public class WellController : ControllerBase
    {
        private readonly ILogger _logger;
        private readonly IMxSWellService _wellService;
        private static object _lock = new object();

        public WellController(ILoggerFactory loggerFactory, IMxSWellService wellService)
        {
            _logger = loggerFactory.CreateLogger<WellController>();
            _wellService = wellService;
        }
        
        [HttpGet]
        [Authorize]
        [Route(WellRouteConstants.GetWell)]
        public IActionResult GetWell(Guid id)
        {
            ResultObject<Byte[]> result;
            ResultObject<Well> resultWell = new();
            try
            {
                result = _wellService.GetWell(GetAccessToken(Request), id);
                if (result.Success)
                {
                    resultWell.Data = GZipCompression.DecompressAndDeserialize<Well>(result.Data);
                    return Ok(resultWell);
                }
            }
            catch (Exception ex)
            {
                result = new ResultObject<byte[]>();
                string errorMsg = $"exception getting well with id {id}";
                result.AddMessageWithException(errorMsg, ex);
                _logger.LogCritical(0, ex, errorMsg);
            }
            return BadRequest(result);
        }

        [HttpGet]
        [Authorize]
        [Route(WellRouteConstants.GetWellInfo)]
        public IActionResult GetWellInfo(Guid id)
        {
            _logger.LogCritical($"WebApp GetWellInfo - WellId : {id}");
            ResultObject<Well> result;
            try
            {
                result = _wellService.GetWellInfo(GetAccessToken(Request), id);
                if (result.Success)
                {
                    return Ok(result);
                }
            }
            catch (Exception ex)
            {
                result = new ResultObject<Well>();
                result.AddException(ex);
                _logger.LogCritical(0, ex, $"Error in GetWell with id {id}");
                return BadRequest($"Error in GetWell with id {id}. \n {result}");
            }
            return BadRequest(result);
        }

        
        [HttpPost]
        [Authorize]
        [Route(WellRouteConstants.GetWellsBasicInfos)]
        public IActionResult GetWellsBasicInfos([FromBody] List<Guid> wellIds)
        {
            ResultObject<List<Well>> result;
            try
            {
                result = _wellService.GetWellsBasicInfos(GetAccessToken(Request), wellIds);
                if (result.Success)
                {
                    return Ok(result);
                }
            }
            catch (Exception ex)
            {
                result = new ResultObject<List<Well>>();
                result.AddException(ex);
                _logger.LogCritical(0, ex, "Error in GetWellsBasicInfos");
            }
            return BadRequest(result);
        }

        [HttpGet]
        [Route(WellRouteConstants.GetCompressedWell)]
        public IActionResult GetCompressedWell(Guid id)
        {
            ResultObject<byte[]> result = new ResultObject<byte[]>();
            try
            {
                result = _wellService.GetWell(GetAccessToken(Request), id);
                if (result.Success && result.Data != null)
                {
                    _logger.LogCritical($" SaveWell WebApp - GetCompressedWell - Payload : {result.Data.Length} -  WellId : {id}");
                    return Ok(result);
                }
            }
            catch (Exception ex)
            {
                result = new ResultObject<Byte[]>();
                result.AddException(ex);
                _logger.LogCritical(0, ex, $"Error in GetWell with id {id}");
            }
            _logger.LogCritical($" SaveWell WebApp - GetCompressedWell - result is false");
            return BadRequest(result);
        }

        [HttpGet]
        [Authorize]
        [Route(WellRouteConstants.GetWellWithInsiteId)]
        public IActionResult GetWellWithInsiteId(string insitewellid)
        {
            ResultObject<Well> result;
            try
            {
                result = _wellService.GetWellWithInsiteId(GetAccessToken(Request), insitewellid);
                if (result.Success)
                {
                    return Ok(result);
                }
            }
            catch (Exception ex)
            {
                result = new ResultObject<Well>();
                result.AddException(ex);
                _logger.LogCritical(0, ex, $"Error in GetWellWithInsiteId with id {insitewellid}");
            }
            return BadRequest(result);
        }


        [HttpPost]
        [Authorize]
        [Route(WellRouteConstants.GetWells)]
        public IActionResult GetWells([FromBody] WellSearchRequest wellSearchRequest)
        {
            ResultObject<List<Well>> result  = new ResultObject<List<Well>> ();
            try
            {
                var data = _wellService.GetWells(GetAccessToken(Request), wellSearchRequest);
                if (data.Success)
                {
                    result.Data = GZipCompression.DecompressAndDeserialize<List<Well>>(data.Data);
                    return Ok(result);
                }
            }
            catch (Exception ex)
            {
                result = new ResultObject<List<Well>>();
                result.AddException(ex);
                _logger.LogCritical(0, ex, "Error searching for wells");
            }
            return BadRequest(result);
        }

        [HttpPost]
        [Authorize]
        [Route(WellRouteConstants.Wellsforclient)]
        public IActionResult GetWellsForClient([FromBody] WellSearchRequest wellSearchRequest)
        {
            ResultObject<byte[]> result;
            try
            {
                result = _wellService.GetWells(GetAccessToken(Request), wellSearchRequest);
                if (result.Success)
                {
                    return Ok(result);
                }
            }
            catch (Exception ex)
            {
                result = new ResultObject<byte[]>();
                result.AddException(ex);
                _logger.LogCritical(0, ex, "Error searching for wells");
            }
            return BadRequest(result);
        }


        [HttpGet]
        [Authorize]
        [Route(WellRouteConstants.GetAtomicTime)]
        public IActionResult GetAtomicTime()
        {

            // This method will not go to data provider.

            ResultObject<DateTime?> result;
            try
            {
                result = _wellService.GetAtomicTime(GetAccessToken(Request));
                if (result.Success)
                {
                    return Ok(result);
                }
            }
            catch (Exception ex)
            {
                result = new ResultObject<DateTime?>();
                result.AddException(ex);
                _logger.LogCritical(0, ex, "Error in GetAtomicTime");
            }
            return BadRequest(result);
        }

        
        [HttpDelete]
        [Authorize]
        [Route(WellRouteConstants.DeleteWell)]
        public IActionResult DeleteWell(Guid id)
        {
            ResultObject result;
            try
            {
                result = _wellService.DeleteWell(GetAccessToken(Request), id);
                if (result.Success)
                {
                    return Ok(result);
                }
            }
            catch (Exception ex)
            {
                result = new ResultObject();
                result.AddException(ex);
                _logger.LogCritical(0, ex, $"Error in DeleteWell with id {id}");
            }
            return BadRequest(result);
        }

       
        [HttpGet]
        [Authorize]
        [Route(WellRouteConstants.ArchiveWell)]
        public IActionResult ArchiveWell(Guid id)
        {
            ResultObject result;
            try
            {
                result = _wellService.ArchiveWell(GetAccessToken(Request), id);
                if (result.Success)
                {
                    return Ok(result);
                }
            }
            catch (Exception ex)
            {
                result = new ResultObject();
                result.AddException(ex);
                _logger.LogCritical(0, ex, $"Error in ArchiveWell with id {id}");
            }
            return BadRequest(result);
        }

      
        [HttpGet]
        [Authorize]
        [Route(WellRouteConstants.UnArchiveWell)]
        public IActionResult UnArchiveWell(Guid id)
        {
            ResultObject result;
            try
            {
                result = _wellService.UnArchiveWell(GetAccessToken(Request), id);
                if (result.Success)
                {
                    return Ok(result);
                }
            }
            catch (Exception ex)
            {
                result = new ResultObject();
                result.AddException(ex);
                _logger.LogCritical(0, ex, $"Error in UnArchiveWell with id {id}");
            }
            return BadRequest(result);
        }

        [HttpPost]
        [Authorize]
        [Route(WellRouteConstants.SaveWell)]
        public IActionResult SaveWell([FromBody] SaveWellPayload saveWellPayload)
        {
            ResultObject result;
            try
            {
                //JobRequest jobRequest = ReadFilesFromContext();
                result = _wellService.SaveWell(GetAccessToken(Request), saveWellPayload);
                if (result.Success)
                {
                    return Ok(result);
                }
            }
            catch (Exception ex)
            {
                result = new ResultObject<bool>();
                result.AddException(ex);
                _logger.LogCritical(0, ex, $"Error saving well");
            }
            return BadRequest(result);
        }
       
        [HttpPost]
        [Route(WellRouteConstants.SaveWellFromCompressedRequest)]
        public IActionResult SaveWellFromCompressedRequest([FromBody] SaveWellPayload saveWellPayload)
        {
            _logger.LogCritical($"WebApp SaveWell - LockedBy :  {saveWellPayload.LockedBy} - Time : {DateTime.UtcNow} - Well Id : {saveWellPayload.WellId} - InSite WellId : {saveWellPayload.InsiteWellId} - MergeRequired : {saveWellPayload.MergeRequired} - Payload Size : {saveWellPayload.CompressedWell.Length} - SaveCaller : {saveWellPayload.SaveFrom} ");
            ResultObject result;
            try
            {
                result = _wellService.SaveWell(GetAccessToken(Request), saveWellPayload);
                if (result.Success)
                {
                    return Ok(result);
                }
            }
            catch (Exception ex)
            {
                result = new ResultObject();
                result.AddException(ex);
                _logger.LogCritical(0, ex, $"SaveWellFromCompressedRequest- Error saving well");
            }
            return BadRequest(result);
        }

        [HttpPost]
        [Authorize]
        [Route(WellRouteConstants.SaveWellFromWellTransfer)]
        public IActionResult SaveWellFromWellTransfer([FromBody] SaveWellPayload saveWellPayload)
        {
            ResultObject result;
            try
            {
                //JobRequest jobRequest = ReadFilesFromContext();
                result = _wellService.SaveWellFromTransfer(GetAccessToken(Request), saveWellPayload);
                if (result.Success)
                {
                    return Ok(result);
                }
            }
            catch (Exception ex)
            {
                result = new ResultObject();
                result.AddException(ex);
                _logger.LogCritical(0, ex, $"SaveWellFromCompressedRequest- Error saving well");
            }
            return BadRequest(result);
        }

        
        [HttpPost]
        [Route(WellRouteConstants.UpdateWell)]
        public IActionResult UpdateWell([FromBody] UpdateWellPayload updateWellPayload)
        {
            ResultObject result;
            try
            {
                result = _wellService.UpdateWell(GetAccessToken(Request), updateWellPayload);
                if (result.Success)
                {
                    return Ok(result);
                }
            }
            catch (Exception ex)
            {
                result = new ResultObject();
                result.AddException(ex);
                _logger.LogCritical(0, ex, $"SaveWellFromCompressedRequest- Error saving well");
            }
            return BadRequest(result);
        }

       
        [HttpPost]
        [Route(WellRouteConstants.UploadWell)]
        public IActionResult UploadWell()
        {
            ResultObject result;
            try
            {
                JobRequest jobRequest = ReadFilesFromContext();
                result = _wellService.UploadWell(GetAccessToken(Request), jobRequest);
                if (result.Success)
                {
                    return Ok(result);
                }
            }
            catch (Exception ex)
            {
                result = new ResultObject<bool>();
                result.AddException(ex);
                _logger.LogCritical(0, ex, $"Error saving well");
            }
            return BadRequest(result);
        }

        
        [HttpGet]
        [Authorize]
        [Route(WellRouteConstants.LockWell)]
        public IActionResult LockWell(Guid id)
        {
            ResultObject result;
            try
            {
                result = _wellService.LockWell(GetAccessToken(Request), id);
                if (result.Success)
                {
                    return Ok(result);
                }
            }
            catch (Exception ex)
            {
                result = new ResultObject();
                result.AddException(ex);
                _logger.LogCritical(0, ex, $"Error in LockWell with id {id}");
            }
            return BadRequest(result);
        }

        
        [HttpGet]
        [Authorize]
        [Route(WellRouteConstants.UnlockWell)]
        public IActionResult UnlockWell(Guid id)
        {
            ResultObject result;
            try
            {
                result = _wellService.UnlockWell(GetAccessToken(Request), id);
                if (result.Success)
                {
                    return Ok(result);
                }
            }
            catch (Exception ex)
            {
                result = new ResultObject();
                result.AddException(ex);
                _logger.LogCritical(0, ex, $"Error in UnlockWell with id {id}");
            }
            return BadRequest(result);
        }

      
        [HttpGet]
        [Authorize]
        [Route(WellRouteConstants.CopyWell)]
        public IActionResult CopyWell(Guid id)
        {
            ResultObject<Well> result;
            try
            {
                result = _wellService.CopyWell(GetAccessToken(Request), id);
                if (result.Success)
                {
                    return Ok(result);
                }
            }
            catch (Exception ex)
            {
                result = new ResultObject<Well>();
                result.AddException(ex);
                _logger.LogCritical(0, ex, $"Error in CopyWell with id {id}");
            }
            return BadRequest(result);
        }

        
        [HttpPost]
        [Authorize]
        [Route(WellRouteConstants.SubmitSurveys)]
        public IActionResult SubmitSurveys([FromBody] SurveysSubmission submission)
        {
                ResultObject<SubmitSurveysResponse> result;
                try
                {
                    result = _wellService.SubmitSurveys(GetAccessToken(Request), submission);
                    // TODO: Kiran - For Agent we should not supposed to send BadRequest
                    //if (result.Success)
                    //{
                    //    return Ok(result);
                    //}
                }
                catch (Exception ex)
                {
                    result = new ResultObject<SubmitSurveysResponse>();
                    result.AddException(ex);
                    _logger.LogCritical(0, ex, "Error in SubmitSurveys");
                }
                return Ok(result);
            //  return BadRequest($"Error in SubmitSurveys. ");
        }

       
        [HttpPost]
        [Authorize]
        [Route(WellRouteConstants.RetrieveSurvey)]
        public IActionResult RetrieveCorrectedSurvey([FromBody] CorrectedSurveyRequest correctedSurveyRequest)
        {
            ResultObject<CorrectedSurveyResponse> result;
            try
            {
                result = _wellService.RetrieveCorrectedSurvey(GetAccessToken(Request), correctedSurveyRequest);
                if(result != null)
                {
                    return Ok(result);
                }
            }
            catch (Exception ex)
            {
                result = new ResultObject<CorrectedSurveyResponse>();
                result.AddException(ex);
                _logger.LogCritical(0, ex, "Error in RetrieveSurvey");
            }
            return BadRequest(result);
        }

       
        [HttpPost]
        [Authorize]
        [Route(WellRouteConstants.AssociateWellFor3MWDUser)]
        public IActionResult AssociateWellFor3MwdUser([FromBody] List<Guid> userIds, Guid wellId)
        {
            ResultObject result;
            try
            {
                result = _wellService.AssociateWellFor3MWDUser(GetAccessToken(Request), wellId, userIds, HttpContext.GetMxSUser());
                if (result.Success)
                {
                    return Ok(result);
                }
            }
            catch (Exception ex)
            {
                result = new ResultObject();
                result.AddException(ex);
                _logger.LogCritical(0, ex, "Error on getting AssociateWellFor3MWDUser");
            }   
            return BadRequest(result);
        }

       
        [HttpPost]
        [Authorize]
        [Route(WellRouteConstants.DeleteWellAssociationFor3MWDUser)]
        public IActionResult DeleteWellAssociationFor3MWDUser(Guid wellId, [FromBody] List<Guid> userIds)
        {
            ResultObject result;
            try
            {
                result = _wellService.DeleteWellAssociationFor3MWDUser(GetAccessToken(Request), wellId, userIds, User.Claims.GetUser());
                if (result.Success)
                {
                    return Ok(result);
                }
            }
            catch (Exception ex)
            {
                result = new ResultObject();
                result.AddException(ex);
                _logger.LogCritical(0, ex, "Error on getting DeleteWellAssociationFor3MWDUser");
            }
            return BadRequest(result);
        }

        
        [HttpPost]
        [Authorize]
        [Route(WellRouteConstants.ActivateLinkToInsiteWell)]
        public IActionResult ActivateLinkToInsiteWell([FromBody] LinkInsiteWellRequest searchRequest)
        {
            ResultObject<LinkInsiteWellResponse> result;
            try
            {
                searchRequest.UserName = RequestInfoHelper.GetEmailFromToken(RequestInfoHelper.GetTokenFromRequest(Request));
                result = _wellService.ActivateLinkToInsiteWell(GetAccessToken(Request), searchRequest);
                if (result.Success)
                {
                    return Ok(result);
                }
            }
            catch (Exception ex)
            {
                result = new ResultObject<LinkInsiteWellResponse>();
                result.AddException(ex);
                _logger.LogCritical(0, ex, "Error in ActivateLinkToInsiteWell");
            }
            return BadRequest(result);
        }



        [HttpPost]
        [Authorize]
        [Route(WellRouteConstants.SubmitSurveysFromAgent)]
        public IActionResult SubmitSurveysFromAgent([FromBody] byte[] submission)
        {
            ResultObject<SubmitSurveysResponse> result;
            try
            {
                result = _wellService.SubmitSurveysFromAgent(GetAccessToken(Request), submission);
            }
            catch (Exception ex)
            {
                result = new ResultObject<SubmitSurveysResponse>();
                result.AddException(ex);
                _logger.LogCritical(0, ex, "Error in SubmitSurveys");
            }
            return Ok(result);
            //  return BadRequest($"Error in SubmitSurveys. ");
        }


        [HttpPost]
        [Authorize]
        [Route(WellRouteConstants.RetrieveCorrectedSurveyFromAgent)]
        public IActionResult RetrieveCorrectedSurveyFromAgent([FromBody] byte[] correctedSurveyRequest)
        {
            ResultObject<CorrectedSurveyResponse> result;
            try
            {
                result = _wellService.RetrieveCorrectedSurveyFromAgent(GetAccessToken(Request), correctedSurveyRequest);
                if (result != null)
                {
                    return Ok(result);
                }
            }
            catch (Exception ex)
            {
                result = new ResultObject<CorrectedSurveyResponse>();
                result.AddException(ex);
                _logger.LogCritical(0, ex, "Error in RetrieveSurvey");
            }
            return BadRequest(result);
        }

        [HttpGet]
        [Authorize]
        [Route(WellRouteConstants.RigTimeOffsetForSolution)]
        public IActionResult RigTimeOffsetForSolution(string timeOffset, bool flag)
        {
            ResultObject<RigTimeResponse> result = new ResultObject<RigTimeResponse>();
            try
            {
                RigTimeResponse rigTime = _wellService.RigTimeOffsetForSolution(timeOffset, flag);
                if (rigTime != null)
                {
                    result.Data = rigTime;
                    return Ok(result);
                }
                else
                {
                    result.Data = null;
                }
            }
            catch (Exception ex)
            {
                result.AddException(ex);
                _logger.LogCritical(0, ex, $"Error in RigTimeOffsetForSolution");
            }
            return BadRequest(result);
        }

        private JobRequest ReadFilesFromContext()
        {
            JobRequest request = new JobRequest();
            if (Request.Form.Files.Count > 0)
            {
                foreach (IFormFile streamFile in Request.Form.Files)
                {
                    if (streamFile != null)
                    {
                        using (MemoryStream memoryStream = new MemoryStream())
                        {
                            streamFile.OpenReadStream();
                            streamFile.CopyTo(memoryStream);
                            request.Files.Add(streamFile.Name, memoryStream.ToArray());
                        }
                    }
                }
            }

            return request;
        }
    }
}
