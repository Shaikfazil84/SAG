using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Data;
using System.Text.RegularExpressions;
using Sperry.MxS.Core.Common.Constants;
using Sperry.MxS.Core.Common.Constants.Routes;
using Sperry.MxS.Core.Common.Models.Admin;
using Sperry.MxS.Core.Common.Models.Results;
using Sperry.MxS.Core.Common.Models.ASA;
using Sperry.MxS.Core.Common.Models.Odisseus;
using Sperry.MxS.Core.Common.Models;
using Sperry.MxS.Core.Common.Models.Configurations;
using Sperry.MxS.Core.Common.Requests;
using Sperry.MxS.WebApp.Common.Interfaces;
using Sperry.MxS.Core.Common.Models.CustomerReport;
using Sperry.MxS.WebApp.Common.Helpers;
using Azure.Core;
using Microsoft.Extensions.Logging;
using Sperry.MxS.Core.Common.Interfaces.Repositories;
using Sperry.MxS.Core.Common.Utilities;
using Sperry.MxS.Core.Common.Helpers;

namespace Sperry.MxS.WebApp.Server.Controllers
{
    [Authorize]
    [Route(AdminRouteConstants.BaseRoute)]
    public class AdminController : ControllerBase
    {
        private readonly ILogger _logAdmin;
        private readonly MonitorConfig _monitorConfig;
        private readonly IMxSOdisseusToolCodeService _odisseusToolCodeService;
        private readonly ILogger _logOdisseusToolCode;
        private readonly IMxSASAService _aSAService;
        private readonly ILogger _logASA;
        private readonly IMxSBgsWebsiteService _bgsWebsiteService;
        private readonly IMxSBackupService _backupService;
        private readonly IMxSObservatoryService _observatoryService;
        private readonly ILogger _logObservatory;
        private readonly ILogger _logBGS;
        private readonly IMxSWellService _wellService;
        private readonly IMxSHealthMoniterService _healthMoniterService;
        private readonly IMxSQueryService _executeQuery;
        private readonly IMxSCustomerReportService _customerReportService;
        private readonly ILogger _logCustReport;
        private readonly IMxSPayloadEncryptionService _payloadEncryptionService;


        public AdminController(ILoggerFactory loggerFactory, IMxSBackupService backupService, IMxSHealthMoniterService healthMoniterService, ILoggerFactory logBGS, IMxSQueryService executeQuery, IMxSOdisseusToolCodeService odisseusToolCodeService, ILoggerFactory logObservatory, ILoggerFactory logOdisseusToolCode, IMxSASAService aSAService, IMxSBgsWebsiteService bgsWebsiteService, ILoggerFactory logASA, IMxSWellService wellService, IMxSObservatoryService observatoryService, IMxSCustomerReportService customerReportService, ILoggerFactory logCustReport, IMxSPayloadEncryptionService payloadEncryptionService)
        {
            _logAdmin = loggerFactory.CreateLogger<AdminController>();
            _odisseusToolCodeService = odisseusToolCodeService;
            _logASA = logASA.CreateLogger<ASAController>();
            _observatoryService = observatoryService;
            _aSAService = aSAService;
            _logOdisseusToolCode = logOdisseusToolCode.CreateLogger<OdisseusToolCodeController>();
            _bgsWebsiteService = bgsWebsiteService;
            _backupService = backupService;
            _logObservatory = logObservatory.CreateLogger<ObservatoryController>();
            _wellService = wellService;
            _logBGS = logBGS.CreateLogger<BGSWaypointController>();
            _healthMoniterService = healthMoniterService;
            _executeQuery = executeQuery;
            _customerReportService = customerReportService;
            _logCustReport = logCustReport.CreateLogger<CustomerReportController>();
            _payloadEncryptionService = payloadEncryptionService;
        }

        #region ToolCode

