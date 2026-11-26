using DocumentFormat.OpenXml.Office2016.Drawing.ChartDrawing;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using Sperry.MxS.Core.Common.Constants;
using Sperry.MxS.Core.Common.Constants.Routes.DataProvider;
using Sperry.MxS.Core.Common.Enums;
using Sperry.MxS.Core.Common.Extensions;
using Sperry.MxS.Core.Common.Helpers;
using Sperry.MxS.Core.Common.Interfaces;
using Sperry.MxS.Core.Common.Models;
using Sperry.MxS.Core.Common.Models.DTOModel;
using Sperry.MxS.Core.Common.Models.Results;
using Sperry.MxS.Core.Common.Requests;
using Sperry.MxS.DataProvider.Common.Extensions;
using Sperry.MxS.DataProvider.Common.Interfaces;


namespace Sperry.MxS.DataProvider.Server.Controllers
{
    //[Authorize]
    [Route(DataProviderRouteConstants.BaseUrl)]
    public class WellController : Controller
    {
        private readonly ILogger _logger;
        private readonly IMxSWellService _wellService;
        private readonly IMxSClientRealtimeservice _mxSClientRealtimeservice1;

        public WellController(ILoggerFactory loggerFactory, IMxSWellService wellService)
        {
            _logger = loggerFactory.CreateLogger<WellController>();
            _wellService = wellService;
            // _mxSClientRealtimeservice1 = mxSClientRealtimeservice;
        }

        [HttpPost]
        [Route(DataProviderRouteConstants.GetWells)]
        public IActionResult GetWells([FromBody] WellSearchRequest searchRequest)
        {
            ResultObject<byte[]> result = new ResultObject<byte[]>();
            try
            {
                var wells = _wellService.GetWells(searchRequest);
                if (result.Success)
                {
                    byte[] data = GZipCompression.SerializeAndCompress(wells.Data);
                    result.Data = data;
                    return Ok(result);
                }
            }
            catch (Exception ex)
            {
                result = new ResultObject<byte[]>();
                var errorMsg = "Error searching for wells";
                result.AddMessageWithException(errorMsg, ex);
                _logger.LogCritical(0, ex, errorMsg);
            }
            return BadRequest(result);
        }

        [HttpGet]
        [Route(DataProviderRouteConstants.GetWellInfo)]
        public IActionResult GetWellInfo([FromQuery] Guid wellId)
        {
            ResultObject<Well> result = new ResultObject<Well>();
            try
            {
                result = _wellService.GetWellInfo(wellId);
                if (result.Success)
                {
                    return Ok(result);
                }
            }
            catch (Exception ex)
            {
                result = new ResultObject<Well>();
                var errorMsg = $"exception getting well with id {wellId}";
                result.AddMessageWithException(errorMsg, ex);
                _logger.LogCritical(0, ex, errorMsg);
            }
            return BadRequest(result);
        }

        [HttpGet]
        [Route(DataProviderRouteConstants.GetWell)]
        public IActionResult GetWellCompressedWell([FromQuery] Guid wellId)
        {
            ResultObject<Well> result = new ResultObject<Well>();
            try
            {
                result = _wellService.GetWell(wellId);
                if (result.Success)
                {
                    byte[] data = GZipCompression.SerializeAndCompress(result.Data);
                    return Ok(data);
                }
            }
            catch (Exception ex)
            {
                result = new ResultObject<Well>();
                result.AddException(ex);
                _logger.LogCritical(0, ex, "Error on getting GetWellCompressedWell");
            }
            return BadRequest(result);
        }

        [HttpPost]
        [Route(DataProviderRouteConstants.GetWellsBasicInfos)]
        public IActionResult GetWellsBasicInfos([FromBody] List<Guid> wellIds)
        {
            ResultObject<List<Well>> result = new ResultObject<List<Well>>();
            try
            {
                result = _wellService.GetWellsInfo(wellIds);
                if (result.Success)
                {
                    return Ok(result);
                }
            }
            catch (Exception ex)
            {
                result = new ResultObject<List<Well>>();
                result.AddException(ex);
                _logger.LogCritical(0, ex, "Error on getting GetWellsBasicInfos");
            }
            return BadRequest(result);
        }

