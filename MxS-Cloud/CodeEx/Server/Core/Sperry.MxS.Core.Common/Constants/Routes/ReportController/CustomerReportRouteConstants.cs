using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sperry.MxS.Core.Common.Constants.Routes.ReportController
{
    public static class CustomerReportRouteConstants
    {
        public const string GetImagesForTemplatesWebclient = "CustomerReport/GetImagesForTemplatesWebclient";

        public const string DownloadMetaData = "CustomerReport/DownloadMetaData";

        public const string GetChartsForTemplatesWebclient = "CustomerReport/GetChartsForTemplatesWebclient";

        public const string GenerateFromMasterTemplate = "CustomerReport/GenerateFromMasterTemplate";

        public const string GenerateFromSubReportTemplates = "CustomerreportsubReport/{wellid}";

    }
}
