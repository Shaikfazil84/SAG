using Sperry.MxS.Core.Common.Enums;
using Sperry.MxS.Core.Common.Models.Results;
using Sperry.MxS.Core.Common.Models.Surveys;
using Sperry.MxS.Core.Common.Models.Template;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sperry.MxS.WebApp.Common.Interfaces
{
    public interface IMxSExportImportTemplateService
    {
        ResultObject DeleteExportImportTemplate(string accessToken,Guid id);

        ResultObject<ExportImportTemplateInformation> GetExportImportTemplate(string accessToken,Guid id);

        ResultObject<ExportImportTemplateInformationReponse> GetExportImportTemplateFromUI(string accessToken, Guid id);

        ResultObject<List<TemplateDisplayInformation>> GetExportImportTemplateDisplayInformation(string accessToken,MxSTemplateType templateType);

        ResultObject<List<TemplateWellInformation>> GetTemplateWellInformation(string accessToken,MxSTemplateType templateType);

        ResultObject SaveExportImportTemplate(string accessToken,ExportImportTemplateInformation templateConfiguration);

        ResultObject SaveExportImportTemplateFromUI(string accessToken, ExportImportTemplateInformation templateConfiguration);

        ResultObject SaveExportImportTemplateFromJson(string accessToken, ExportImportTemplateInformation templateConfiguration);

        ResultObject<MaxSurvey.Core.Infrastructure.Models.Template.TemplateConfigurationBase> GetExportImportTemplateInfo(string accessToken, Guid id);
    }
}