        [HttpGet]
        [Route(DataProviderRouteConstants.GetWellWithInsiteId)]
        public IActionResult GetWellWithInsiteId([FromQuery] string insiteWellId)
        {
            ResultObject<Well> result = new ResultObject<Well>();
            try
            {
                result = _wellService.GetWellWithInsiteId(insiteWellId);
                if (result.Success)
                {
                    string getWellInsite = JsonConvert.SerializeObject(result, new JsonSerializerSettings() { PreserveReferencesHandling = PreserveReferencesHandling.All });
                    return Ok(getWellInsite);  //ToDo : Doubt
                }
            }
            catch (Exception ex)
            {
                result = new ResultObject<Well>();
                result.AddException(ex);
                _logger.LogCritical(0, ex, "Error on getting GetWellWithInsiteId");
            }
            return BadRequest(result);
        }

        [HttpGet]
        [Route(DataProviderRouteConstants.ArchiveWell)]
        public IActionResult ArchiveWell([FromQuery] Guid Id, [FromQuery] string username, [FromQuery] bool isBroadcast)
        {
            ResultObject result = new ResultObject();
            try
            {
                result = _wellService.ArchiveWell(Id, username, isBroadcast: isBroadcast);
                if (result.Success)
                {
                    return Ok(result);
                }
            }
            catch (Exception ex)
            {
                result = new ResultObject();
                result.AddException(ex);
                _logger.LogCritical(0, ex, "Error on getting ArchiveWell");
            }
            return BadRequest(result);
        }

        [HttpGet]
        [Route(DataProviderRouteConstants.UnArchiveWell)]
        public IActionResult UnArchiveWell([FromQuery] Guid Id, [FromQuery] string username, [FromQuery] bool isBroadcast = false)
        {
            ResultObject result = new ResultObject();
            try
            {
                result = _wellService.UnArchiveWell(Id, username, isBroadcast: isBroadcast);
                if (result.Success)
                {
                    return Ok(result);
                }
            }
            catch (Exception ex)
            {
                result = new ResultObject();
                var errorMsg = $"exception archiving well with id {Id}";
                result.AddMessageWithException(errorMsg, ex);
                _logger.LogCritical(0, ex, errorMsg);
            }
            return BadRequest(result);
        }

        [HttpGet]
        [Route(DataProviderRouteConstants.LockWell)]
        public IActionResult LockWell([FromQuery] Guid Id, [FromQuery] string username, [FromQuery] bool isBroadcast)
        {
            ResultObject result = new ResultObject();
            try
            {
                result = _wellService.LockWell(Id, username, isBroadcast: isBroadcast);
                if (result.Success)
                {
                    return Ok(result);
                }
            }
            catch (Exception ex)
            {
                result = new ResultObject();
                result.AddException(ex);
                _logger.LogCritical(0, ex, "Error on getting LockWell");
            }
            return BadRequest(result);
        }

        [HttpGet]
        [Route(DataProviderRouteConstants.UnlockWell)]
        public IActionResult UnlockWell([FromQuery] Guid Id, [FromQuery] string username, [FromQuery] bool isBroadcast)
        {
            ResultObject result = new ResultObject();
            try
            {
                result = _wellService.UnlockWell(Id, username, isBroadcast: isBroadcast);
                if (result.Success)
                {
                    return Ok(result);
                }
            }
            catch (Exception ex)
            {
                result = new ResultObject();
                var errorMsg = $"exception getting well with id {Id}";
                result.AddMessageWithException(errorMsg, ex);
                _logger.LogCritical(0, ex, errorMsg);
            }
            return BadRequest(result);
        }

        [HttpGet]
        [Route(DataProviderRouteConstants.DeleteWell)]
        public IActionResult DeleteWell(Guid id, string username)
        {
            ResultObject result = new ResultObject();
            try
            {
                result = _wellService.DeleteWell(id, username);
                if (result.Success)
                {
                    return Ok(result);
                }
            }
            catch (Exception ex)
            {
                result = new ResultObject();
                var errorMsg = $"exception deleting well with id {id}";
                result.AddMessageWithException(errorMsg, ex);
                _logger.LogCritical(0, ex, errorMsg);
            }
            return BadRequest(result);
        }