        [HttpPut]
        [Route(AdminRouteConstants.UploadToolCodeContents)]
        public IActionResult UploadToolCode(string fileid)
        {
            ResultObject<Guid> result;
            try
            {
                // TODO: Asha - Need to move this to DataProvider
                var file = _odisseusToolCodeService.GetFilefromRequest(Request);
                if (file != null)
                {
                    result = _odisseusToolCodeService.UploadToolCode(GetAccessToken(Request), new OdisseusToolCodeData() { Data = file.Item2 });
                    if (result.Success)
                    {
                        return Ok(result);
                    }
                }
                else
                {
                    result = new ResultObject<Guid>();
                    result.AddMessage("No file to upload");
                }
            }
            catch (Exception ex)
            {
                result = new ResultObject<Guid>();
                result.AddException(ex);
                _logOdisseusToolCode.LogCritical(0, ex, "Error on uploading toolCode template");
            }
            return BadRequest(result);
        }

        #endregion

        #region ASAGlobal

        [HttpGet]
        [Route(AdminRouteConstants.AsaGlobalRule)]
        public IActionResult GetGlobalRulesWithId(Guid id)
        {
            ResultObject<ASAGlobalRule> result;
            try
            {
                result = _aSAService.GetASAGlobalRule(GetAccessToken(Request), id);
                if (result.Success)
                {
                    return Ok(result);
                }
            }
            catch (Exception ex)
            {
                result = new ResultObject<ASAGlobalRule>();
                result.AddException(ex);
                _logASA.LogCritical(0, ex, "Error on getting GloablRules");
            }
            return BadRequest(result);
        }

        [HttpGet]
        [Route(AdminRouteConstants.GetAsaGlobalRulesWithId)]
        public IActionResult GetGlobalRulesWithId()
        {
            ResultObject<List<ASAGlobalRule>> result;
            try
            {
                result = _aSAService.GetASAGlobalRulesWithId(GetAccessToken(Request));
                if (result.Success)
                {
                    return Ok(result);
                }
            }
            catch (Exception ex)
            {
                result = new ResultObject<List<ASAGlobalRule>>();
                result.AddException(ex);
                _logASA.LogCritical(0, ex, "Error on geittng GloablRules");
            }
            return BadRequest(result);
        }

        [HttpGet]
        [Route(AdminRouteConstants.GetASAPreConditonRules)]
        public IActionResult GetPreCondtionRules()
        {
            ResultObject<List<ASAGlobalPreConditionRule>> result;
            try
            {
                result = _aSAService.GetASAPreConditonRules(GetAccessToken(Request));
                if (result.Success)
                {
                    return Ok(result);
                }
            }
            catch (Exception ex)
            {
                result = new ResultObject<List<ASAGlobalPreConditionRule>>();
                result.AddException(ex);
                _logASA.LogCritical(0, ex, "Error on getting PreConditionRules");
            }
            return BadRequest(result);
        }

        [HttpGet]
        [Route(AdminRouteConstants.ASAGlobalPreConditionRule)]
        public IActionResult GetPreCondtionRules(Guid id)
        {
            ResultObject<ASAGlobalPreConditionRule> result;
            try
            {
                result = _aSAService.GetASAPreConditonRule(GetAccessToken(Request), id);
                if (result.Success)
                {
                    return Ok(result);
                }
            }
            catch (Exception ex)
            {
                result = new ResultObject<ASAGlobalPreConditionRule>();
                result.AddException(ex);
                _logASA.LogCritical(0, ex, "Error on getting PreConditionRule");
            }
            return BadRequest(result);
        }

        [HttpPut]
        [Route(AdminRouteConstants.AddASAGlobalRule)]
        public IActionResult AddAsaGlobalRule([FromBody] ASAGlobalRule globalRule)
        {
            ResultObject<Guid> result;
            try
            {
                result = _aSAService.AddASAGlobalRule(GetAccessToken(Request), globalRule);
                if (result.Success)
                {
                    return Ok(result);
                }
            }
            catch (Exception ex)
            {
                result = new ResultObject<Guid>();
                result.AddException(ex);
                _logASA.LogCritical(0, ex, "Error on adding GloablRule");
            }
            return BadRequest(result);
        }

