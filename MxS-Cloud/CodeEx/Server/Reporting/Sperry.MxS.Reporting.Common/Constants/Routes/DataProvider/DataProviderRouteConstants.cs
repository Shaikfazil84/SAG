using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sperry.MxS.Reporting.Common.Constants.Routes.DataProvider
{
    public static class DataProviderRouteConstants
    {
        public const string BaseUrl = "api/v1";

        public const string GetReportTemplate = "CustomerReport/GetReportTemplate";

        public const string GetCustomerReport = "CustomerReport/GetCustomerReport";

        public const string DownloadReport = "CustomerReport/DownloadReport";

        public const string DownloadTemplate = "CustomerReport/DownloadTemplate";

        public const string SaveCustomerReportData = "CustomerReport/SaveCustomerReportData";

        public const string SaveCustomerReport = "CustomerReport/SaveCustomerReport";

        public const string GetImage = "CustomerReport/GetImage";

        public const string GetAllCustomerImages = "CustomerReport/GetAllCustomerImages";

        public const string GetWell = "Well/GetWell";

        public const string ReportChartGenerator = "CustomerReport/ReportChartGenerator";
    }
}
