using Sperry.MxS.Core.Common.Models.CustomerReport;
using Sperry.MxS.Reporting.Common.Models;
using Sperry.MxS.Core.Common.Models;
using Sperry.MxS.Core.Common.Results;
using Sperry.MxS.Reporting.Common.Interfaces;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Threading;
using Sperry.MxS.Core.Common.Helpers;
using Sperry.MxS.Core.Common.Models.Results;
using Sperry.MxS.Reporting.ReportDoc;
using Sperry.MxS.Reporting.ReportDoc.Interface;
using Sperry.MxS.Reporting.Common.Constants.Routes.DataProvider;
using Microsoft.Extensions.Logging;
using Sperry.MxS.Core.Common.Constants;
using System.Globalization;
using Newtonsoft.Json;
using Sperry.MxS.Reporting.Common.Models.Report;
using Sperry.MxS.Reporting.Common.Interfaces.IServiceManager;

namespace Sperry.MxS.Reporting.Services
{
    public class MxSCustomerReportService : IMxSCustomerReportService
    {
        private readonly ILogger _logger;
        private readonly IMxSCustomerReport _customerReport;
        private readonly IMxSReportTemplateRepository _templateRepository;
         private readonly IMxSDataProviderService _dataProviderService;

        //private readonly IMxSRealtimeService _mxSRealtimeService;

        public MxSCustomerReportService(ILoggerFactory loggerFactory, IMxSCustomerReport customerReport, IMxSReportTemplateRepository templateRepository, IMxSDataProviderService dataProviderService)
        {
            _logger = loggerFactory.CreateLogger<MxSCustomerReportService>();
            _customerReport = customerReport;
            _templateRepository = templateRepository;
            _dataProviderService = dataProviderService;
            //_mxSRealtimeService = mxSRealtimeService;
        }

        public CustomerReportResult<CustomerReport> GenerateMasterTemplate(ReportPayload payload, string username, bool isProcessing)
        {
            CustomerReportResult<CustomerReport> result = new CustomerReportResult<CustomerReport>();
            if (!isProcessing)
            {
                Func<Task> doAsync = async () =>
                {
                    isProcessing = true;
                    result = GenerateFromMasterTemplate(payload, username, isProcessing);
                };
                var staThread = new Thread(() =>
                {
                    doAsync();
                });
                staThread.CurrentCulture = GetCulterForReport();
                staThread.SetApartmentState(ApartmentState.STA);
                staThread.IsBackground = true;
                staThread.Start();
                staThread.Join();
                isProcessing = false;
            }
            else
            {
                result.AddError("Error on report generation. Another request is already in progress. Please try again later.");
            }
            return result;
        }

        public CustomerReportResult<CustomerReport> GenerateFromMasterTemplate(ReportPayload payload, string user, bool isProcessing)
        {
            CustomerReportResult<CustomerReport> result = new CustomerReportResult<CustomerReport>();
            try
            {
                ResultObject<byte[]> wellResult = payload.CompressedWell;
                if (wellResult.Success && wellResult.Data != null)
                {
                    Well well = GZipCompression.DecompressAndDeserialize<Well>(wellResult.Data);
                    CustomerReportTemplateData templateData = payload.TemplatesData.FirstOrDefault();
                    string templateFile = GenerateTemplateFileFromId(templateData.Id);
                    result = VerifyMissingImages(well, new List<string>() { templateFile }, payload.CustomerImages);
                    if (result.Success)
                    {
                        string generatedReportPath = Path.GetTempFileName();
                        HalReport reportResponse = _customerReport.GenerateReport(well, templateFile, generatedReportPath, payload.ReportParameters, payload.CustomerImages, payload.IfsResults?.Data);
                        result = ProcessReportResponse(well, user, reportResponse, templateData.Id, payload);
                        //TODO: Suhail - Implement SignalR
                        //_mxSRealtimeService.BroadcastCustomerReportGeneratedForWell(wellId);
                    }
                }
                else
                {
                    result.AddMessage(wellResult.Message);
                    _logger.LogCritical(0, wellResult.Message);
                }
            }
            catch (Exception ex)
            {
                var errorMsg = "Error on report generation template";
                result.AddMessageWithException(errorMsg, ex);
                _logger.LogCritical(0, ex, errorMsg);
            }
            return result;
        }