        [HttpPut]
        [Route(AdminRouteConstants.AddASAGlobalPreConditionRule)]
        public IActionResult AddAsaGlobalPreConditionRule([FromBody] ASAGlobalPreConditionRule globalPreConditonRule)
        {
            ResultObject<Guid> result;
            try
            {
                result = _aSAService.AddASAGlobalPreConditionRule(GetAccessToken(Request), globalPreConditonRule);
                if (result.Success)
                {
                    return Ok(result);
                }
            }
            catch (Exception ex)
            {
                result = new ResultObject<Guid>();
                result.AddException(ex);
                _logASA.LogCritical(0, ex, "Error on adding GloablRule");
            }
            return BadRequest(result);
        }

        [HttpDelete]
        [Route(AdminRouteConstants.ASAGlobalRule)]
        public IActionResult DeleteASAGlobalRule(Guid id)
        {
            ResultObject result;
            try
            {
                result = _aSAService.DeleteASAGlobalRule(GetAccessToken(Request), id);
                if (result.Success)
                {
                    return Ok(result);
                }
            }
            catch (Exception ex)
            {
                result = new ResultObject();
                result.AddException(ex);
                _logASA.LogCritical(0, ex, "Error on deleting GloablRule");
            }
            return BadRequest(result);
        }

        [HttpDelete]
        [Route(AdminRouteConstants.ASAGlobalPreConditionRule)]
        public IActionResult DeleteAsaGlobalPreConditionRule(Guid id)
        {
            ResultObject result;
            try
            {
                result = _aSAService.DeleteASAGlobalPreConditionRule(GetAccessToken(Request), id);
                if (result.Success)
                {
                    return Ok(result);
                }
            }
            catch (Exception ex)
            {
                result = new ResultObject();
                result.AddException(ex);
                _logASA.LogCritical(0, ex, "Error on deleting GloablRule");
            }
            return BadRequest(result);
        }

        #endregion

        #region BgsWebsite Controller

        [HttpGet]
        [Route(AdminRouteConstants.GetBgsWebsites)]
        public IActionResult GetAllBgsWebsiteInfo()
        {
            ResultObject<List<BGSWebsiteInfo>> result;
            try
            {
                result = _bgsWebsiteService.GetAllBgsWebsiteInfo(GetAccessToken(Request));
                if (result.Success)
                {
                    return Ok(result);
                }
            }
            catch (Exception ex)
            {
                result = new ResultObject<List<BGSWebsiteInfo>>();
                result.AddException(ex);
                _logAdmin.LogCritical(0, ex, "Error on GetBgsWebsiteInfo");
            }
            return BadRequest(result);
        }

        [HttpGet]
        [Route(AdminRouteConstants.BgsWebsite)]
        public IActionResult GetBgsWebsiteInfo(Guid id)
        {
            ResultObject result;
            try
            {
                result = _bgsWebsiteService.GetBgsWebsiteInfo(GetAccessToken(Request), id);
                if (result.Success)
                {
                    return Ok(result);
                }
            }
            catch (Exception ex)
            {
                result = new ResultObject();
                result.AddException(ex);
                _logAdmin.LogCritical(0, ex, "Error on GetBgsWebsiteInfo");
            }
            return BadRequest(result);
        }

        [HttpPost]
        [Route(AdminRouteConstants.TestBgsWebsite)]
        public IActionResult VerifyTestConnectionForAdmin([FromBody] BGSWebsiteInfo info)
        {
            ResultObject<string> result;
            try
            {
                info.Password = _payloadEncryptionService.DecryptIfEncrypted(info.Password);
                result = _bgsWebsiteService.VerifyTestConnectionForAdmin(GetAccessToken(Request), info);
                if (result.Success)
                {
                    return Ok(result);
                }
            }
            catch (Exception ex)
            {
                result = new ResultObject<string>();
                result.AddException(ex);
                _logAdmin.LogCritical(0, ex, "Error on VerifyTestConnectionForAdmin");
            }
            return BadRequest(result);
        }

