using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sperry.MxS.Reporting.Common.Constants.Routes.CustomerReport
{
    public static class CustomerReportRouteConstants
    {
        public const string BaseUrl = "api/v3";

        public const string GetImagesForTemplates = "CustomerReport/GetImagesForTemplates";

        public const string GetImagesForTemplatesWebclient = "CustomerReport/GetImagesForTemplatesWebclient";

        public const string DownloadMetaData = "CustomerReport/DownloadMetaData";

        public const string GetChartsForTemplatesWebclient = "CustomerReport/GetChartsForTemplatesWebclient";

        public const string GetChartsForTemplates = "CustomerReport/GetChartsForTemplates";

        public const string GenerateFromMasterTemplateWebclient = "CustomerReport/GenerateFromMasterTemplate";

        public const string GenerateFromMasterTemplate = "CustomerReport/GenerateFromMasterTemplate/{username}";

        public const string GenerateFromSubReportTemplates = "CustomerreportsubReport/{wellid}";
    }
}