        [HttpPost]
        [Route(DataProviderRouteConstants.ActivateLinkToInsiteWell)]
        public IActionResult ActivateLinkToInsiteWell([FromBody] LinkInsiteWellRequest request)
        {
            ResultObject<LinkInsiteWellResponse> result = new ResultObject<LinkInsiteWellResponse>();
            try
            {
                result = _wellService.ActivateLinkToInsiteWell(request);
                if (result.Success)
                {
                    return Ok(result);
                }
            }
            catch (Exception ex)
            {
                result = new ResultObject<LinkInsiteWellResponse>();
                result.AddException(ex);
                _logger.LogCritical(0, ex, "Error on getting  ActivateLinkToInsiteWell");
            }
            return BadRequest(result);
        }

        [HttpGet]
        [Route(DataProviderRouteConstants.GetWellCount)]
        public IActionResult GetWellCount()
        {
            ResultObject<int> result = new ResultObject<int>();
            try
            {
                result = _wellService.GetWellCount();
                if (result.Success)
                {
                    return Ok(result);
                }
            }
            catch (Exception ex)
            {
                result = new ResultObject<int>();
                var errorMsg = "exception getting count of wells";
                result.AddMessageWithException(errorMsg, ex);
                _logger.LogCritical(0, ex, errorMsg);
            }
            return BadRequest(result);
        }

        [HttpGet]
        [Route(DataProviderRouteConstants.GetActiveWellCount)]
        public IActionResult GetActiveWellCount()
        {
            ResultObject<int> result = new ResultObject<int>();
            try
            {
                result = _wellService.GetActiveWellCount();
                if (result.Success)
                {
                    return Ok(result);
                }
            }
            catch (Exception ex)
            {
                result = new ResultObject<int>();
                result.AddException(ex);
                _logger.LogCritical(0, ex, "Error on getting GetActiveWellCount");
            }
            return BadRequest(result);
        }

        [HttpGet]
        [Route(DataProviderRouteConstants.ForceDeleteWell)]
        public IActionResult ForceDeleteWell([FromQuery] Guid Id)
        {
            ResultObject result = new ResultObject();
            try
            {
                result = _wellService.ForceDeleteWell(Id);

                if (result.Success)
                {
                    return Ok(result);
                }
            }
            catch (Exception ex)
            {
                result = new ResultObject();
                var errorMsg = $"exception deleting well with id {Id}";
                result.AddMessageWithException(errorMsg, ex);
                _logger.LogCritical(0, ex, errorMsg);
            }
            return BadRequest(result);
        }

        [HttpPost]
        [Route(DataProviderRouteConstants.AssociateWellFor3MwdUser)]
        public IActionResult AssociateWellFor3MWDUser([FromQuery] Guid wellId)
        {
            string requestBody = new StreamReader(Request.Body).ReadToEndAsync().Result;
            AssociationFor3MWDUser associationFor3MWDUser = JsonConvert.DeserializeObject<AssociationFor3MWDUser>(requestBody);
            ResultObject result = new ResultObject();
            try
            {
                result = _wellService.AssociateWellFor3MWDUser(wellId, associationFor3MWDUser.userIds, associationFor3MWDUser.loggedInUser);
                if (result.Success)
                {
                    return Ok(result);
                }
            }
            catch (Exception ex)
            {
                result = new ResultObject();
                var errorMsg = $"exception AssociateWellFor3MWDUser {wellId}";
                result.AddMessageWithException(errorMsg, ex);
                _logger.LogCritical(0, ex, errorMsg);
            }
            return BadRequest(result);
        }

