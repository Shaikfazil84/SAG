using Sperry.MxS.Core.Common.Models;
using Sperry.MxS.Core.Common.Models.CustomerReport;
using Sperry.MxS.Reporting.Common.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sperry.MxS.Reporting.ReportDoc.Interface
{
    public interface IMxSCustomerReport
    {
        void CreateReportDataFile(Well well, string outputPath, ReportParameters reportParameters, List<CustomerImages> customerImages, IfsResultsResponse ifsResults = null);

        HalReport GenerateReport(Well well, string templatePath, string outputReportPath, ReportParameters reportParameters, List<CustomerImages> customerImages, IfsResultsResponse ifsResults = null);

        HalReport GenerateReport(Well well, IEnumerable<CustomerReportTemplate> templates, string outputReportPath, ReportParameters reportParameters, List<CustomerImages> customerImages, IfsResultsResponse ifsResults = null);

        Dictionary<Guid, Dictionary<string, CustomerReportChartInfo>> GetChartsForTemplates(Dictionary<Guid, string> templates);

        Dictionary<string, string> GetMissingImagesForTemplates(Well well, IEnumerable<string> templates, List<CustomerImages> customerImages = null);

        IEnumerable<string> GetImagesForTemplates(IEnumerable<string> templates);
    }
}