        public ResultObject<Dictionary<Guid, List<string>>> GetImagesForTemplatesWpf(List<CustomerReportTemplateData> templatesData)
        {
            ResultObject<Dictionary<Guid, List<string>>> result = new ResultObject<Dictionary<Guid, List<string>>>();
            var filesToClean = new List<string>();
            try
            {
                Dictionary<Guid, List<string>> images = new Dictionary<Guid, List<string>>();
                //var templateFiles = new Dictionary<Guid, IEnumerable<CustomerImages>>();
                foreach (var templatedata in templatesData)
                {
                    string templateFile = GenerateTemplateFileFromId(templatedata.Id);
                    //filesToClean.Add(templateFile);
                    List<string> imageNames = _customerReport.GetImagesForTemplates(new List<string>() { templateFile }).ToList();
                    images.Add(templatedata.Id, imageNames);
                    // TODO: Suhail - Handled in Client
                    //var customerImages = new List<CustomerImages>();
                    //foreach (var image in images)
                    //{
                    //    var customerImage = GetImage(well.Id, image);
                    //    if (customerImage.Success)
                    //    {
                    //        customerImages.Add(customerImage.Data);
                    //    }
                    //    else
                    //    {
                    //        customerImages.Add(new CustomerImages() { FileName = image });
                    //    }
                    //}
                    //templateFiles.Add(templatedata.Id, customerImages);
                }
                result.Data = images;
                //result.Data = templateFiles;
            }
            catch (Exception ex)
            {
                var errorMsg = $"GetImagesForTemplates";
                result.AddMessageWithException(errorMsg, ex);
                _logger.LogCritical(0, ex, errorMsg);
            }
            finally
            {
                FileCleanup(result, filesToClean);
            }
            return result;

        }

        public ResultObject<Dictionary<Guid, IEnumerable<CustomerImages>>> GetImagesForTemplates(Guid wellId, IEnumerable<Guid> templates)
        {
            var result = new ResultObject<Dictionary<Guid, IEnumerable<CustomerImages>>>();
            var filesToClean = new List<string>();
            try
            {
                var templateFiles = new Dictionary<Guid, IEnumerable<CustomerImages>>();
                foreach (var templateId in templates)
                {
                    var templateFile = GenerateTemplateFileFromId(templateId);
                    //filesToClean.Add(templateFile);
                    var images = _customerReport.GetImagesForTemplates(new List<string>() { templateFile });
                    var customerImages = new List<CustomerImages>();
                    foreach (var image in images)
                    {
                        var customerImage = _dataProviderService.GetImage(wellId, image);
                        if (customerImage.Success)
                        {
                            customerImages.Add(customerImage.Data);
                        }
                        else
                        {
                            customerImages.Add(new CustomerImages() { FileName = image });
                        }
                    }
                    templateFiles.Add(templateId, customerImages);
                }
                result.Data = templateFiles;
            }
            catch (Exception ex)
            {
                var errorMsg = $"GetImagesForTemplates";
                result.AddMessageWithException(errorMsg, ex);
                _logger.LogCritical(0, ex, errorMsg);
            }
            finally
            {
                FileCleanup(result, filesToClean);
            }
            return result;

        }


        public ResultObject<Dictionary<Guid, Dictionary<string, CustomerReportChartInfo>>> GetChartsForTemplates(List<Guid> templates)
        {
            var result = new ResultObject<Dictionary<Guid, Dictionary<string, CustomerReportChartInfo>>>();

            Dictionary<Guid, string> templateFiles = new Dictionary<Guid, string>();
            foreach (var template in templates)
            {
                 templateFiles.Add(template, GenerateTemplateFileFromId(template));
            }
            var charts = _customerReport.GetChartsForTemplates(templateFiles);
            result.Data = charts;
            return result;
        }