        [HttpPost]
        [Route(DataProviderRouteConstants.DeleteWellAssociationFor3MWDUser)]
        public IActionResult DeleteWellAssociationFor3MWDUser([FromQuery] Guid wellId)
        {
            string requestBody = new StreamReader(Request.Body).ReadToEndAsync().Result;
            AssociationFor3MWDUser associationFor3MWDUser = JsonConvert.DeserializeObject<AssociationFor3MWDUser>(requestBody);
            ResultObject result = new ResultObject();
            try
            {
                result = _wellService.DeleteWellAssociationFor3MWDUser(wellId, associationFor3MWDUser.userIds, associationFor3MWDUser.loggedInUser);
                if (result.Success)
                {
                    return Ok(result);
                }
            }
            catch (Exception ex)
            {
                result = new ResultObject();
                var errorMsg = $"exception DeleteWellAssociationFor3MWDUser {wellId}";
                result.AddMessageWithException(errorMsg, ex);
                _logger.LogCritical(0, ex, errorMsg);
            }
            return BadRequest(result);
        }

        [HttpGet]
        [Route(DataProviderRouteConstants.CopyWell)]
        public IActionResult CopyWell([FromQuery] Guid Id, [FromQuery] string username)
        {
            ResultObject<Well> result = new ResultObject<Well>();
            try
            {
                result = _wellService.CopyWell(Id, username);
                if (result.Success)
                {
                    return Ok(JsonConvert.SerializeObject(result)); // doubt
                }
            }
            catch (Exception ex)
            {
                result = new ResultObject<Well>();
                var errorMsg = $"exception getting well with id {Id}";
                result.AddMessageWithException(errorMsg, ex);
                _logger.LogCritical(0, ex, errorMsg);
            }
            return BadRequest(result);
        }

        [HttpPost]
        [Route(DataProviderRouteConstants.SaveWell)]
        public async Task<IActionResult> SaveWell([FromQuery] MxSSaveCallerEnum saveCaller, [FromQuery] bool broadcastWellChange, [FromQuery] Guid? sourceWellId = null)
        {
            string requestBody = new StreamReader(Request.Body).ReadToEndAsync().Result;
            JobRequest request = JsonConvert.DeserializeObject<JobRequest>(requestBody);
            Well wellData = new Well();
            ResultObject<bool> result = new ResultObject<bool>();
            try
            {
                double payloadSize = -999;
                if (request.Payload != null)
                {
                    payloadSize = request.Payload.Length;
                    wellData = GZipCompression.DecompressAndDeserialize<Well>(request.Payload);
                }
                else if (request.Files != null)
                {
                    payloadSize = request.Files.FirstOrDefault().Value.Length;
                    wellData = GZipCompression.DecompressAndDeserialize<Well>(request.Files.FirstOrDefault().Value);
                }
                _logger.LogCritical($"SaveWell - User : {wellData.LastEditedBy} - Time : {DateTime.UtcNow} - Well Id : {wellData.Id} - Well Name : {wellData.Name} - InSite WellId : {wellData.InsiteWellId} - Payload Size : {payloadSize} - SaveCaller : {saveCaller}");

                result = _wellService.SaveWell(wellData, saveCaller, broadcastWellChange, sourceWellId: sourceWellId);

                if (result.Success)
                {
                    return Ok(result);
                }
            }
            catch (AggregateException ex)
            {
                var errorMsg = $"Error saving well with name {wellData.Name}";
                result.AddError("Found invalid data while decoding.");
                _logger.LogCritical(0, ex, errorMsg);
            }
            catch (Exception ex)
            {
                result = new ResultObject<bool>();
                var errorMsg = $"Error saving well with name {wellData.Name}";
                result.AddMessageWithException(errorMsg, ex);
                _logger.LogCritical(0, ex, errorMsg);
            }

            return BadRequest(result);
        }

