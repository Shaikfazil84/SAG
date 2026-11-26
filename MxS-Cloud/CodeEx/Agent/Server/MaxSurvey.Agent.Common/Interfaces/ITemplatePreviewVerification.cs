using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MaxSurvey.Agent.Common.Interfaces
{
    public interface IMxSTemplatePreviewVerification
    {
        
        bool ClearData();
        
        string GetOutRangeBackgroundColor();
        
        string GetOutRangeForegroundColor();

        string GetChangedValueForegroundColor();
        
        string GetChangedValueBackgroundColor();

        string GetChangedValueToolTip();
    }
}