        public ResultObject<Dictionary<Guid, Dictionary<string, CustomerReportChartInfo>>> GetChartsForTemplatesWpf(List<CustomerReportTemplateData> templatesData)
        {
            var result = new ResultObject<Dictionary<Guid, Dictionary<string, CustomerReportChartInfo>>>();

            Dictionary<Guid, string> templateFiles = new Dictionary<Guid, string>();
            foreach (var template in templatesData)
            {
                templateFiles.Add(template.Id, GenerateTemplateFileFromId(template.Id));
            }
            var charts = _customerReport.GetChartsForTemplates(templateFiles);
            result.Data = charts;
            return result;
        }

        private string GenerateTemplateFileFromId(Guid templateId)
        {
            return _templateRepository.Get(templateId).FullName;
        }

        private CustomerReportResult<CustomerReport> ProcessReportResponse(Well well, string userName, HalReport reportResponse, Guid? templateId, ReportPayload payload)
        {
            CustomerReportResult<CustomerReport> result = new CustomerReportResult<CustomerReport>();
            if (!reportResponse.ErrorMessages.Any() && File.Exists(reportResponse.ReturnUri.LocalPath))
            {
                result.Data = SaveReportToDatabase(well, userName, reportResponse, templateId, payload);
            }
            else
            {
                reportResponse.ErrorMessages.ForEach((error) => result.AddError(error));
            }
            return result;
        }

        private CustomerReport SaveReportToDatabase(Well well, string userName, HalReport reportResult, Guid? templateId, ReportPayload payload)
        {
            byte[] reportBytes = File.ReadAllBytes(reportResult.ReturnUri.LocalPath);
            ResultObject<CustomerReport> customerReportResponse = payload.CustomerReport;
            //var customerReportResponse = GetCustomerReport(well.Id);

            ResultObject<CustomerReportData> reportDataResponse = payload.CustomerReportData;
            //var reportDataResponse = DownloadReport(well.Id);

            CustomerReport customerReport = null;
            CustomerReportData reportData = null;

            if (userName.Equals(well.LockedBy, StringComparison.OrdinalIgnoreCase))
            {
                if (customerReportResponse.Success && reportDataResponse.Success)
                {
                    customerReport = customerReportResponse.Data;

                    reportData = reportDataResponse.Data;

                    reportData.UpdateFrom(new CustomerReportData() { ReportData = reportBytes, WellId = well.Id });

                    customerReport.ReportData = reportData;
                    customerReport.TemplateId = templateId.HasValue ? templateId : null;
                    customerReport.LastEditedBy = userName;
                }
                else
                {
                    customerReport = CreateCustomerReport(well, userName, templateId, reportBytes);
                    reportData = customerReport.ReportData;
                }
                // TODO: Suhail - Review Implemented in WebApp
                //SaveCustomerReportData(reportData);
                //SaveCustomerReport(customerReport);
            }
            else
            {
                customerReport = CreateCustomerReport(well, userName, templateId, reportBytes);
            }

            return customerReport;
        }

        private CustomerReportResult<CustomerReport> VerifyMissingImages(Well well, IEnumerable<string> templateFiles, List<CustomerImages> customerImages = null)
        {
            var result = new CustomerReportResult<CustomerReport>();
            var missingImages = _customerReport.GetMissingImagesForTemplates(well, templateFiles, customerImages);
            if (missingImages.Any())
            {
                result.AddMissingImageError(missingImages);
            }
            return result;
        }

