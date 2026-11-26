using MaxSurvey.Core.Common.Constants;
using MaxSurvey.Core.Common.Enums;
using MaxSurvey.Core.Common.Helpers;
using MaxSurvey.Core.Common.Model;
using Microsoft.Practices.Prism.Events;
using Newtonsoft.Json;
using RestSharp;
//using Sperry.ImportTemplate.App.Configuration;
using Sperry.TempMgr.App.Events;
using Sperry.TempMgr.App.Interfaces.Services;
using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.Data;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Sperry.TempMgr.App.RestSharp.Serializers;
using MaxSurvey.Core.Infrastructure;
using MaxSurvey.Core.Infrastructure.Configuration;
using MaxSurvey.Core.Infrastructure.Interfaces.Services;
using MaxSurvey.Core.Infrastructure.Models;
using MaxSurvey.Core.Infrastructure.Models.Admin;
using MaxSurvey.Core.Infrastructure.Models.ASA;
using MaxSurvey.Core.Infrastructure.Models.CustomerReport;
using MaxSurvey.Core.Infrastructure.Models.Odisseus;
using MaxSurvey.Core.Infrastructure.Models.Report;
using MaxSurvey.Core.Infrastructure.Models.Security;
using MaxSurvey.Core.Infrastructure.Models.Template;
using MaxSurvey.Core.Infrastructure.ObsoleteResponses;
using MaxSurvey.Core.Infrastructure.Requests;
using MaxSurvey.Core.Infrastructure.Results;
using MaxSurvey.Core.Infrastructure.Security;


namespace Sperry.TempMgr.App.Services
{
    [PartCreationPolicy(CreationPolicy.Shared)]
    [Export("TempOnLine", typeof(IMaxSurveyApiService))]
    public class MaxSurveyApiService : ApiServiceBase, IMaxSurveyApiService
    {
        [ImportingConstructor] 
        public MaxSurveyApiService(IRestClient client,
                                   [Import("TempApiSettingsService")] IApiSettingsService apiSettingsService,
                                   IEventAggregator eventAggregator,
                                   [Import("TempMxLogger")] Lazy<IMxLogger> logger)
            : base(client, apiSettingsService, logger)
        {
            eventAggregator.GetEvent<ApiServerSettingsChangedEvent>().Subscribe(UpdateClientConnectionSettings);
            _serializer = new ApiJsonSerializer();
            UpdateClientConnectionSettings(apiSettingsService.SelectedApiServerSettings);
            //Console.WriteLine("MaxSurveyApiService()::instance created.");
        }

        public void UpdateClientConnectionSettings(ApiServerSettings apiServerSettings)
        {
            _settings = apiServerSettings;
            _client.BaseUrl = _settings.GetBaseUri();
        }

        public IAuthenticationResult Token
        {
            get { return _token; }
            set
            {
                if (value == null)
                    _token = null;
                else if (value.IsValid())
                {
                    _token = value;
                    UpdateUser();
                }
                else
                {
                    throw new ArgumentException("Not a value token");
                }
            }
        }
        private void UpdateUser()
        {
            Task.Run(() =>
            {
                var result = GetLoggedInUser();
                if (result.Success)
                {
                    Token.LoggedInUser = result.Data;
                }
            });
        }

        public ResultObject<User> GetLoggedInUser()
        {
            var request = CreateRequest(Method.GET, MaxSurveyApiEndPointConstants.GetUserInfo);
            return Execute<ResultObject<User>>(request);
        }

        public ResultObject<string> GetVersion()
        {
            var request = CreateRequest(Method.GET, MaxSurveyApiEndPointConstants.GetVersion);
            return Execute<ResultObject<string>>(request);
        }

        public ResultObject<Well> GetWell(Guid id)
        {
            try
            {
                var request = CreateRequest(Method.GET, MaxSurveyApiEndPointConstants.GetCompressedWell);
                request.AddUrlSegment("id", id.ToString());
                var response = Execute<ResultObject<Byte[]>>(request);
                if (response.Success && response.Data != null)
                {
                    TextReader textReader = GZipCompression.Unzip(response.Data);
                    var well = _serializer.Deserialize<Well>(textReader);
                    well.ResetState();
                    return new ResultObject<Well>() { Success = true, Data = well };
                }
                else
                {
                    var errorResult = new ResultObject<Well>();
                    errorResult.AddError(response.Message);
                    return errorResult;
                }
            }
            catch { }
            return new ResultObject<Well>() { Success = false };
        }

        public ResultObject<Well> GetWellWithInsiteId(string insiteid)
        {
            var request = CreateRequest(Method.GET, MaxSurveyApiEndPointConstants.GetWellWithInsiteId);
            request.AddUrlSegment("insitewellid", insiteid);
            return Execute<ResultObject<Well>>(request);
        }


        public ResultObject LockWell(Guid id)
        {
            var request = CreateRequest(Method.GET, MaxSurveyApiEndPointConstants.LockWell);
            request.AddUrlSegment("id", id.ToString());
            return Execute<ResultObject>(request);
        }

        public ResultObject UnlockWell(Guid id)
        {
            var request = CreateRequest(Method.GET, MaxSurveyApiEndPointConstants.UnlockWell);
            request.AddUrlSegment("id", id.ToString());
            return Execute<ResultObject>(request);
        }

        public ResultObject<List<Well>> GetWellSummaries(WellSearchRequest searchRequest)
        {
            var request = CreateRequest(Method.POST, MaxSurveyApiEndPointConstants.GetWells);
            request.AddJsonBody(searchRequest);
            var result = Execute<ResultObject<List<Well>>>(request);
            return result;
        }

        public ResultObject UpdateWell(WellUpdates wellUpdates)
        {
            var request = CreateRequest(Method.POST, MaxSurveyApiEndPointConstants.UpdateWell);
            var zippedContent = GZipCompression.Zip(_serializer.SerializeToStringBuilder(wellUpdates));
            request.AddFileBytes($"{wellUpdates?.WellId}|Client", zippedContent, "well");
            var result = Execute<ResultObject>(request);
            return result;
        }

