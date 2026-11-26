using Sperry.MxS.Core.Common.Models.CustomerReport;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sperry.MxS.Core.Common.Constants.Routes
{
    public static class CustomerReportRouteConstants
    {
        public const string BaseRoute = RouteMapConstants.BaseRoute;

        public const string GetMasterTemplates = "customerreport/mastertemplates";
        public const string GetReportTemplate = "customerreport/template/{id}";
        public const string GetSubReportTemplate = "customerreport/subreporttemplates";
        public const string GenerateCustomerReportFromMaster = "customerreportmaster/{templateid}/{wellid}";
        public const string GenerateFromMasterTemplateWebclient = "customerreportmasterwebclient/{templateid}/{wellid}";
        public const string GenerateCustomerReportFromSubReport = "customerreportsubReport/{wellid}";
        public const string GetCharts = "customerreportreporttemplate/getcharts";
        public const string GetChartsWebclient = "customerreportreporttemplatewebclient/getcharts";
        public const string GetMetadata = "customerreportmetadata/{wellid}";
        public const string GetImage = "customerreportreporttemplate/image/{wellid}/{imagename}";
        public const string UploadReportContents = "customerreport/{wellid}/{type}";
        public const string AddTemplate = "customerreport/template";
        public const string DeleteTemplate = "customerreport/template/{id}";
        public const string DownloadTemplate = "customerreport/template/download/{id}";
        public const string DeleteImages = "customerreport/images/{wellid}";
        public const string GetCustomerReport = "customerreport/Report/{wellid}";
        public const string DownloadCustomerReport = "customerreport/Report/download/{wellid}";
        public const string GenerateTemplate = "customerreport/template/view/{id}";
        public const string GetImagesForTemplatesWebclient = "customerreporttemplatewebclient/images/{wellid}";
        public const string GetImagesForTemplates = "customerreporttemplate/images/{wellid}";
        public const string SaveCustomerReportData = "customerreport/savecustomerreportdata/{wellId}";
        public const string ProcessMetadata = "customerreport/processmetadata/{wellid}";
    }
}