        public ResultObject<CustomerReportTemplateData> DownloadMetaData(ReportPayload payload)
        {
            var result = new ResultObject<CustomerReportTemplateData>();
            var metafilePath = Path.GetTempFileName().Replace(".tmp", ".xml");
            try
            {
                ResultObject<byte[]> wellResult = payload?.CompressedWell;
                if (wellResult.Success && wellResult.Data != null)
                {
                    Well well = GZipCompression.DecompressAndDeserialize<Well>(wellResult.Data);
                    _customerReport.CreateReportDataFile(well, metafilePath, null, payload.CustomerImages, payload.IfsResults?.Data);
                    if (File.Exists(metafilePath))
                    {
                        byte[] reportBytes = File.ReadAllBytes(metafilePath);
                        if (reportBytes.Count() > 0)
                        {
                            result.Data = new CustomerReportTemplateData { Data = reportBytes };
                        }
                        else
                        {
                            result.AddError("Metadata not generated, content");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                var errorMsg = "Error on DownloadMetaData";
                result.AddMessageWithException(errorMsg, ex);
                _logger.LogCritical(0, ex, errorMsg);
            }
            finally
            {
                try
                {
                    File.Delete(metafilePath);
                }
                catch { }

            }
            return result;
        }

        public CustomerReportResult<CustomerReport> GenerateFromSubReportTemplates(ReportPayload payload, string user)
        {
            CustomerReportResult<CustomerReport> result = new CustomerReportResult<CustomerReport>();

            ResultObject<byte[]> wellResult = new ResultObject<byte[]>();
            Well well = null;
            if (wellResult.Success && wellResult.Data != null)
            {
                well = GZipCompression.DecompressAndDeserialize<Well>(wellResult.Data);
                try
                {
                    well.MagneticValuesNeedsUpdating = true;
                    well.CalculateMagneticInfomation();
                }
                catch { }
            }
            List<CustomerReportTemplate> templates = payload.SubreportTemplates;
            SetTemplateFiles(templates);

            result = VerifyMissingImages(well, templates.Select(s => s.TemplateFile));

            if (result.Success)
            {
                var generatedReportPath = Path.GetTempFileName();
                var reportResponse = _customerReport.GenerateReport(well, templates, generatedReportPath, payload.ReportParameters, payload.CustomerImages, payload.IfsResults?.Data);
                result = ProcessReportResponse(well, user, reportResponse, null, payload);
                //TODO: Suhail - Implement SignalR
                //_serverRealtimeService.Value.BroadcastCustomerReportGeneratedForWell(wellId);
            }

            return result;
        }

        public CustomerReportResult<CustomerReport> GenerateSubReportTemplates(ReportPayload payload, string userName)
        {
            CustomerReportResult<CustomerReport> result = new CustomerReportResult<CustomerReport>();
            var staThread = new Thread(() =>
            {
                result = GenerateFromSubReportTemplates(payload, userName);
            }
            );
            staThread.CurrentCulture = GetCulterForReport();
            staThread.SetApartmentState(ApartmentState.STA);
            staThread.Start();
            staThread.Join();

            return result;
        }

        private void SetTemplateFiles(IEnumerable<CustomerReportTemplate> templates)
        {
            templates.ToList().ForEach(template =>
            {
                template.TemplateFile = GenerateTemplateFileFromId(template.Id);
            });
        }

        private void FileCleanup<T>(ResultObject<T> result, List<string> filesToClean)
        {
            filesToClean.ForEach(file => File.Delete(file));
        }

        private static CustomerReport CreateCustomerReport(Well well, string userName, Guid? templateId, byte[] reportBytes)
        {
            return new CustomerReport(userName, well.Id, templateId)
            {
                ReportData = new CustomerReportData() { WellId = well.Id, ReportData = reportBytes, }
            };
        }

        private CultureInfo GetCulterForReport()
        {
            CultureInfo cultureInfo = new CultureInfo(MxSConstants.DefaultCultureCode);
            cultureInfo.DateTimeFormat.ShortDatePattern = MxSConstants.DefaultDatePattern;
            cultureInfo.DateTimeFormat.ShortDatePattern = MxSConstants.DefaultDatePattern;
            cultureInfo.DateTimeFormat.LongTimePattern = MxSConstants.DefaultTimePattern;
            cultureInfo.DateTimeFormat.LongTimePattern = MxSConstants.DefaultTimePattern;
            return cultureInfo;
        }

    }
}