        [HttpPost]
        [Route(AdminRouteConstants.TestBgsWebsiteForClient)]
        public IActionResult VerifyTestConnection([FromBody] BgsWebsiteRequest request)
        {
            ResultObject<string> result;
            try
            {
                result = _bgsWebsiteService.VerifyIfr1Connection(GetAccessToken(Request), request?.WebsiteId ?? Guid.Empty);
                if (result.Success)
                {
                    return Ok(result);
                }
            }
            catch (Exception ex)
            {
                result = new ResultObject<string>();
                result.AddException(ex);
                _logAdmin.LogCritical(0, ex, "Error on VerifyTestConnection");
            }
            return BadRequest(result);
        }

        [HttpGet]
        [Route(AdminRouteConstants.GetBgsWebsiteList)]
        public IActionResult GetBgsWebsiteList()
        {
            ResultObject<List<BgsWebsiteSummary>> result;
            try
            {
                result = _bgsWebsiteService.GetBgsWebsiteList(GetAccessToken(Request));
                if (result.Success)
                {
                    return Ok(result);
                }
            }
            catch (Exception ex)
            {
                result = new ResultObject<List<BgsWebsiteSummary>>();
                result.AddException(ex);
                _logAdmin.LogCritical(0, ex, "Error on GetBgsWebsiteList");
            }
            return BadRequest(result);
        }

        [HttpDelete]
        [Route(AdminRouteConstants.DeleteBgsWebsite)]
        public IActionResult DeleteWebsiteInfo(Guid id)
        {
            ResultObject result;
            try
            {
                result = _bgsWebsiteService.DeleteWebsiteInfo(GetAccessToken(Request), id);
                if (result.Success)
                {
                    return Ok(result);
                }
            }
            catch (Exception ex)
            {
                result = new ResultObject();
                result.AddException(ex);
                _logAdmin.LogCritical(0, ex, "Error on DeleteWebsiteInfo");
            }
            return BadRequest(result);
        }

        [HttpPut]
        [Route(AdminRouteConstants.AddBgsWebsite)]
        public IActionResult AddBgsWebsiteInfo([FromBody] BGSWebsiteInfo websiteInfo)
        {
            ResultObject<Guid> result;
            try
            {
                websiteInfo.Password = _payloadEncryptionService.DecryptIfEncrypted(websiteInfo.Password);
                result = _bgsWebsiteService.AddBgsWebsiteInfo(GetAccessToken(Request), websiteInfo);
                if (result.Success)
                {
                    return Ok(result);
                }
            }
            catch (Exception ex)
            {
                result = new ResultObject<Guid>();
                result.AddException(ex);
                _logAdmin.LogCritical(0, ex, "Error on Adding BackupServerSetting");
            }
            return BadRequest(result);
        }

        #endregion

        #region BackupServerSetting Controller

        [HttpPut]
        [Route(AdminRouteConstants.ServersRoot)]
        public IActionResult AddBackupServerSetting([FromBody] ApiServerSettings apiServerSettings)
        {
            ResultObject<Guid> result;
            try
            {
                result = _backupService.AddBackupServer(GetAccessToken(Request), apiServerSettings);
                if (result.Success)
                {
                    return Ok(result);
                }
            }
            catch (Exception ex)
            {
                result = new ResultObject<Guid>();
                result.AddException(ex);
                _logAdmin.LogCritical(0, ex, "Error on Adding BackupServerSetting");
            }
            return BadRequest(result);
        }