        public ResultObject SaveWellInfo(Well well)
        {
            var request = CreateRequest(Method.POST, MaxSurveyApiEndPointConstants.SaveWellInfo);
            request.AddJsonBody(well);
            var result = Execute<ResultObject>(request);
            return result;
        }

        public ResultObject SaveWell(Well well)
        {
            var request = CreateRequest(Method.POST, MaxSurveyApiEndPointConstants.SaveWellFromCompressedRequest);
            //TODO: Suhail - Updated Endpoint For NewServer
            //var zippedContent = GZipCompression.Zip(_serializer.SerializeToStringBuilder(well));
            //request.AddFileBytes($"{well?.Id}", zippedContent, $"Client|{well?.InsiteWellId}|{well.LockedBy}");
            SaveWellPayload saveWellPayload = new SaveWellPayload
            {
                WellId = well.Id,
                InsiteWellId = well.InsiteWellId,
                LockedBy = well.LockedBy,
                MergeRequired = well.MergeRequired,
                SaveFrom = "Client"
            };

            saveWellPayload.CompressedWell = UpdateWellToSave(well);
            request.AddJsonBody(saveWellPayload);
            var result = Execute<ResultObject>(request);
            return result;
        }

        private byte[] UpdateWellToSave(Well well)
        {
            if (well != null)
            {
                double MagneticFieldStrength = well.MagneticFieldStrength;
                double MagneticDeclination = well.MagneticDeclination;
                double MagneticDipAngle = well.MagneticDipAngle;

                // For handle **
                well.MergeRequired = false;
                well.StateChanged = false;

                // For CalculateMagValues 
                well.MagneticFieldStrength = 0;
                well.MagneticDeclination = 0;
                well.MagneticDipAngle = 0;

                //For Admin lock
                if (well.LockedBy == null)
                {
                    well.LockedBy = string.Empty;
                }

                //For Solution's Dynamic QC limits CertainityValue(%)
                foreach (var run in well.Runs)
                {
                    foreach (var solution in run.Solutions)
                    {
                        solution.CertainityValue = 0;
                    }
                }

                byte[] compressedWell = GZipCompression.Zip(_serializer.SerializeToStringBuilder(well));

                well.MagneticFieldStrength = MagneticFieldStrength;
                well.MagneticDeclination = MagneticDeclination;
                well.MagneticDipAngle = MagneticDipAngle;

                return compressedWell;
            }
            return default(byte[]);
        }

        public ResultObject DeleteWell(Guid id)
        {
            var request = CreateRequest(Method.DELETE, MaxSurveyApiEndPointConstants.DeleteWell);
            request.AddUrlSegment("id", id.ToString());
            return Execute<ResultObject>(request);
        }

        public ResultObject<Well> CopyWell(Guid id)
        {
            var request = CreateRequest(Method.GET, MaxSurveyApiEndPointConstants.CopyWell);
            request.AddUrlSegment("id", id.ToString());
            return Execute<ResultObject<Well>>(request);
        }

        public ResultObject ArchiveWell(Guid id)
        {
            var request = CreateRequest(Method.GET, MaxSurveyApiEndPointConstants.ArchiveWell);
            request.AddUrlSegment("id", id.ToString());
            return Execute<ResultObject>(request);
        }

        public ResultObject UnArchiveWell(Guid id)
        {
            var request = CreateRequest(Method.GET, MaxSurveyApiEndPointConstants.UnArchiveWell);
            request.AddUrlSegment("id", id.ToString());
            return Execute<ResultObject>(request);
        }

        public ResultObject<List<BGSWaypointsSummary>> GetBgsWaypointsSummaries()
        {
            var request = CreateRequest(Method.GET, MaxSurveyApiEndPointConstants.GetBgsWaypointsSummaries);
            return Execute<ResultObject<List<BGSWaypointsSummary>>>(request);
        }

        public ResultObject<BGSWaypointsSummary> AddBgsWaypointsSummary(BGSWaypointsSummary bgsWaypointsSummary)
        {
            var request = CreateRequest(Method.POST, MaxSurveyApiEndPointConstants.AddBgsWaypointsSummary);
            request.AddObject(bgsWaypointsSummary);
            var result = Execute<ResultObject<BGSWaypointsSummary>>(request);
            return result;
        }

        public ResultObject<List<BGSWaypoint>> GetBgsWaypoints(Guid bgsWaypointSummaryToken)
        {
            var request = CreateRequest(Method.GET, MaxSurveyApiEndPointConstants.GetBGSWaypoints);
            request.AddUrlSegment("bgssummaryid", bgsWaypointSummaryToken.ToString());
            return Execute<ResultObject<List<BGSWaypoint>>>(request);
        }

        public ResultObject<List<ObservatoryStation>> GetObservatoryStations()
        {
            var request = CreateRequest(Method.GET, MaxSurveyApiEndPointConstants.GetObservatoryStations);
            return Execute<ResultObject<List<ObservatoryStation>>>(request);
        }

        public ResultObject<DateTime?> GetBgsFirstObservatoryReadingDate(Guid stationId)
        {
            var request = CreateRequest(Method.GET, MaxSurveyApiEndPointConstants.GetBgsFirstObservatoryReadingDate);
            request.AddUrlSegment("stationId", stationId.ToString());
            return Execute<ResultObject<DateTime?>>(request);
        }

        public ResultObject<ObservatoryStation> GetBgsObservatoryStationWithoutReadings(Guid stationId)
        {
            var request = CreateRequest(Method.GET, MaxSurveyApiEndPointConstants.GetBgsObservatoryStationWithoutReadings);
            request.AddUrlSegment("stationId", stationId.ToString());
            return Execute<ResultObject<ObservatoryStation>>(request);
        }

