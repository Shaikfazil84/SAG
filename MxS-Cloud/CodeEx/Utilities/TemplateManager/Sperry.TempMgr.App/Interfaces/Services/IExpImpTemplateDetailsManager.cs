using MaxSurvey.Core.Infrastructure.Models.Template;
using MaxSurvey.Core.Infrastructure.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sperry.TempMgr.App.Interfaces.Services
{
    public interface IExpImpTemplateDetailsManager
    {
        void ShowDetail(Well currentWell, TemplateConfigurationBase item);
        ColumnOptions DefaultColumnOptions { get; set; }
        string RigTimeZone { set; }
        bool IsNewTemplateMode { get; set; }
        Guid WellId { get; set; }
    }
}