        [HttpGet]
        [Route(AdminRouteConstants.ServersRoot)]
        public IActionResult GetBackupServerSettings()
        {
            ResultObject result;
            try
            {
                result = _backupService.GetBackupServers(GetAccessToken(Request));
                if (result.Success)
                {
                    return Ok(result);
                }
            }
            catch (Exception ex)
            {
                result = new ResultObject<List<ApiServerSettings>>();
                result.AddException(ex);
                _logAdmin.LogCritical(0, ex, "Error on Getting BackupServerSetting");
            }
            return BadRequest(result);
        }

        [HttpDelete]
        [Route(AdminRouteConstants.BackupServer)]
        public IActionResult DeleteBackupServer(Guid id)
        {
            ResultObject result;
            try
            {
                result = _backupService.DeleteBackupServer(GetAccessToken(Request), id);
                if (result.Success)
                {
                    return Ok(result);
                }
            }
            catch (Exception ex)
            {
                result = new ResultObject();
                result.AddException(ex);
                _logAdmin.LogCritical(0, ex, "Error on deleting BackupServerSetting");
            }
            return BadRequest(result);
        }

        #endregion

        #region Observatory Controller

        [HttpGet]
        [Route(AdminRouteConstants.GetObservatoryStationsWithState)]
        public IActionResult GetObservatoryStations(bool isActive)
        {
            ResultObject<List<ObservatoryStation>> result;
            try
            {
                result = _observatoryService.GetObservatoryStations(GetAccessToken(Request), isActive);
                if (result.Success)
                {
                    return Ok(result);
                }
            }
            catch (Exception ex)
            {
                result = new ResultObject<List<ObservatoryStation>>();
                result.AddException(ex);
                _logObservatory.LogCritical(0, ex, "Error on getting ObservatoryStations");
            }
            return BadRequest(result);
        }

        [HttpPost]
        [Route(AdminRouteConstants.UpdateObservatoryGap)]
        public IActionResult UpdateObservatoryGap([FromBody] ObservatoryUpdateInformation updateInformation)
        {
            ResultObject result;
            try
            {
                result = _observatoryService.UpdateObservatoryGap(GetAccessToken(Request), updateInformation);
                if (result.Success)
                {
                    return Ok(result);
                }
            }
            catch (Exception ex)
            {
                result = new ResultObject();
                result.AddException(ex);
                _logObservatory.LogCritical(0, ex, "Error on updating gap");
            }
            return BadRequest(result);
        }

        #endregion

        #region Home Controller

        [HttpGet]
        [Route(AdminRouteConstants.GetWellStatus)]
        public IActionResult GetWellStatus()
        {
            var result = new ResultObject<ServerMetaData>();
            try
            {

                ServerMetaData wellInformation = new ServerMetaData();
                var noOfWells = _wellService.GetWellCount(GetAccessToken(Request));
                if (noOfWells.Success)
                {
                    var noOfActiveWells = _wellService.GetActiveWellCount(GetAccessToken(Request));
                    if (noOfActiveWells.Success)
                    {
                        wellInformation.IsDataBaseUp = true;
                        wellInformation.NoOfWells = noOfWells.Data;
                        wellInformation.NoOfActiveWells = noOfActiveWells.Data;
                    }
                    else
                    {
                        wellInformation.IsDataBaseUp = false;
                    }
                }
                else
                {
                    wellInformation.IsDataBaseUp = false;
                }

                result.Data = wellInformation;
                if (result.Success)
                {
                    return Ok(result);
                }
            }
            catch (Exception ex)
            {
                result = new ResultObject<ServerMetaData>();
                result.AddException(ex);
                _logBGS.LogCritical(0, ex, $"Error in GetWellStatus");
            }
            return BadRequest(result);
        }

        [HttpGet]
        [Route(AdminRouteConstants.GetCpuHealthMonitor)]
        public IActionResult GetCpuHealthMonitor()
        {
            var result = new ResultObject<CpuHealthStat>();
            try
            {
                var cpuStat = _healthMoniterService.CheckCpuHealthStat(GetAccessToken(Request), _monitorConfig);
                result.Data = cpuStat;
                if (result.Data != null)
                {
                    return Ok(result);
                }
            }
            catch (Exception ex)
            {
                result = new ResultObject<CpuHealthStat>();
                result.AddException(ex);
                _logBGS.LogCritical(0, ex, $"Error in GetDriveSpaceMonitor");
            }
            return BadRequest(result);
        }