        public ResultObject<List<ObservatoryReading>> GetBgsObservatoryReadings(Guid stationId, DateTime startTime, DateTime endTime)
        {
            var request = CreateRequest(Method.POST, MaxSurveyApiEndPointConstants.GetBgsObservatoryReadings);
            ObservatoryReadingsRequest observatoryReadingsRequest = new ObservatoryReadingsRequest()
            {
                StationId = stationId,
                StartTime = startTime,
                EndTime = endTime
            };
            //request.AddParameter("stationId", stationId.ToString());
            //request.AddParameter("startTime", startTime.ToString());
            //request.AddParameter("endTime", endTime.ToString());
            request.AddJsonBody(observatoryReadingsRequest);
            return Execute<ResultObject<List<ObservatoryReading>>>(request);
        }

        public ResultObject<List<RangingDetermination>> GetRangingDeterminations()
        {
            var request = CreateRequest(Method.GET, MaxSurveyApiEndPointConstants.GetRangingDeterminations);
            return Execute<ResultObject<List<RangingDetermination>>>(request);
        }


        public ResultObject<IEnumerable<BillingReport>> GenernateBillingReport(DateTime startDate, DateTime endDate, bool isDefinitive = false)
        {
            var request = CreateRequest(Method.POST, MaxSurveyApiEndPointConstants.GetBillingReports);
            BillingReportRequest billingReport = new BillingReportRequest()
            {
                StartDate = startDate,
                EndDate = endDate,
                IsDefinitive = isDefinitive
            };
            request.AddJsonBody(billingReport);
            //request.AddUrlSegment("startDate", startDate.ToString("MM-dd-yyyy HH:mm:ss"));
            //request.AddUrlSegment("endDate", endDate.ToString("MM-dd-yyyy HH:mm:ss"));
            //request.AddUrlSegment("isDefinitive", isDefinitive.ToString());
            return Execute<ResultObject<IEnumerable<BillingReport>>>(request);
        }

        public ResultObject DeleteTemplate(Guid templateId)
        {
            var request = CreateRequest(Method.DELETE, MaxSurveyApiEndPointConstants.DeleteTemplate);
            request.AddUrlSegment("id", templateId.ToString());
            return Execute<ResultObject>(request);
        }

        public ResultObject<CustomerReportTemplateData> DownloadTemplate(Guid templateId)
        {
            var request = CreateRequest(Method.GET, MaxSurveyApiEndPointConstants.DownloadTemplate);
            request.AddUrlSegment("id", templateId.ToString());
            return Execute<ResultObject<CustomerReportTemplateData>>(request);
        }

        public ResultObject DeleteImages(Guid wellId)
        {
            var request = CreateRequest(Method.DELETE, MaxSurveyApiEndPointConstants.DeleteImages);
            request.AddUrlSegment("wellid", wellId.ToString());
            return Execute<ResultObject>(request);
        }

        public ResultObject<SubmitSurveysResponse> SubmitSurveys(SurveysSubmission submission)
        {
            var request = CreateRequest(Method.POST, MaxSurveyApiEndPointConstants.SubmitSurveys);
            var json = JsonConvert.SerializeObject(submission);
            request.AddParameter("application/json; charset=utf-8", json, ParameterType.RequestBody);
            request.RequestFormat = DataFormat.Json;
            var result = Execute<ResultObject<SubmitSurveysResponse>>(request);
            return result;
        }


        public ResultObject<CorrectedSurveyResponse> RetrieveCorrectedSurvey(string insiteWellId, DateTime universalTime)
        {
            var request = CreateRequest(Method.POST, MaxSurveyApiEndPointConstants.RetrieveSurvey);
            CorrectedSurveyRequest correctedSurveyRequest = new CorrectedSurveyRequest
            {
                InsiteWellId = insiteWellId,
                UniversalTime = universalTime
            };
            request.AddJsonBody(correctedSurveyRequest);
            //request.AddParameter("insiteWellId", insiteWellId);
            //request.AddParameter("universalTime", universalTime.ToString("MM-dd-yyyy HH:mm:ss"));
            var result = Execute<ResultObject<CorrectedSurveyResponse>>(request);
            return result;
        }

        public ResultObject<List<CustomerReportTemplate>> GetSubReportTemplates(List<Guid> templateIds, Guid wellId)
        {
            var request = CreateRequest(Method.POST, MaxSurveyApiEndPointConstants.GenerateCustomerReportFromSubReport);
            request.AddUrlSegment("wellid", wellId.ToString());
            request.AddJsonBody(templateIds);
            return Execute<ResultObject<List<CustomerReportTemplate>>>(request);
        }

        public ResultObject<List<CustomerReportTemplate>> GetMasterTemplates()
        {
            var request = CreateRequest(Method.GET, MaxSurveyApiEndPointConstants.GetMasterTemplates);
            return Execute<ResultObject<List<CustomerReportTemplate>>>(request);
        }

        public ResultObject<List<CustomerReportTemplate>> GetSubReportTemplates()
        {
            var request = CreateRequest(Method.GET, MaxSurveyApiEndPointConstants.GetSubReportTemplate);
            return Execute<ResultObject<List<CustomerReportTemplate>>>(request);
        }

