using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sperry.MxS.Reporting.Common.Constants
{
    public class MxSSurveyReportDataProviderConstants
    {
        public const string WELL_NAME = "Well";
        public const string TABLE_Run_NAME = "TABLE_Run";
        public const string TABLE_Solution_NAME = "TABLE_Solution";
        public const string TABLE_CorrectedSurvey_NAME = "TABLE_CorrectedSurvey";
        public const string TABLE_RawSurvey_NAME = "TABLE_RawSurvey";
        public const string TABLE_PlanSurvey_NAME = "TABLE_PlanSurvey";
        public const string TABLE_IFR1_NAME = "TABLE_IFR1";
        public const string TABLE_MFM_NAME = "TABLE_MFM";
        public const string TABLE_FullCorrectedSurvey_NAME = "TABLE_CorrectedSurvey_Full";
        public const string TABLE_ShortCorrectedSurvey_NAME = "TABLE_CorrectedSurvey_Short";

        // IFS raw data tables
        public const string IFS_ELEMENT_NAME = "IFS";
        public const string TABLE_IFSInput_NAME = "IFSInput";
        public const string TABLE_IFSFinalSurvey_NAME = "IFSFinalSurvey";
        public const string TABLE_IFSMWDSurvey_NAME = "IFSMWDSurvey";
        public const string TABLE_IFSFilteredCi_NAME = "IFSFilteredCi";
        public const string TABLE_IFSSmoothedCi_NAME = "IFSSmoothedCi";
        public const string TABLE_IFSInterpolatedMwd_NAME = "IFSInterpolatedMwd";
        public const string TABLE_IFSTiedInc_NAME = "IFSTiedInc";
        public const string TABLE_IFSConfiguration_NAME = "IFSConfiguration";
        public const string TABLE_IFSMWDStation_NAME = "IFSMWDStation";

        // IFS chart tables
        public const string TABLE_IFSChartIncSm_NAME = "IFSChartIncSm";
        public const string TABLE_IFSChartIncComp_NAME = "IFSChartIncComp";
        public const string TABLE_IFSChartNMeas_NAME = "IFSChartNMeas";
        public const string TABLE_IFSChartIncRes_NAME = "IFSChartIncRes";
        public const string TABLE_IFSChartTVDComp_NAME = "IFSChartTVDComp";
        public const string TABLE_IFSChartNorthComp_NAME = "IFSChartNorthComp";
        public const string TABLE_IFSChartEastComp_NAME = "IFSChartEastComp";
        public const string TABLE_IFSChartdPosition_NAME = "IFSChartdPosition";
        public const string TABLE_IFSChartDisplacement_NAME = "IFSChartDisplacement";
        public const string TABLE_IFSChartAziSm_NAME = "IFSChartAziSm";
        public const string TABLE_IFSChartAziComp_NAME = "IFSChartAziComp";
        public const string TABLE_IFSChartAziRes_NAME = "IFSChartAziRes";

        // IFS chart column/attribute names
        public const string COLUMN_Depth = "Depth";
        public const string COLUMN_FilteredInc = "FilteredInc";
        public const string COLUMN_SmoothedInc = "SmoothedInc";
        public const string COLUMN_Smoothed = "Smoothed";
        public const string COLUMN_TiedToMWD = "TiedToMWD";
        public const string COLUMN_MWDRawData = "MWDRawData";
        public const string COLUMN_NMeasurements = "NMeasurements";
        public const string COLUMN_FinalInc = "FinalInc";
        public const string COLUMN_MWDInc = "MWDInc";
        public const string COLUMN_TVDFinal = "TVDFinal";
        public const string COLUMN_TVDMWD = "TVDMWD";
        public const string COLUMN_DeltaTVD = "DeltaTVD";
        public const string COLUMN_NorthFinal = "NorthFinal";
        public const string COLUMN_NorthMWD = "NorthMWD";
        public const string COLUMN_DeltaNorth = "DeltaNorth";
        public const string COLUMN_EastFinal = "EastFinal";
        public const string COLUMN_EastMWD = "EastMWD";
        public const string COLUMN_DeltaEast = "DeltaEast";
        public const string COLUMN_dNorth = "dNorth";
        public const string COLUMN_dEast = "dEast";
        public const string COLUMN_dTVD = "dTVD";
        public const string COLUMN_DeltaHorizontal = "DeltaHorizontal";
        public const string COLUMN_DeltaTotal = "DeltaTotal";
        public const string COLUMN_FilteredAzi = "FilteredAzi";
        public const string COLUMN_SmoothedAzi = "SmoothedAzi";
        public const string COLUMN_FinalAzi = "FinalAzi";
        public const string COLUMN_MWDAzi = "MWDAzi";
    }
}