        [HttpGet]
        [Route(AdminRouteConstants.GetDriveSpaceMonitor)]
        public IActionResult GetDriveSpaceMonitor()
        {
            var result = new ResultObject<DiskHealthStat>();

            try
            {
                var diskStat = _healthMoniterService.CheckDiskHealthStat(GetAccessToken(Request), _monitorConfig);
                result.Data = diskStat;
                if (result.Data != null)
                {
                    return Ok(result);
                }
            }
            catch (Exception ex)
            {
                result = new ResultObject<DiskHealthStat>();
                result.AddException(ex);
                _logBGS.LogCritical(0, ex, $"Error in GetDriveSpaceMonitor");
            }
            return BadRequest(result);
        }
        #endregion

        #region Well Controller

        [HttpPost]
        [Route(AdminRouteConstants.GetWellList)]
        public IActionResult WellList(int jtStartIndex = 0, int jtPageSize = 0, string jtSorting = null, string searchString = "")
        {
            try
            {
                List<Well> providersListPaged = new List<Well>();
                WellSearchRequest searchRequest = new WellSearchRequest(searchString, null, null, null);
                List<Well> wells = GZipCompression.DecompressAndDeserialize<List<Well>>(_wellService.GetWells(GetAccessToken(Request), searchRequest).Data);
                if (wells != null && wells.Count > 0)
                {
                    if (jtStartIndex + jtPageSize > wells.Count)
                    {
                        jtPageSize = wells.Count - jtStartIndex;
                    }
                    providersListPaged = wells.GetRange(jtStartIndex, jtPageSize);
                    return Ok(new { Result = "OK", Records = providersListPaged, TotalRecordCount = wells.Count });
                }
                return NotFound();
            }
            catch (Exception ex)
            {
                return BadRequest(new { Result = "ERROR", ex.Message });
            }
        }

        [HttpPost]
        [Route(AdminRouteConstants.SaveWellInfo)]
        public IActionResult SaveWellInfo([FromBody] Well editedWell)
        {
            _logAdmin.LogCritical($"WebApp SaveWellInfo - User : {editedWell.LastEditedBy} - Time : {DateTime.UtcNow} - Well Id : {editedWell.Id} - Well Name : {editedWell.Name} - InSite WellId : {editedWell.InsiteWellId}");
            ResultObject result = new ResultObject();
            try
            {
                result = _wellService.SaveWellInfo(GetAccessToken(Request), editedWell);
                if (result.Success)
                {
                    return Ok(result);
                }
            }
            catch (Exception ex)
            {
                result.AddException(ex);
                _logAdmin.LogCritical(0, ex, "Error on Saving Well Information");
            }
            return BadRequest(result);
        }

        [HttpPost]
        [Route(AdminRouteConstants.DeleteWell_WellManagement)]
        public ActionResult Delete(string id)
        {
            ResultObject result;
            var clientName = id;
            try
            {
                result = _wellService.ForceDeleteWell(GetAccessToken(Request), new Guid(id));
                if (result.Success)
                {
                    //return Ok(JsonConvert.SerializeObject((new { Result = "OK" })));
                    return Ok(result);
                }
            }
            catch (Exception ex)
            {
                result = new ResultObject<Guid>();
                result.AddException(ex);
                _logAdmin.LogCritical(0, ex, "Error on Deleting Well");
            }
            return BadRequest(result);
        }

