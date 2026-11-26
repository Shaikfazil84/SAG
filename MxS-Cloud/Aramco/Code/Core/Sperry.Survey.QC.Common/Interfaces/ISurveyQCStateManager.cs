using Sperry.Survey.QC.Common.Models;
using Sperry.Survey.QC.Common.Models.Mails;
using System.Collections.Generic;

namespace Sperry.Survey.QC.Common.Interfaces
{
    public interface ISurveyQCStateManager
    {
        bool AddWellboreState(WellboreInfo wellboreInfo);
        
        bool ClearWellboreStates();
        
        WellboreState GetWellboreState(string wellboreId);

        List<WellboreSurvey> GetWellboreSurveys(string wellboreId);

        bool IsWellboreSurveyExist(string wellboreId, WellboreSurvey wellboreSurvey);

        bool AddWellboreSurvey(string wellboreId, WellboreSurvey wellboreSurvey);

        List<WellboreState> GetWellboreStates();
        
        bool RemoveWellboreState(string wellboreId);

        bool UpdateWellboreSurveyStatus(List<WellboreSurveyStatusUpdate> wellboreSurveyStatusUpdates);

        FACLimits GetFACLimits();

        bool UpdateFACLimits(FACLimits facLimits);

        ProcessConfiguration GetProcessConfiguration();

        bool UpdateProcessConfiguration(ProcessConfiguration processConfiguration);

        EmailConfiguration GetEmailConfiguration();

        bool UpdateEmailConfiguration(EmailConfiguration emailConfiguration);

        SurveyStatusSummary GetSurveyStatusSummary();
    }
}