        public CustomerReportResult<CustomerReport> GenerateFromMasterTemplate(Guid templateId, Guid wellId, ReportParameters reportParameterss)
        {
            CustomerReportResult<CustomerReport> result = new CustomerReportResult<CustomerReport>();
            int timeOut = 1000 * 60 * 5;
            var request = CreateRequest(Method.POST, MaxSurveyApiEndPointConstants.GenerateCustomerReportFromMaster, timeOut);
            request.AddJsonBody(reportParameterss);
            request.AddUrlSegment("templateid", templateId.ToString());
            request.AddUrlSegment("wellid", wellId.ToString());
            //return Execute<CustomerReportResult<CustomerReport>>(request);
            var response = Execute<ResultObject<ReportPayload>>(request);
            if (response.Success && response.Data != null)
            {
                var reportRequest = CreateRequest(Method.POST, "/CustomerReport/GenerateFromMasterTemplate/{username}");
                reportRequest.AddUrlSegment("username", MaxSurveyConstants.UserName);
                response.Data.ReportParameters = reportParameterss;
                reportRequest.AddJsonBody(response.Data);
                result = Execute<CustomerReportResult<CustomerReport>>(reportRequest, isReportRequest: true);

                if (result.Success)
                {
                    var saveRequest = CreateRequest(Method.POST, "/customerreport/savecustomerreportdata/{wellId}");
                    saveRequest.AddUrlSegment("wellId", wellId.ToString());
                    saveRequest.AddJsonBody(result);
                    Execute<ResultObject>(saveRequest);
                }
            }
            return result;
        }

        public CustomerReportResult<CustomerReport> GenerateFromSubReportTemplate(IEnumerable<CustomerReportTemplate> subreportTemplates, Guid wellId, ReportParameters reportParameters)
        {
            var request = CreateRequest(Method.POST, MaxSurveyApiEndPointConstants.GenerateCustomerReportFromSubReport);
            var body = new SubReportPayload() { ReportParameters = reportParameters, subreportTemplates = subreportTemplates };
            request.AddJsonBody(body);
            request.AddUrlSegment("wellid", wellId.ToString());
            return Execute<CustomerReportResult<CustomerReport>>(request);
        }

        public ResultObject<Dictionary<Guid, Dictionary<string, CustomerReportChartInfo>>> GetChartsForTemplates(List<Guid> templates)
        {
            ResultObject<Dictionary<Guid, Dictionary<string, CustomerReportChartInfo>>> result = new ResultObject<Dictionary<Guid, Dictionary<string, CustomerReportChartInfo>>>();
            var request = CreateRequest(Method.POST, MaxSurveyApiEndPointConstants.GetCharts);
            request.AddJsonBody(templates);
            //return Execute<ResultObject<Dictionary<Guid, Dictionary<string, CustomerReportChartInfo>>>>(request);
            var response = Execute<ResultObject<List<CustomerReportTemplateData>>>(request);
            if (response.Success && response.Data.Count > 0)
            {
                var reportRequest = CreateRequest(Method.POST, "/CustomerReport/GetChartsForTemplates");
                reportRequest.AddJsonBody(response.Data);
                result = Execute<ResultObject<Dictionary<Guid, Dictionary<string, CustomerReportChartInfo>>>>(reportRequest, isReportRequest: true);
            }
            return result;
        }

        public ResultObject<Guid> UploadCustomerImages(CustomerImages customerImage)
        {
            var request = CreateRequest(Method.PUT, MaxSurveyApiEndPointConstants.UploadReportContents);
            //request.AddHeader("Content-Type", "application/octet-stream");
            request.Files.Add(FileParameter.Create("name", customerImage.Data, customerImage.FileName + customerImage.ContentType));
            request.AddUrlSegment("wellid", customerImage.WellId.ToString());
            request.AddUrlSegment("type", "image");
            return Execute<ResultObject<Guid>>(request);
        }

        public ResultObject<Guid> UploadTemplate(CustomerReportTemplateData template)
        {
            var request = CreateRequest(Method.PUT, MaxSurveyApiEndPointConstants.UploadReportContents);
            //request.AddHeader("Content-Type", "application/octet-stream");
            request.Files.Add(FileParameter.Create("name", template.Data, "template.FileName"));
            request.AddUrlSegment("type", "template");
            return Execute<ResultObject<Guid>>(request);
        }

        public ResultObject<Guid> AddTemplate(CustomerReportTemplate customerReportTemplate)
        {
            var request = CreateRequest(Method.PUT, MaxSurveyApiEndPointConstants.AddTemplate);
            request.AddJsonBody(customerReportTemplate);
            return Execute<ResultObject<Guid>>(request);
        }

        public ResultObject<CustomerReport> GetCustomerReport(Guid wellId)
        {
            var request = CreateRequest(Method.GET, MaxSurveyApiEndPointConstants.GetCustomerReport);
            request.AddUrlSegment("wellid", wellId.ToString());
            return Execute<ResultObject<CustomerReport>>(request);
        }

        public ResultObject<CustomerReportData> DownloadCustomerReport(Guid wellId)
        {
            var request = CreateRequest(Method.GET, MaxSurveyApiEndPointConstants.DownloadCustomerReport);
            request.AddUrlSegment("wellid", wellId.ToString());
            return Execute<ResultObject<CustomerReportData>>(request);
        }

        public ResultObject<List<AsaGlobalRule>> GetAsaGlobalRules()
        {
            var request = CreateRequest(Method.GET, MaxSurveyApiEndPointConstants.GetAsaGlobalRules);
            return Execute<ResultObject<List<AsaGlobalRule>>>(request);
        }

        public ResultObject<List<MaxSurveyRule>> GetAsaGlobalMandatoryRules()
        {
            var request = CreateRequest(Method.GET, MaxSurveyApiEndPointConstants.GetAsaGlobalMandatoryRules);
            return Execute<ResultObject<List<MaxSurveyRule>>>(request);
        }

        public ResultObject<Guid> AddAsaGlobalRule(AsaGlobalRule globalRule)
        {
            var request = CreateRequest(Method.PUT, MaxSurveyApiEndPointConstants.AddAsaGlobalRule);
            request.AddJsonBody(globalRule);
            return Execute<ResultObject<Guid>>(request);
        }

        public ResultObject DeleteAsaGlobalRule(Guid id)
        {
            var request = CreateRequest(Method.DELETE, MaxSurveyApiEndPointConstants.AsaGlobalRule);
            request.AddUrlSegment("id", id.ToString());
            return Execute<ResultObject>(request);
        }

