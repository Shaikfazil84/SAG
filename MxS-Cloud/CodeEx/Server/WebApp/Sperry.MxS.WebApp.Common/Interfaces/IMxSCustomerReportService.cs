using DocumentFormat.OpenXml.Office2016.Excel;
using Sperry.MxS.Core.Common.Models;
using Sperry.MxS.Core.Common.Models.CustomerReport;
using Sperry.MxS.Core.Common.Models.Results;
using Sperry.MxS.Core.Common.Requests;
using Sperry.MxS.Core.Common.Results;
using Sperry.MxS.WebApp.Common.Models;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sperry.MxS.WebApp.Common.Interfaces
{
    public interface IMxSCustomerReportService
    {
        ResultObject<List<CustomerReportTemplate>> GetMasterTemplates(string accessToken);

        ResultObject<CustomerReportResult<CustomerReport>> GenerateFromMasterTemplate(string accessToken, Guid templateId, Guid wellId, ReportParameters reportParameters);

        ResultObject<CustomerReport> GetCustomerReport(string accessToken,Guid wellId);

        ResultObject<CustomerReportData> DownloadReport(string accessToken, Guid wellId);

        ResultObject<CustomerReportTemplateData> DownloadTemplate(string accessToken, Guid templateId);

        ResultObject<CustomerReportTemplate> GetReportTemplate(string accessToken, Guid templateId);

        ResultObject<Dictionary<Guid, Dictionary<string, CustomerReportChartInfo>>> GetChartsForTemplatesWebclient(string accessToken, List<Guid> templates);

        ReportPayload DownloadMetaData(string accessToken, Guid wellid, Guid? ifsSessionId = null);

        ResultObject DeleteImages(string accessToken, Guid wellid);

        ResultObject<CustomerReportResult<CustomerReport>> GenerateFromSubReportTemplates(string accessToken, IEnumerable<CustomerReportTemplate> subreportTemplates, Guid wellId, ReportParameters reportParameters);

        ResultObject<Dictionary<Guid, IEnumerable<CustomerImages>>> GetImagesForTemplatesWebclient(string accessToken, Guid wellId, List<Guid> templateIds);

        ResultObject<List<CustomerReportTemplateData>> GetImagesForTemplatesWpf(string accessToken, Guid wellId, List<Guid> templateIds);

        ResultObject<CustomerImages> GetImage(string accessToken, Guid wellId, string imageName);

        ResultObject<List<CustomerReportTemplate>> GetSubReportTemplates(string accessToken);

        ResultObject<Guid> AddTemplate(string accessToken, CustomerReportTemplate customerReportTemplate);

        ResultObject<Guid> UploadData(string accessToken, Guid wellId, JobRequest jobRequest);

        ResultObject DeleteTemplate(string accessToken, Guid id);

        ResultObject SaveCustomerReportData(string accessToken, Guid wellId, CustomerReportResult<CustomerReport> reportResult);

        JobRequest ReadFilesForUploadData(JobRequest jobRequest);

        ResultObject<CustomerReportTemplateData> ProcessMetaData(string accessToken, Guid wellId);

        ResultObject<List<CustomerReportTemplateData>> GetChartsForTemplatesWpf(string accessToken, List<Guid> templates);

        ReportPayload GenerateFromMasterTemplateWpf(string accessToken, Guid templateId, Guid wellId, ReportParameters reportParameters);
    }
}