        [HttpDelete]
        [Route(AdminRouteConstants.DeleteWellForcely)]
        public IActionResult ForceDeleteWell(Guid id)
        {
            ResultObject result = new ResultObject();
            try
            {
                result = _wellService.ForceDeleteWell(GetAccessToken(Request), id);
                if (result.Success)
                {
                    return Ok(result);
                }
            }
            catch (Exception ex)
            {
                result = new ResultObject();
                result.AddException(ex);
                _logAdmin.LogCritical(0, ex, "Error on Deleting Well");
            }
            return BadRequest(result);
        }
        #endregion


        [HttpPost]
        [Route(AdminRouteConstants.ExecuteQuery)]
        public IActionResult ExecuteQuery()
        {
            //somu
            ResultObject<DataTable> result = new ResultObject<DataTable>();
            try
            {
                String? query = RequestToObjectConverter.GetObjectFromRequest<String>(Request);
                string databaseSource = "main"; // default to main db
                
                // Read databaseSource parameter from form data
                if (Request.Form.ContainsKey("databaseSource"))
                {
                    databaseSource = Request.Form["databaseSource"].ToString();
                }
                
                if (_executeQuery.ValidateQuery(query))
                {
                    result = _executeQuery.ExecuteSQLQuery(GetAccessToken(Request), query, databaseSource);
                    return Ok(result);
                }
                else
                {
                    result.AddError($"Access denied, This Query is Not allowed \n {query}");
                }
            }
            catch (Exception ex)
            {
                result = new ResultObject<DataTable>();
                result.AddException(ex);
                _logCustReport.LogCritical(0, ex, "Error on ExecuteQuery");
            }
            return BadRequest(result);
        }

        #region Report Controller

        #region DELETE

        [HttpDelete]
        [Route(AdminRouteConstants.DeleteTemplate)]
        public IActionResult DeleteTemplate(Guid id)
        {
            ResultObject result = new ResultObject();
            try
            {
                result = _customerReportService.DeleteTemplate(GetAccessToken(Request), id);
                if (result.Success)
                {
                    return Ok(result);
                }
            }
            catch (Exception ex)
            {
                result = new ResultObject();
                result.AddException(ex);
            }
            return BadRequest(result);
        }

        #endregion   

        #region PUT

        [HttpPut]
        [Route(AdminRouteConstants.AddTemplate)]
        public IActionResult AddTemplate([FromBody] CustomerReportTemplate customerReportTemplate)
        {
            ResultObject<Guid> result;
            try
            {
                result = _customerReportService.AddTemplate(GetAccessToken(Request), customerReportTemplate);
                if (result.Success)
                {
                    return Ok(result);
                }
            }
            catch (Exception ex)
            {
                result = new ResultObject<Guid>();
                result.AddException(ex);
                _logCustReport.LogCritical(0, ex, "Error on adding template");
            }
            return BadRequest(result);
        }


        [HttpPut]
        [Route(AdminRouteConstants.UploadReportContents)]
        public IActionResult Upload(Guid wellId, string type)
        {
            ResultObject<Guid> result = new ResultObject<Guid>();
            JobRequest jobRequest = new JobRequest()
            {
                Value = type
            };
            try
            {
                jobRequest = _customerReportService.ReadFilesForUploadData(jobRequest);
                result = _customerReportService.UploadData(GetAccessToken(Request), wellId, jobRequest);
                if (result.Success)
                {
                    return Ok(result);
                }
                else
                {
                    result.AddMessage("No file to upload");
                }
            }
            catch (Exception ex)
            {
                result = new ResultObject<Guid>();
                result.AddException(ex);
            }
            return BadRequest(result);
        }

        #endregion

        #region GET

        [HttpGet]
        [Route(AdminRouteConstants.GetMasterTemplates)]
        public IActionResult GetMasterTemplates()
        {
            ResultObject<List<CustomerReportTemplate>> result = new ResultObject<List<CustomerReportTemplate>>();
            try
            {
                result = _customerReportService.GetMasterTemplates(GetAccessToken(Request));
                if (result.Success)
                {
                    return Ok(result);
                }
            }
            catch (Exception ex)
            {
                result = new ResultObject<List<CustomerReportTemplate>>();
                result.AddException(ex);
            }
            return BadRequest(result);
        }