        public ResultObject<DateTime?> GetAtomicTime()
        {
            var request = CreateRequest(Method.GET, MaxSurveyApiEndPointConstants.GetAtomicTime);
            return Execute<ResultObject<DateTime?>>(request);
        }

        public ResultObject<bool> ResetASASession(ASAReset resetData)
        {
            var request = CreateRequest(Method.POST, MaxSurveyApiEndPointConstants.ResetASASession);
            var zippedContent = GZipCompression.Zip(_serializer.SerializeToStringBuilder(resetData));
            request.AddFileBytes("resetData", zippedContent, "resetData");
            return Execute<ResultObject<bool>>(request);

        }

        public ResultObject SaveExportImportTemplate(ExportImportTemplateInformation templateConfiguration)
        {
            var request = CreateRequest(Method.POST, MaxSurveyApiEndPointConstants.SaveExportImportTemplate);
            request.AddJsonBody(templateConfiguration);
            return Execute<ResultObject>(request);
        }

        public ResultObject<List<TemplateDisplayInformation>> GetExportImportTemplateDisplayInformation(TemplateType templateType)
        {
            var request = CreateRequest(Method.GET, MaxSurveyApiEndPointConstants.GetExportImportTemplateDisplayInformation);
            request.AddUrlSegment("templateType", templateType.ToString());
            return Execute<ResultObject<List<TemplateDisplayInformation>>>(request);
        }

        public ResultObject DeleteExportImportTemplate(Guid id)
        {
            var request = CreateRequest(Method.GET, MaxSurveyApiEndPointConstants.DeleteExportImportTemplate);
            request.AddUrlSegment("id", id.ToString());
            return Execute<ResultObject>(request);
        }

        public ResultObject<ExportImportTemplateInformation> GetExportImportTemplate(Guid id)
        {
            var request = CreateRequest(Method.GET, MaxSurveyApiEndPointConstants.GetExportImportTemplate);

            Console.WriteLine("MaxSurveyApiService::GetExportImportTemplate()::request `method::" + request.Resource);

            request.AddUrlSegment("id", id.ToString());
            return Execute<ResultObject<ExportImportTemplateInformation>>(request);
        }

        public ResultObject<List<TemplateWellInformation>> GetTemplateWellInformation(TemplateType templateType)
        {
            Console.WriteLine("MaxSurveyApiService::GetTemplateWellInformation::" + templateType);
            var request = CreateRequest(Method.GET, MaxSurveyApiEndPointConstants.GetTemplateWellInformation);
            request.AddUrlSegment("templateType", templateType.ToString());
            return Execute<ResultObject<List<TemplateWellInformation>>>(request);
        }

        public ResultObject AssociateWellFor3MWDUser(Guid wellId, List<Guid> userIds)
        {
            var request = CreateRequest(Method.POST, MaxSurveyApiEndPointConstants.AssociateWellFor3MWDUser);
            request.AddUrlSegment("wellId", wellId.ToString());
            request.AddJsonBody(userIds);
            return Execute<ResultObject>(request);
        }

        public ResultObject DeleteWellAssociationFor3MWDUser(Guid wellId, List<Guid> userIds)
        {
            var request = CreateRequest(Method.POST, MaxSurveyApiEndPointConstants.DeleteWellAssociationFor3MWDUser);
            request.AddUrlSegment("wellId", wellId.ToString());
            request.AddJsonBody(userIds);
            return Execute<ResultObject>(request);
        }

        public ResultObject<List<AppUser>> GetAll3MWDUsers()
        {
            var request = CreateRequest(Method.GET, MaxSurveyApiEndPointConstants.GetAll3MWDUsers);
            return Execute<ResultObject<List<AppUser>>>(request);
        }

        public ResultObject<Guid> GetWellMappedFor3MWDUser(Guid userId)
        {
            var request = CreateRequest(Method.GET, MaxSurveyApiEndPointConstants.GetWellMappedFor3MWDUser);
            request.AddUrlSegment("userId", userId.ToString());
            return Execute<ResultObject<Guid>>(request);
        }

        public ResultObject<List<AsaGlobalPreConditionRule>> GetPreCondtionRules()
        {
            var request = CreateRequest(Method.GET, MaxSurveyApiEndPointConstants.GetAsaPreConditonRules);
            return Execute<ResultObject<List<AsaGlobalPreConditionRule>>>(request);
        }

        public ResultObject<Guid> AddAsaGlobalPreConditionRule(AsaGlobalPreConditionRule globalPreConditonRule)
        {
            var request = CreateRequest(Method.PUT, MaxSurveyApiEndPointConstants.AddAsaGlobalPreConditionRule);
            request.AddJsonBody(globalPreConditonRule);
            return Execute<ResultObject<Guid>>(request);
        }

        public ResultObject DeleteAsaGlobalPreConditionRule(Guid id)
        {
            var request = CreateRequest(Method.DELETE, MaxSurveyApiEndPointConstants.AsaGlobalPreConditionRule);
            request.AddUrlSegment("id", id.ToString());
            return Execute<ResultObject>(request);
        }

