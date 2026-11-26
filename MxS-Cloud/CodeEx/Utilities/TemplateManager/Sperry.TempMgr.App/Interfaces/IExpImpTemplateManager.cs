using MaxSurvey.Core.Common.Enums;
using MaxSurvey.Core.Infrastructure.Models.Template;
using MaxSurvey.Core.Infrastructure.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sperry.TempMgr.App.Interfaces
{
    public interface IExpImpTemplateManager
    {
        bool Show(TemplateType type);

        void ShowExportEditWindow(TemplateDisplayInformation templateConfiguration);
    }
}
