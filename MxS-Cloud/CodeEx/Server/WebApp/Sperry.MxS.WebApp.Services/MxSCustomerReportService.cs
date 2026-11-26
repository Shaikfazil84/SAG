using DocumentFormat.OpenXml.Office2016.Excel;
using Microsoft.AspNetCore.Http;
using Sperry.MxS.Core.Common.Constants;
using Sperry.MxS.Core.Common.Constants.Routes.DataProvider;
using Sperry.MxS.Core.Common.Constants.Routes.ReportController;
using Sperry.MxS.Core.Common.Enums;
using Sperry.MxS.Core.Common.Helpers;
using Sperry.MxS.Core.Common.Interfaces.IServiceManager;
using Sperry.MxS.Core.Common.Models;
using Sperry.MxS.Core.Common.Models.CustomerReport;
using Sperry.MxS.Core.Common.Models.Ifs;
using Sperry.MxS.Core.Common.Models.Results;
using Sperry.MxS.Core.Common.Requests;
using Sperry.MxS.Core.Common.Results;
using Sperry.MxS.WebApp.Common.Interfaces;
using Sperry.MxS.WebApp.Common.Models;
using Sperry.MxS.WebApp.Common.Services;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sperry.MxS.WebApp.Services
{
    public class MxSCustomerReportService : IMxSCustomerReportService
    {
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IMxSDataProviderCommunicator _dataProviderCommunicator;
        private readonly IMxSReportingCommunicator _reportingCommunicator;
        private readonly IMxSWellService _wellService;
        private readonly IServerRealtimeService _serverRealtimeService;
        private readonly IMxSIfsService _ifsService;

        public MxSCustomerReportService(IMxSDataProviderCommunicator mxSDataProviderServiceBase, IMxSReportingCommunicator mxSReportingCommunicator, IHttpContextAccessor httpContextAccessor, IMxSWellService wellService, IServerRealtimeService serverRealtimeService, IMxSIfsService ifsService)
        {
            _dataProviderCommunicator = mxSDataProviderServiceBase;
            _reportingCommunicator = mxSReportingCommunicator;
            _httpContextAccessor = httpContextAccessor;
            _wellService = wellService;
            _serverRealtimeService = serverRealtimeService;
            _ifsService = ifsService;
        }

        public ResultObject<List<CustomerReportTemplate>> GetMasterTemplates(string accessToken)
        {
            return _dataProviderCommunicator.GetServerResponse<List<CustomerReportTemplate>>($"{DataProviderRouteConstants.GetMasterTemplates}", accessToken);
        }

        public ResultObject<CustomerReportResult<CustomerReport>> GenerateFromMasterTemplate(string accessToken, Guid templateId, Guid wellId, ReportParameters reportParameters)
        {
            ReportPayload payload = new ReportPayload();
            payload.TemplatesData.Add(GetReportTemplateData(templateId).Data);
            payload.CompressedWell = _wellService.GetWell(accessToken, wellId);
            payload.CustomerReport = GetCustomerReport(accessToken, wellId);
            payload.CustomerReportData = DownloadReport(accessToken, wellId);
            payload.CustomerImages = GetAllCustomerImages(wellId).Data;
            payload.ReportParameters = reportParameters;
            payload.IfsResults = ResolveLatestIfsResults(accessToken, wellId);
            
            var result = _reportingCommunicator.PostToServer<CustomerReportResult<CustomerReport>>($"{CustomerReportRouteConstants.GenerateFromMasterTemplate}?userName={RequestInfoHelper.GetEmailFromToken(accessToken)}", payload);
            
            // Automatically save the generated report to database
            if (result != null && result.Success && result.Data != null && result.Data.Success && result.Data.Data != null)
            {
                string userName = RequestInfoHelper.GetEmailFromToken(accessToken);
                ResultObject<Well> wellResult = _wellService.GetWellInfo(accessToken, wellId);
                
                if (wellResult.Success && wellResult.Data != null)
                {
                    if (userName.Equals(wellResult.Data.LockedBy, StringComparison.OrdinalIgnoreCase))
                    {
                        // Save CustomerReportData and CustomerReport to database
                        SaveCustomerReportData(result.Data.Data.ReportData);
                        SaveCustomerReport(result.Data.Data);
                        
                        // Broadcast update notification
                        _serverRealtimeService.BroadcastCustomerReportGeneratedForWell(wellId);
                    }
                }
            }
            
            return result;
        }

        public ReportPayload GenerateFromMasterTemplateWpf(string accessToken, Guid templateId, Guid wellId, ReportParameters reportParameters)
        {
            ReportPayload payload = new ReportPayload();
            payload.TemplatesData.Add(GetReportTemplateData(templateId).Data);
            payload.CompressedWell = _wellService.GetWell(accessToken, wellId);
            payload.CustomerReport = GetCustomerReport(accessToken, wellId);
            payload.CustomerReportData = DownloadReport(accessToken, wellId);
            payload.CustomerImages = GetAllCustomerImages(wellId).Data;

            return payload;

            //return _reportingCommunicator.PostToServer<CustomerReportResult<CustomerReport>>($"{CustomerReportRouteConstants.GenerateFromMasterTemplate}?templateId={templateId}&wellId={wellId}&userName={RequestInfoHelper.GetEmailFromToken(accessToken)}", reportParameters, accessToken);
        }

        public ResultObject<CustomerReport> GetCustomerReport(string accessToken, Guid wellId)
        {
            return _dataProviderCommunicator.GetServerResponse<CustomerReport>($"{DataProviderRouteConstants.GetCustomerReport}?wellId={wellId}", accessToken);
        }

        public ResultObject<CustomerReportData> DownloadReport(string accessToken, Guid wellId)
        {
            return _dataProviderCommunicator.GetServerResponse<CustomerReportData>($"{DataProviderRouteConstants.DownloadReport}?wellId={wellId}", accessToken);
        }

        public ResultObject<CustomerReportTemplateData> DownloadTemplate(string accessToken, Guid templateId)
        {
            return _dataProviderCommunicator.GetServerResponse<CustomerReportTemplateData>($"{DataProviderRouteConstants.DownloadTemplate}?templateId={templateId}", accessToken);
        }

        public ResultObject<CustomerReportTemplate> GetReportTemplate(string accessToken, Guid templateId)
        {
            return _dataProviderCommunicator.GetServerResponse<CustomerReportTemplate>($"{DataProviderRouteConstants.GetReportTemplate}?templateId={templateId}", accessToken);
        }

        public ResultObject<Dictionary<Guid, Dictionary<string, CustomerReportChartInfo>>> GetChartsForTemplatesWebclient(string accessToken, List<Guid> templates)
        {
            return _reportingCommunicator.PostToServer<Dictionary<Guid, Dictionary<string, CustomerReportChartInfo>>>($"{CustomerReportRouteConstants.GetChartsForTemplatesWebclient}", templates, accessToken);
        }

        public ResultObject<List<CustomerReportTemplateData>> GetChartsForTemplatesWpf(string accessToken, List<Guid> templates)
        {
            ResultObject<List<CustomerReportTemplateData>> result = new ResultObject<List<CustomerReportTemplateData>> { Data = new List<CustomerReportTemplateData>() };
            foreach (var templateId in templates)
            {
                ResultObject<CustomerReportTemplateData> templateDataResult = GetReportTemplateData(templateId);
                if (templateDataResult.Success && templateDataResult.Data != null)
                {
                    result.Data.Add(templateDataResult.Data);
                }
                else
                {
                    result.AddError(templateDataResult.Message);
                }
            }
            return result;

            //return _reportingCommunicator.PostToServer<Dictionary<Guid, Dictionary<string, CustomerReportChartInfo>>>($"{CustomerReportRouteConstants.GetChartsForTemplates}", templates, accessToken);
        }

        public ReportPayload DownloadMetaData(string accessToken, Guid wellId, Guid? ifsSessionId = null)
        {
            ReportPayload payload = new ReportPayload();
            payload.CompressedWell = _wellService.GetWell(accessToken, wellId);
            payload.CustomerImages = GetAllCustomerImages(wellId).Data;
            
            // Load CustomerReport metadata from database
            payload.CustomerReport = GetCustomerReport(accessToken, wellId);
            
            // Load CustomerReportData (binary report) from database
            payload.CustomerReportData = DownloadReport(accessToken, wellId);

            if (ifsSessionId.HasValue)
            {
                payload.IfsResults = _ifsService.GetIfsResults(accessToken, ifsSessionId.Value);
            }
            
            return payload;

            //return _reportingCommunicator.GetServerResponse<CustomerReportTemplateData>($"{CustomerReportRouteConstants.DownloadMetaData}?wellId={wellId}", accessToken);
        }

        public ResultObject DeleteImages(string accessToken, Guid wellId)
        {
            return _dataProviderCommunicator.PostToServer<bool>($"{DataProviderRouteConstants.DeleteImages}", wellId, accessToken);
        }

        public ResultObject<CustomerReportResult<CustomerReport>> GenerateFromSubReportTemplates(string accessToken, IEnumerable<CustomerReportTemplate> subreportTemplates, Guid wellId, ReportParameters reportParameters)
        {
            var result = _reportingCommunicator.PostToServer<CustomerReportResult<CustomerReport>>($"{CustomerReportRouteConstants.GenerateFromSubReportTemplates}?templates={subreportTemplates}&wellId={wellId}&user={RequestInfoHelper.GetEmailFromToken(accessToken)}", reportParameters, accessToken);
            
            // Automatically save the generated report to database
            if (result != null && result.Success && result.Data != null && result.Data.Success && result.Data.Data != null)
            {
                string userName = RequestInfoHelper.GetEmailFromToken(accessToken);
                ResultObject<Well> wellResult = _wellService.GetWellInfo(accessToken, wellId);
                
                if (wellResult.Success && wellResult.Data != null)
                {
                    if (userName.Equals(wellResult.Data.LockedBy, StringComparison.OrdinalIgnoreCase))
                    {
                        // Save CustomerReportData and CustomerReport to database
                        SaveCustomerReportData(result.Data.Data.ReportData);
                        SaveCustomerReport(result.Data.Data);
                        
                        // Broadcast update notification
                        _serverRealtimeService.BroadcastCustomerReportGeneratedForWell(wellId);
                    }
                }
            }
            
            return result;
        }

        public ResultObject<Dictionary<Guid, IEnumerable<CustomerImages>>> GetImagesForTemplatesWebclient(string accessToken, Guid wellId, List<Guid> templateIds)
        {
            return _reportingCommunicator.PostToServer<Dictionary<Guid, IEnumerable<CustomerImages>>>($"{CustomerReportRouteConstants.GetImagesForTemplatesWebclient}?wellId={wellId}", templateIds);
        }

        public ResultObject<List<CustomerReportTemplateData>> GetImagesForTemplatesWpf(string accessToken, Guid wellId, List<Guid> templateIds)
        {
            ResultObject<List<CustomerReportTemplateData>> result = new ResultObject<List<CustomerReportTemplateData>> { Data = new List<CustomerReportTemplateData>() };
            foreach (var templateId in templateIds)
            {
                ResultObject<CustomerReportTemplateData> templateDataResult = GetReportTemplateData(templateId);
                if (templateDataResult.Success && templateDataResult.Data != null)
                {
                    result.Data.Add(templateDataResult.Data);
                }
                else
                {
                    result.AddError(templateDataResult.Message);
                }
            }
            return result;

            //return _reportingCommunicator.PostToServer<Dictionary<Guid, IEnumerable<CustomerImages>>>($"{CustomerReportRouteConstants.GetImagesForTemplates}?wellId={wellId}", templateIds, accessToken);
        }

        public ResultObject<CustomerImages> GetImage(string accessToken, Guid wellId, string imageName)
        {
            return _dataProviderCommunicator.GetServerResponse<CustomerImages>($"{DataProviderRouteConstants.GetImage}?wellId={wellId}&imageName={imageName}", accessToken);
        }

        public ResultObject<List<CustomerReportTemplate>> GetSubReportTemplates(string accessToken)
        {
            return _dataProviderCommunicator.GetServerResponse<List<CustomerReportTemplate>>($"{DataProviderRouteConstants.GetSubReportTemplates}", accessToken);
        }

        public ResultObject<Guid> AddTemplate(string accessToken, CustomerReportTemplate customerReportTemplate)
        {
            return _dataProviderCommunicator.PostToServer<Guid>($"{DataProviderRouteConstants.AddTemplate}?userName={RequestInfoHelper.GetEmailFromToken(accessToken)}", customerReportTemplate, accessToken);
        }

        public ResultObject DeleteTemplate(string accessToken, Guid id)
        {
            return _dataProviderCommunicator.GetServerResponse<bool>($"{DataProviderRouteConstants.DeleteTemplate}?Id={id}", accessToken);
        }

        //public ResultObject<Guid> UploadTemplate(string accessToken, CustomerReportTemplateData templateData)
        //{
        //    return _dataProviderCommunicator.PostToServer<Guid>($"{DataProviderRouteConstants.UploadTemplate}", templateData, accessToken);
        //}

        //public ResultObject<Guid> UploadCustomerImages(string accessToken, CustomerImages customerImage)
        //{
        //    return _dataProviderCommunicator.PostToServer<Guid>($"{DataProviderRouteConstants.UploadCustomerImages}", customerImage, accessToken);
        //}

        public ResultObject<Guid> UploadData(string accessToken, Guid wellId, JobRequest jobRequest)
        {
            return _dataProviderCommunicator.PostToServer<Guid>($"{DataProviderRouteConstants.UploadData}?wellId={wellId}", jobRequest, accessToken);
        }

        public ResultObject SaveCustomerReportData(string accessToken, Guid wellId, CustomerReportResult<CustomerReport> reportResult)
        {
            ResultObject result = new ResultObject();
            string userName = RequestInfoHelper.GetEmailFromToken(accessToken);
            ResultObject<Well> wellResult = _wellService.GetWellInfo(accessToken, wellId);
            if(wellResult.Success && wellResult.Data != null)
            {
                if (userName.Equals(wellResult.Data.LockedBy, StringComparison.OrdinalIgnoreCase))
                {
                    SaveCustomerReportData(reportResult?.Data?.ReportData);
                    SaveCustomerReport(reportResult?.Data);
                }
            }
            else
            {
                result.AddMessage(wellResult.Message);
            }
            _serverRealtimeService.BroadcastCustomerReportGeneratedForWell(wellId);
            return result;
        }

        public JobRequest ReadFilesForUploadData(JobRequest jobRequest)
        {
            if (_httpContextAccessor.HttpContext.Request.Form.Files.Count > 0)
            {
                foreach (IFormFile streamFile in _httpContextAccessor.HttpContext.Request.Form.Files)
                {
                    if (streamFile != null)
                    {
                        using (MemoryStream memoryStream = new MemoryStream())
                        {
                            streamFile.OpenReadStream();
                            streamFile.CopyTo(memoryStream);
                            jobRequest?.Files.Add(streamFile.FileName, memoryStream.ToArray());
                        }
                    }
                }
            }

            return jobRequest;
        }

        private ResultObject<CustomerReportTemplateData> GetReportTemplateData(Guid templateId)
        {
            return _dataProviderCommunicator.GetServerResponse<CustomerReportTemplateData>($"{DataProviderRouteConstants.DownloadTemplate}?templateId={templateId}");
        }

        private ResultObject<List<CustomerImages>> GetAllCustomerImages(Guid storeId)
        {
            return _dataProviderCommunicator.GetServerResponse<List<CustomerImages>>($"{DataProviderRouteConstants.GetAllCustomerImages}?storeId={storeId}");
        }

        private ResultObject<bool> SaveCustomerReportData(CustomerReportData customerReportData)
        {
            return _dataProviderCommunicator.PostToServer<bool>($"{DataProviderRouteConstants.SaveCustomerReportData}", customerReportData);
        }

        private ResultObject<bool> SaveCustomerReport(CustomerReport customerReport)
        {
            return _dataProviderCommunicator.PostToServer<bool>($"{DataProviderRouteConstants.SaveCustomerReport}", customerReport);
        }

        public ResultObject<CustomerReportTemplateData> ProcessMetaData(string accessToken, Guid wellId)
        {
            ReportPayload payload = new ReportPayload();
            payload.CompressedWell = _wellService.GetWell(accessToken, wellId);
            payload.CustomerImages = GetAllCustomerImages(wellId).Data;
            payload.IfsResults = ResolveLatestIfsResults(accessToken, wellId);

            return _reportingCommunicator.PostToServer<CustomerReportTemplateData>($"{CustomerReportRouteConstants.DownloadMetaData}", payload, accessToken);
        }

        private ResultObject<IfsResultsResponse> ResolveLatestIfsResults(string accessToken, Guid wellId)
        {
            ResultObject<List<IfsSession>> sessions = _ifsService.GetIfsSessionsByWell(accessToken, wellId, null);
            if (sessions != null && sessions.Success && sessions.Data != null && sessions.Data.Count > 0)
            {
                IfsSession latestSession = sessions.Data
                    .OrderByDescending(s => s.LastProcessedDate ?? s.CreatedDate)
                    .FirstOrDefault();
                if (latestSession != null)
                {
                    return _ifsService.GetIfsResults(accessToken, latestSession.Id);
                }
            }

            return new ResultObject<IfsResultsResponse>();
        }
    }
}
