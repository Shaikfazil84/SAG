using Sperry.MxS.Core.Common.Models;
using Sperry.MxS.Core.Common.Models.CustomerReport;
using Sperry.MxS.Core.Common.Models.Results;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sperry.MxS.Reporting.Common.Models.Report
{
    [Serializable]
    public class ReportPayload
    {
        public ResultObject<byte[]> CompressedWell { get; set; } = new ResultObject<byte[]>();

        public List<CustomerReportTemplateData> TemplatesData { get; set; } = new List<CustomerReportTemplateData>();

        public ResultObject<CustomerReport> CustomerReport { get; set; } = new ResultObject<CustomerReport>();

        public ResultObject<CustomerReportData> CustomerReportData { get; set; } = new ResultObject<CustomerReportData>();

        public ReportParameters ReportParameters { get; set; } = new ReportParameters();

        public List<CustomerReportTemplate> SubreportTemplates { get; set; } = new List<CustomerReportTemplate>();

        public List<CustomerImages> CustomerImages { get; set; } = new List<CustomerImages>();
    }
}
