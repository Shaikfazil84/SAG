using Sperry.MxS.Core.Common.Enums;
using Sperry.MxS.Core.Common.Models.Results;
using Sperry.MxS.Core.Common.Models.Template;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sperry.MxS.DataProvider.Common.Interfaces
{
    public interface IMxSExportImportTemplateService
    {
        ResultObject<List<TemplateDisplayInformation>> GetExportImportTemplateDisplayInformation(MxSTemplateType templateType);
        
        ResultObject DeleteExportImportTemplate(Guid id, string networkid);
        
        ResultObject<ExportImportTemplateInformation> GetExportImportTemplate(Guid id);

        ResultObject<ExportImportTemplateInformationReponse> GetExportImportTemplateFromUI(Guid id);

        ResultObject<List<TemplateWellInformation>> GetTemplateWellInformation(MxSTemplateType templateType);
        
        ResultObject SaveExportImportTemplate(ExportImportTemplateInformation templateConfiguration, string networkid);

        ResultObject SaveExportImportTemplateFormUI(ExportImportTemplateInformation templateConfiguration, string networkid);

        ResultObject SaveExportImportTemplateFromJson(ExportImportTemplateInformation templateConfiguration, string networkid);

    }
}