        [HttpGet]
        [Route(AdminRouteConstants.GetSubReportTemplate)]
        public IActionResult GetSubReportTemplates()
        {
            ResultObject<List<CustomerReportTemplate>> result = new ResultObject<List<CustomerReportTemplate>>();
            try
            {
                result = _customerReportService.GetSubReportTemplates(GetAccessToken(Request));
                if (result.Success)
                {
                    return Ok(result);
                }
            }
            catch (Exception ex)
            {
                result = new ResultObject<List<CustomerReportTemplate>>();
                result.AddException(ex);
            }
            return BadRequest(result);
        }

        [HttpGet]
        [Route(AdminRouteConstants.GetExpressionIsValid)]
        public IActionResult GetExpressionIsValid([FromQuery] string expression)
        {
            ResultObject<ExpressionValidationResult> result = new ResultObject<ExpressionValidationResult>();
            try
            {
                if (string.IsNullOrEmpty(expression))
                {
                    result.Data = new ExpressionValidationResult
                    {
                        IsValid = false,
                        ErrorMessage = "The expression cannot be empty"
                    };
                    return Ok(result);
                }

                string errorMessage = string.Empty;
                bool isExpressionValid = ExpressionValidator.IsExpressionValid(expression, ref errorMessage);

                if (isExpressionValid)
                {
                    List<string> validParameters = EmbeddedResourceHelper.ReadResource<List<string>>("ASAEquationsData.json");

                    if (validParameters != null)
                    {
                        List<string> expressionParameters = Regex.Matches(expression.Replace(Environment.NewLine, ""), @"\[([^]]*)\]")
                            .Cast<Match>()
                            .Select(x => x.Groups[1].Value)
                            .ToList();

                        foreach (string expressionParameter in expressionParameters)
                        {
                            if (!validParameters.Contains($"[{expressionParameter}]"))
                            {
                                if (!double.TryParse(expressionParameter, out _))
                                {
                                    errorMessage += expressionParameter + " is not a valid parameter\n";
                                }
                            }
                        }

                        if (!string.IsNullOrEmpty(errorMessage))
                        {
                            result.Data = new ExpressionValidationResult
                            {
                                IsValid = false,
                                ErrorMessage = "The expression is not valid\n" + errorMessage
                            };
                        }
                        else
                        {
                            result.Data = new ExpressionValidationResult
                            {
                                IsValid = true,
                                ErrorMessage = string.Empty
                            };
                        }
                    }
                    else
                    {
                        result.Data = new ExpressionValidationResult
                        {
                            IsValid = false,
                            ErrorMessage = "Unable to load valid parameters configuration"
                        };
                    }
                }
                else
                {
                    result.Data = new ExpressionValidationResult
                    {
                        IsValid = false,
                        ErrorMessage = "The expression is not valid\n" + errorMessage
                    };
                }

                if (result.Success)
                {
                    return Ok(result);
                }
            }
            catch (Exception ex)
            {
                result = new ResultObject<ExpressionValidationResult>();
                result.AddException(ex);
                _logCustReport.LogCritical(0, ex, "Error on GetExpressionIsValid");
            }
            return BadRequest(result);
        }

        #endregion

        #region Private
        private Tuple<IFormFile, byte[]> GetFilefromRequest(HttpRequest request)
        {
            if (request != null && request.Form != null && request.Form.Files != null)
            {
                var file = request.Form.Files.FirstOrDefault();
                if (file != null && file.Length > 0)
                {
                    using (var stream = file.OpenReadStream())
                    {
                        using (var reader = new BinaryReader(stream))
                        {
                            return Tuple.Create(file, reader.ReadBytes((int)file.Length));
                        }
                    }
                }
            }
            return null;
        }

        #endregion

        #endregion
    }
}