        [HttpPost]
        [Route(DataProviderRouteConstants.SaveWellFromTransfer)]
        public async Task<IActionResult> SaveWellFromTransfer()
        {
            string requestBody = new StreamReader(Request.Body).ReadToEndAsync().Result;
            SaveWellPayload request = JsonConvert.DeserializeObject<SaveWellPayload>(requestBody);
            ResultObject<bool> result = new ResultObject<bool>();
            Well wellData = new Well();
            try
            {
                if (request != null && request.CompressedWell != null)
                {
                    wellData = GZipCompression.DecompressAndDeserialize<Well>(request.CompressedWell);
                    result = _wellService.SaveWellFromTransfer(wellData);

                    if (result.Success)
                    {
                        return Ok(result);
                    }
                }
                else
                {
                    string message = "Error transfering the well, the well object was null";
                    result.AddError(message);
                }
            }
            catch (AggregateException ex)
            {
                var errorMsg = $"Error saving well with name {wellData.Name}";
                result.AddError("Found invalid data while decoding.");
                _logger.LogCritical(0, ex, errorMsg);
            }
            catch (Exception ex)
            {
                result = new ResultObject<bool>();
                var errorMsg = $"Error saving well with name {wellData.Name}";
                result.AddMessageWithException(errorMsg, ex);
                _logger.LogCritical(0, ex, errorMsg);
            }

            return BadRequest(result);
        }

        [HttpPost]
        [Route(DataProviderRouteConstants.UpdateWell)]
        public IActionResult UpdateWell([FromBody] UpdateWellPayload updateWellPayload)
        {
            string requestBody = new StreamReader(Request.Body).ReadToEndAsync().Result;
            //UpdateWellPayload updateWellPayload = JsonConvert.DeserializeObject<UpdateWellPayload>(requestBody);
            ResultObject<bool> result = new ResultObject<bool>();
            try
            {
                result = _wellService.UpdateWell(updateWellPayload);

                if (result.Success)
                {
                    return Ok(result);
                }
            }
            catch (AggregateException ex)
            {
                var errorMsg = $"Error saving well";
                result.AddError("Found invalid data while decoding.");
                _logger.LogCritical(0, ex, errorMsg);
            }
            catch (Exception ex)
            {
                result = new ResultObject<bool>();
                var errorMsg = $"Error saving well";
                result.AddMessageWithException(errorMsg, ex);
                _logger.LogCritical(0, ex, errorMsg);
            }

            return BadRequest(result);
        }

        [HttpPost]
        [Route(DataProviderRouteConstants.UploadWell)]
        public async Task<IActionResult> UploadWell()
        {
            string requestBody = new StreamReader(Request.Body).ReadToEndAsync().Result;
            JobRequest request = JsonConvert.DeserializeObject<JobRequest>(requestBody);
            Well wellData = new Well();

            ResultObject<Guid> result = new ResultObject<Guid>();
            try
            {
                if (request.Payload != null)
                {
                    wellData = GZipCompression.DecompressAndDeserialize<Well>(request.Payload);
                }
                else if (request.Files != null)
                {
                    wellData = GZipCompression.DecompressAndDeserialize<Well>(request.Files.FirstOrDefault().Value);
                }

                result = _wellService.UploadWell(wellData);
                if (result.Success)
                {
                    return Ok(result);
                }
            }
            catch (AggregateException ex)
            {
                var errorMsg = $"Error saving well with name {wellData.Name}";
                result.AddError("Found invalid data while decoding.");
                _logger.LogCritical(0, ex, errorMsg);
            }
            catch (Exception ex)
            {
                result = new ResultObject<Guid>();
                var errorMsg = $"Error saving well with name {wellData.Name}";
                result.AddMessageWithException(errorMsg, ex);
                _logger.LogCritical(0, ex, errorMsg);
            }

            return BadRequest(result);
        }

        [HttpGet]
        [Route(DataProviderRouteConstants.CanSaveWell)]
        public IActionResult CanSaveWell([FromQuery] Guid wellId, [FromQuery] string insiteWellId, [FromQuery] string lockedBy)
        {
            ResultObject result = new ResultObject();
            try
            {
                lockedBy ??= string.Empty;
                result = _wellService.CanSaveWell(wellId, insiteWellId, lockedBy);
                if (result.Success)
                {
                    return Ok(result);
                }
            }
            catch (Exception ex)
            {
                string errorMsg = $"Exception on CanSaveWell with well id: {wellId}";
                result.AddMessageWithException(errorMsg, ex);
                _logger.LogCritical(0, ex, errorMsg);
            }
            return BadRequest(result);
        }
    }
}
