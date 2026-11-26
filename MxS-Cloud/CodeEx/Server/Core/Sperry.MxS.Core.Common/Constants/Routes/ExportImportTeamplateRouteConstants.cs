using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sperry.MxS.Core.Common.Constants.Routes
{
    public static class ExportImportTeamplateRouteConstants
    {
        public const string BaseRoute = RouteMapConstants.BaseRoute;
        public const string SaveExportImportTemplate = "exportimporttemplate/savetemplate";
        public const string SaveExportImportTemplateFromUI = "exportimporttemplate/SaveExportImportTemplateFromUI";
        public const string SaveExportImportTemplateFromJson = "exportimporttemplate/SaveExportImportTemplateFromJson";
        public const string GetExportImportTemplateDisplayInformation = "exportimporttemplate/gettemplatedisplayinformation/{templateType}";
        public const string DeleteExportImportTemplate = "exportimporttemplate/deletetemplate/{id}";
        public const string GetExportImportTemplate = "exportimporttemplate/gettemplate/{id}";
        public const string GetExportImportTemplateFromUI = "exportimporttemplate/GetExportImportTemplateFromUI/{id}";
        public const string GetTemplateWellInformation = "exportimporttemplate/gettemplatewellinformation/{templateType}";
        public const string GetExportImportTemplateInfo = "exportimporttemplateInfo/gettemplate/{id}";

    }
}
