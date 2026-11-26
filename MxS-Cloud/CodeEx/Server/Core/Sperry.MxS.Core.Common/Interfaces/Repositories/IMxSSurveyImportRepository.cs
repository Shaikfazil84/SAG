using Sperry.MxS.Core.Common.Models.Template;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sperry.MxS.Core.Common.Interfaces.Repositories
{
    public interface IMxSSurveyImportRepository
    {
        List<ExportImportTemplateInformation> GetAllImportTemplateI();

        ExportImportTemplateInformation GetImportTemplateI(Guid id);
    }

}
