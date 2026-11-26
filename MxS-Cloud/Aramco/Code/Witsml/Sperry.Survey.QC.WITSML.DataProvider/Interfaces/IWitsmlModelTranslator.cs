using Sperry.Survey.QC.Common.Models;
using Sperry.Survey.QC.WitsmlDataProvider.Models;

namespace Sperry.Survey.QC.Witsml.DataProvider.Interfaces
{
    public interface IWitsmlModelTranslator
    {
        WellboreInfo GetWellboreState(Trajectory trajectory);

        WellboreSurvey GetWellboreSurvey(TrajectoryStation trajectoryStation);

        WellboreServiceCompanyInfo GetWellboreServiceCompanyInfo(Trajectory trajectory);
    }
}