        ResultObject<Dictionary<Guid, IEnumerable<CustomerImages>>> IMaxSurveyApiService.GetImagesForTemplates(Guid wellId, IEnumerable<Guid> templates)
        {
            ResultObject<Dictionary<Guid, IEnumerable<CustomerImages>>> result = new ResultObject<Dictionary<Guid, IEnumerable<CustomerImages>>>();

            var request = CreateRequest(Method.POST, MaxSurveyApiEndPointConstants.GetImagesForTemplates);
            request.AddUrlSegment("wellid", wellId.ToString());
            request.AddJsonBody(templates);
            //return Execute<ResultObject<Dictionary<Guid, IEnumerable<CustomerImages>>>>(request);
            var response = Execute<ResultObject<List<CustomerReportTemplateData>>>(request);
            if (response.Success && response.Data.Count > 0)
            {
                var reportRequest = CreateRequest(Method.POST, "/CustomerReport/GetImagesForTemplates");
                reportRequest.AddJsonBody(response.Data);
                var reportResponse = Execute<ResultObject<Dictionary<Guid, List<string>>>>(reportRequest, isReportRequest: true);

                if (reportResponse.Success)
                {
                    var templateFiles = new Dictionary<Guid, IEnumerable<CustomerImages>>();
                    var customerImages = new List<CustomerImages>();
                    foreach (var templateKey in reportResponse.Data.Keys)
                    {
                        List<string> images;
                        reportResponse.Data.TryGetValue(templateKey, out images);
                        foreach (var image in images)
                        {
                            var customerImage = GetImage(wellId, image);
                            if (customerImage.Success)
                            {
                                customerImages.Add(customerImage.Data);
                            }
                            else
                            {
                                customerImages.Add(new CustomerImages() { FileName = image });
                            }
                        }
                        templateFiles.Add(templateKey, customerImages);
                    }
                    result.Data = templateFiles;
                }
                else
                {
                    result.AddMessage(reportResponse.Message);
                }
            }
            return result;

        }

        public ResultObject<CustomerImages> GetImage(Guid wellId, string imageName)
        {
            var request = CreateRequest(Method.GET, MaxSurveyApiEndPointConstants.GetImage);
            request.AddUrlSegment("wellid", wellId.ToString());
            request.AddUrlSegment("imagename", imageName);
            return Execute<ResultObject<CustomerImages>>(request);
        }

        public ResultObject BroadcastWellChange(Guid wellId, List<Guid> correctedSurveyIds)
        {
            var request = CreateRequest(Method.POST, MaxSurveyApiEndPointConstants.BroadcastWellChange);
            request.AddUrlSegment("wellid", wellId.ToString());
            request.AddJsonBody(correctedSurveyIds);
            return Execute<ResultObject>(request);
        }

        public ResultObject<LinkInsiteWellResponse> ActivateLinkToInsiteWell(LinkInsiteWellRequest searchRequest)
        {
            var request = CreateRequest(Method.POST, MaxSurveyApiEndPointConstants.ActivateLinkToInsiteWell);
            request.AddJsonBody(searchRequest);
            var result = Execute<ResultObject<LinkInsiteWellResponse>>(request);
            return result;
        }

        public ResultObject<bool> Ping()
        {
            var request = CreateRequest(Method.GET, MaxSurveyApiEndPointConstants.PingToServer);
            return Execute<ResultObject<bool>>(request);
        }

        public ResultObject<List<AppUser>> GetUsersByActiveStatus(bool isActive, Guid wellId)
        {
            var request = CreateRequest(Method.GET, MaxSurveyApiEndPointConstants.GetUsersByActiveStatus);
            request.AddUrlSegment("isActive", isActive.ToString());
            request.AddUrlSegment("wellid", wellId.ToString());
            return Execute<ResultObject<List<AppUser>>>(request);
        }

        public ResultObject<bool> UpdateUsersStatus(List<Guid> userIds, bool isActive)
        {
            var request = CreateRequest(Method.POST, MaxSurveyApiEndPointConstants.UpdateUsersStatus);
            request.AddUrlSegment("isActive", isActive.ToString());
            request.AddJsonBody(userIds);
            return Execute<ResultObject<bool>>(request);
        }

        public ResultObject<bool> IsAdmin()
        {
            var request = CreateRequest(Method.GET, MaxSurveyApiEndPointConstants.IsAdminUser);
            return Execute<ResultObject<bool>>(request);
        }

        public ResultObject<bool> AddAdminUser(AdminUser adminUser)
        {
            var request = CreateRequest(Method.POST, MaxSurveyApiEndPointConstants.AddAdminUser);
            request.AddJsonBody(adminUser);
            return Execute<ResultObject<bool>>(request);
        }

        public ResultObject<bool> RemoveAdminUser(AdminUser adminUser)
        {
            var request = CreateRequest(Method.POST, MaxSurveyApiEndPointConstants.RemoveAdminUser);
            request.AddJsonBody(adminUser);
            return Execute<ResultObject<bool>>(request);
        }

        public ResultObject<List<AdminUser>> GetAllAdminUsers()
        {
            var request = CreateRequest(Method.GET, MaxSurveyApiEndPointConstants.GetAllAdminUsers);
            return Execute<ResultObject<List<AdminUser>>>(request);
        }

        public ResultObject<List<BgsWebsiteInfo>> GetAllBgsWebsiteInfo()
        {
            var request = CreateRequest(Method.GET, MaxSurveyApiEndPointConstants.GetBgsWebsites);
            return Execute<ResultObject<List<BgsWebsiteInfo>>>(request);
        }

        public ResultObject<string> VerifyTestConnection(BgsWebsiteInfo info)
        {
            var request = CreateRequest(Method.POST, MaxSurveyApiEndPointConstants.TestBgsWebsiteForClient);
            request.AddJsonBody(info);
            return Execute<ResultObject<string>>(request);
        }

        public ResultObject<Guid> AddBgsWebsiteInfo(BgsWebsiteInfo websiteInfo, string username = null)
        {
            var request = CreateRequest(Method.PUT, MaxSurveyApiEndPointConstants.AddBgsWebsite);
            request.AddJsonBody(websiteInfo);
            return Execute<ResultObject<Guid>>(request);
        }

        public ResultObject DeleteBgsWebsiteInfo(Guid id)
        {
            var request = CreateRequest(Method.DELETE, MaxSurveyApiEndPointConstants.DeleteBgsWebsite);
            request.AddUrlSegment("id", id.ToString());
            return Execute<ResultObject>(request);
        }

        public ResultObject UpdateObservatoryGap(ObservatoryUpdateInformation updateInformation)
        {
            var request = CreateRequest(Method.POST, MaxSurveyApiEndPointConstants.UpdateObservatoryGap);
            request.AddJsonBody(updateInformation);
            return Execute<ResultObject<Guid>>(request);
        }

