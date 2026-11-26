using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using MaxSurvey.Core.Common.Enums;
using MaxSurvey.Core.Common.Model;
using MaxSurvey.Core.Infrastructure.Models;
using MaxSurvey.Core.Infrastructure.Models.Admin;
using MaxSurvey.Core.Infrastructure.Models.ASA;
using MaxSurvey.Core.Infrastructure.Models.CustomerReport;
using MaxSurvey.Core.Infrastructure.Models.Report;
using MaxSurvey.Core.Infrastructure.Models.Security;
using MaxSurvey.Core.Infrastructure.Models.Template;
using MaxSurvey.Core.Infrastructure.ObsoleteResponses;
using MaxSurvey.Core.Infrastructure.Requests;
using MaxSurvey.Core.Infrastructure.Results;
using MaxSurvey.Core.Infrastructure.Security;
using MaxSurvey.Core.Infrastructure.Configuration;

namespace Sperry.TempMgr.App.Interfaces.Services
{
    //A customized interface to suit TemplateManager requirements.
    public interface ITempMaxSurApiService
    {
        ResultObject<User> GetLoggedInUser();
        ResultObject DeleteExportImportTemplate(Guid id);
        ResultObject<ExportImportTemplateInformation> GetExportImportTemplate(Guid id);
        ResultObject<List<TemplateDisplayInformation>> GetExportImportTemplateDisplayInformation(TemplateType templateType);
        ResultObject SaveExportImportTemplate(ExportImportTemplateInformation templateConfiguration);
        ResultObject<List<TemplateWellInformation>> GetTemplateWellInformation(TemplateType templateType);
        ResultObject<string> GetVersion();
        void UpdateClientConnectionSettings(ApiServerSettings apiServerSettings);
    }
}
