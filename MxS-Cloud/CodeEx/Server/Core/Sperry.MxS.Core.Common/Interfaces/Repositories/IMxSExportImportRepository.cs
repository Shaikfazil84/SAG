using Sperry.MxS.Core.Common.Models.Template;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Sperry.MxS.Core.Common.Interfaces.Repositories
{
    public interface IMxSExportImportRepository
    {
        bool DeleteExportImportTemplate(ExportImportTemplateInformation template);

        List<ExportImportTemplateInformation> GetExportImportTemplateInformation(Expression<Func<ExportImportTemplateInformation, bool>> where);

        bool SaveExportImportTemplateInformation(ExportImportTemplateInformation templateConfiguration);

        ExportImportTemplateInformation GetExportImportTemplateInformation(Guid id);
        
        string GetImportTemplateName(Guid id);

        string GetExportTemplateName(Guid id);
    }

}