        public ResultObject ForceDeleteWell(Guid id)
        {
            var request = CreateRequest(Method.DELETE, MaxSurveyApiEndPointConstants.DeleteWellForcely);
            request.AddUrlSegment("id", id.ToString());
            return Execute<ResultObject>(request);
        }

        public ResultObject<DataTable> ExecuteQuery(string query)
        {
            var request = CreateRequest(Method.POST, MaxSurveyApiEndPointConstants.ExecuteQuery);
            var zippedContent = GZipCompression.Zip(_serializer.SerializeToStringBuilder(query));
            request.AddFileBytes("Data", zippedContent, "Data");
            return Execute<ResultObject<DataTable>>(request);
        }

        public ResultObject<ServerMetaData> GetWellStatus()
        {
            var request = CreateRequest(Method.GET, MaxSurveyApiEndPointConstants.GetWellStatus);
            return Execute<ResultObject<ServerMetaData>>(request);
        }
        public ResultObject<CpuHealthStat> GetCpuHealthMonitor()
        {
            var request = CreateRequest(Method.GET, MaxSurveyApiEndPointConstants.GetCpuHealthMonitor);
            return Execute<ResultObject<CpuHealthStat>>(request);
        }

        public ResultObject<DiskHealthStat> GetDriveSpaceMonitor()
        {
            var request = CreateRequest(Method.GET, MaxSurveyApiEndPointConstants.GetDriveSpaceMonitor);
            return Execute<ResultObject<DiskHealthStat>>(request);
        }

        public ResultObject<CustomerReportTemplateData> DownloadMetaData(Guid id)
        {
            ResultObject<CustomerReportTemplateData> result = new ResultObject<CustomerReportTemplateData>();
            var request = CreateRequest(Method.GET, MaxSurveyApiEndPointConstants.GetMetadata);
            request.AddUrlSegment("wellid", id.ToString());
            //return Execute<ResultObject<CustomerReportTemplateData>>(request);
            var response = Execute<ResultObject<ReportPayload>>(request);
            if (response.Success && response.Data != null)
            {
                var reportRequest = CreateRequest(Method.POST, "/CustomerReport/DownloadMetaData");
                reportRequest.AddJsonBody(response.Data);
                result = Execute<ResultObject<CustomerReportTemplateData>>(reportRequest, isReportRequest: true);
            }
            return result;
        }

        public ResultObject<bool> SwitchBgsWebsite()
        {
            var request = CreateRequest(Method.GET, MaxSurveyApiEndPointConstants.SwitchBgsWebsite);
            return Execute<ResultObject<bool>>(request);
        }

        public ResultObject<BgsDataPoint> GetHyperCubePoint(string hyperCubeId, BgsDataPoint requestedBgsDataPoint)
        {
            var request = CreateRequest(Method.PUT, MaxSurveyApiEndPointConstants.GetHyperCubePoint);
            request.AddUrlSegment("HypercubeID", hyperCubeId);
            request.AddJsonBody(requestedBgsDataPoint);
            return Execute<ResultObject<BgsDataPoint>>(request);
        }

        public ResultObject<List<ResultObject<BgsDataPoint>>> GetBgsDataForSurveys(string hyperCubeId, IEnumerable<BgsDataPoint> requestedBgsDataPoint)
        {
            var request = CreateRequest(Method.POST, MaxSurveyApiEndPointConstants.GetHyperCubePoints);
            request.AddUrlSegment("HypercubeID", hyperCubeId);
            request.AddJsonBody(requestedBgsDataPoint);
            return Execute<ResultObject<List<ResultObject<BgsDataPoint>>>>(request);
        }

        public ResultObject<List<ObservatoryReading>> GetFutureObservatoryReadings(Guid stationId)
        {
            var request = CreateRequest(Method.GET, MaxSurveyApiEndPointConstants.GetFutureObservatoryReadings);
            request.AddParameter("stationId", stationId.ToString());
            return Execute<ResultObject<List<ObservatoryReading>>>(request);
        }

        public ResultObject DeleteObservatoryReadings(List<Guid> readingIds)
        {
            var request = CreateRequest(Method.DELETE, MaxSurveyApiEndPointConstants.DeleteObservatoryReadings);
            request.AddJsonBody(readingIds);
            return Execute<ResultObject>(request);
        }



        public ResultObject<List<HypercubeWebsiteInfo>> GetHypercubeWebSites(bool showActiveOnly)
        {
            var request = CreateRequest(Method.GET, MaxSurveyApiEndPointConstants.GetHyperCubeWebSites);
            request.AddUrlSegment("showActiveOnly", showActiveOnly.ToString());
            return Execute<ResultObject<List<HypercubeWebsiteInfo>>>(request);
        }

        public ResultObject AddHypercubeWebSite(HypercubeWebsiteInfo hypercubeWebsite)
        {
            var request = CreateRequest(Method.POST, MaxSurveyApiEndPointConstants.AddHyperCubeWebSite);
            request.AddJsonBody(hypercubeWebsite);
            return Execute<ResultObject>(request);
        }

        public ResultObject DeleteHypercubeWebSite(Guid hyperCubeId)
        {
            var request = CreateRequest(Method.DELETE, MaxSurveyApiEndPointConstants.DeleteHyperCubeWebSite);
            request.AddUrlSegment("hyperCubeId", hyperCubeId.ToString());
            return Execute<ResultObject>(request);
        }

        #region ToolCode
        public ResultObject<Guid> AddToolCode(OdisseusToolCode toolCodeFile, OdisseusToolCodeData file)
        {
            var request = CreateRequest(Method.POST, MaxSurveyApiEndPointConstants.AddToolCode);
            request.AddParameter("jsonstring", JsonConvert.SerializeObject(toolCodeFile));
            request.AddFile("name", file.Data, "template.FileName");
            var a = Execute<ResultObject<Guid>>(request);
            return a;
        }

