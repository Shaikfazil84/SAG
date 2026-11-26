using Sperry.MxS.Core.Common.Models;
using Sperry.MxS.Core.Common.Models.CustomerReport;
using Sperry.MxS.Reporting.Common.Models;
using Sperry.MxS.Core.Common.Models.Results;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Newtonsoft.Json;
using System.Threading.Tasks;

namespace Sperry.MxS.Reporting.Common.Models.Report
{
  
    [Serializable]
    [JsonObject(MemberSerialization.OptIn)]
    public class ReportPayload
    {
        [JsonProperty]
        public ResultObject<byte[]> CompressedWell { get; set; } = new ResultObject<byte[]>();
        [JsonProperty]
        public List<CustomerReportTemplateData> TemplatesData { get; set; } = new List<CustomerReportTemplateData>();
        [JsonProperty]
        public ResultObject<CustomerReport> CustomerReport { get; set; } = new ResultObject<CustomerReport>();
        [JsonProperty]
        public ResultObject<CustomerReportData> CustomerReportData { get; set; } = new ResultObject<CustomerReportData>();
        [JsonProperty]
        public ReportParameters ReportParameters { get; set; } = new ReportParameters();
        [JsonProperty]
        public List<CustomerReportTemplate> SubreportTemplates { get; set; } = new List<CustomerReportTemplate>();
        [JsonProperty]
        public List<CustomerImages> CustomerImages { get; set; } = new List<CustomerImages>();
        [JsonProperty]
        public ResultObject<IfsResultsResponse> IfsResults { get; set; } = new ResultObject<IfsResultsResponse>();
    }
}
