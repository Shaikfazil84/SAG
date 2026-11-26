using Sperry.Survey.QC.Common.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Sperry.Survey.QC.Common.Interfaces
{
    public interface IWellboreRepository
    {
        bool SaveWellBoreSurveys(WellboreSurvey wellBoreSurveys, string  wellBoreId);

        bool SaveWellboreInfo(WellboreInfo wellboreInfo);

        bool InitializeDefaultConfigurations();

        List<WellboreSurvey> GetWellboreSurveys(string wellBoreId);

        WellboreInfo GetWellboreInfo(string wellBoreId);

        bool UpdateProcessConfiguration(ProcessConfiguration processConfig);

        List<WellboreState> GetWellboreStates();

        ProcessConfiguration GetProcessConfiguration();

        FACLimits GetFACLimits();

        bool UpdateFACLimits(FACLimits facLimits);
    }
}