        public ResultObject DeleteToolCode(Guid fileId)
        {
            var request = CreateRequest(Method.DELETE, MaxSurveyApiEndPointConstants.ToolCode);
            request.AddUrlSegment("id", fileId.ToString());
            return Execute<ResultObject>(request);
        }

        public ResultObject<OdisseusToolCodeData> DownloadToolCode(Guid fileId)
        {
            var request = CreateRequest(Method.GET, MaxSurveyApiEndPointConstants.DownloadToolCode);
            request.AddUrlSegment("id", fileId.ToString());
            return Execute<ResultObject<OdisseusToolCodeData>>(request);
        }

        public ResultObject<OdisseusToolCode> GetToolCodeMetaData(Guid fileId)
        {
            var request = CreateRequest(Method.GET, MaxSurveyApiEndPointConstants.ToolCode);
            request.AddUrlSegment("id", fileId.ToString());
            return Execute<ResultObject<OdisseusToolCode>>(request);
        }

        public ResultObject<Guid> UploadToolCode(OdisseusToolCodeData file)
        {
            var request = CreateRequest(Method.PUT, MaxSurveyApiEndPointConstants.UploadToolCodeContents);
            //request.AddHeader("Content-Type", "application/octet-stream"); Not required for aspCore 2.2
            request.AddFile("name", file.Data, "template.FileName");
            return Execute<ResultObject<Guid>>(request);
        }

        public ResultObject<List<OdisseusToolCode>> GetAllToolCodeFiles()
        {
            var request = CreateRequest(Method.GET, MaxSurveyApiEndPointConstants.GetToolCodeFiles);
            return Execute<ResultObject<List<OdisseusToolCode>>>(request);
        }

        public ResultObject<List<OdisseusToolCodeParams>> GetAllToolCodeParamsById(Guid toolCodeId)
        {
            var request = CreateRequest(Method.GET, MaxSurveyApiEndPointConstants.GetToolCodeParamsById);
            request.AddUrlSegment("toolCodeId", toolCodeId.ToString());
            return Execute<ResultObject<List<OdisseusToolCodeParams>>>(request);
        }

        public ResultObject<BgsDataPoint> GetHyperCubePoint(BgsHyperCubeRequestHeader bgsHyperCubeRequestHeader)
        {
            var request = CreateRequest(Method.POST, MaxSurveyApiEndPointConstants.GetBgsHyperCubePoint, isBgsRequest: true);
            request.AddJsonBody(bgsHyperCubeRequestHeader);
            return Execute<ResultObject<BgsDataPoint>>(request);
        }

        public ResultObject<AuditLog> LogAuditData(Guid id)
        {
            //NOT REQUIRED FOR NOW, if required client audit we can implement
            throw new NotImplementedException();
        }

        public ResultObject<AuditLog> LogAuditData(DataModelBase entity, AuditType auditType = AuditType.Normal, string data = "")
        {
            //NOT REQUIRED FOR NOW, if required client audit we can implement
            throw new NotImplementedException();
        }

        public ResultObject<List<ApiServerSettings>> GetBackupServers()
        {
            var request = CreateRequest(Method.GET, MaxSurveyApiEndPointConstants.ServersRoot);
            return Execute<ResultObject<List<ApiServerSettings>>>(request);
        }

        public ResultObject DeleteBackupServer(Guid id)
        {
            var request = CreateRequest(Method.DELETE, MaxSurveyApiEndPointConstants.BackupServer);
            request.AddUrlSegment("id", id.ToString());
            return Execute<ResultObject<List<ApiServerSettings>>>(request);
        }

        public ResultObject<Guid> AddBackupServer(ApiServerSettings apiServerSettings)
        {
            var request = CreateRequest(Method.PUT, MaxSurveyApiEndPointConstants.ServersRoot);
            request.AddJsonBody(apiServerSettings);
            return Execute<ResultObject<Guid>>(request);
        }

        public ResultObject<BgsWebsiteInfo> GetBgsWebsiteInfo(Guid id)
        {
            var request = CreateRequest(Method.GET, MaxSurveyApiEndPointConstants.BgsWebsite);
            request.AddUrlSegment("id", id.ToString());
            return Execute<ResultObject<BgsWebsiteInfo>>(request);
        }

        public ResultObject<AsaGlobalRule> GetAsaGlobalRule(Guid id)
        {
            var request = CreateRequest(Method.GET, MaxSurveyApiEndPointConstants.AsaGlobalRule);
            request.AddUrlSegment("id", id.ToString());
            return Execute<ResultObject<AsaGlobalRule>>(request);
        }

        public ResultObject<AsaGlobalPreConditionRule> GetAsaPreConditonRule(Guid id)
        {
            var request = CreateRequest(Method.GET, MaxSurveyApiEndPointConstants.AsaGlobalPreConditionRule);
            request.AddUrlSegment("id", id.ToString());
            return Execute<ResultObject<AsaGlobalPreConditionRule>>(request);
        }

        public ResultObject<CustomerReportTemplate> GetReportTemplate(Guid templateId)
        {
            var request = CreateRequest(Method.GET, MaxSurveyApiEndPointConstants.GetReportTemplate);
            request.AddUrlSegment("id", templateId.ToString());
            return Execute<ResultObject<CustomerReportTemplate>>(request);
        }

        public ResultObject<Well> GetWellInfo(Guid wellId)
        {
            var request = CreateRequest(Method.GET, MaxSurveyApiEndPointConstants.GetWellInfo);
            request.AddUrlSegment("id", wellId.ToString());
            return Execute<ResultObject<Well>>(request);
        }

        public ResultObject<List<Well>> GetWellsBasicInfos(List<Guid> wellIds)
        {
            var request = CreateRequest(Method.POST, MaxSurveyApiEndPointConstants.GetWellsBasicInfos);
            request.AddJsonBody(wellIds);
            return Execute<ResultObject<List<Well>>>(request);
        }
    }
}
#endregion