using Sperry.MxS.Core.Common.Models.CustomerReport;
using Sperry.MxS.Core.Common.Models.Results;
using Sperry.MxS.Core.Common.Models;
using Sperry.MxS.Core.Common.Results;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Sperry.MxS.Core.Common.Requests;
using Sperry.MxS.Reporting.Common.Models.Report;

namespace Sperry.MxS.Reporting.Common.Interfaces
{
    public interface IMxSCustomerReportService
    {
        ResultObject<CustomerReportTemplateData> DownloadMetaData(ReportPayload payload);
       
        CustomerReportResult<CustomerReport> GenerateSubReportTemplates(ReportPayload payload, string userName);

        ResultObject<Dictionary<Guid, List<string>>> GetImagesForTemplates(List<CustomerReportTemplateData> templatesData);

        ResultObject<Dictionary<Guid, Dictionary<string, CustomerReportChartInfo>>> GetChartsForTemplates(List<CustomerReportTemplateData> templatesData);

        CustomerReportResult<CustomerReport> GenerateMasterTemplate(ReportPayload payload, string username, bool isProcessing);

    }
}
