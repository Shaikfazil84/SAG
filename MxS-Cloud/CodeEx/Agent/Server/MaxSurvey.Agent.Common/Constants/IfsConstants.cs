using System;
using System.Collections.Generic;

namespace MaxSurvey.Agent.Common.Constants
{
    public class IfsConstants
    {
        // ADI Record Names
        public const string IfsConfigRecordName = "IFSConfig";
        public const string IfsDataRecordName = "IFS";

        // IFS Results Record Name (write-back to InSite)
        public const string IfsResultsRecordName = "MxsIFSResults";

        // IFS Results descriptions — both data types stored under the same record,
        // distinguished by description.
        public const string IfsResultsFinalDescription = "IFSFinalResults";
        public const string IfsResultsMwdDescription = "IFSMWDResults";

        // IFS Results variable names — shared by both IFSFinalResults and IFSMWDResults
        public const string IfsResultsIncVarName = "IFS Inc";
        public const string IfsResultsAzVarName = "IFS AZI";
        public const string IfsResultsNorthVarName = "IFS North";
        public const string IfsResultsEastVarName = "IFS East";
        public const string IfsResultsTvdVarName = "IFS TVD";
        public const string IfsResultsDlVarName = "IFS DL";

        // IFSConfig variable names (No Index record - read via KeyValue/BagData)
        public const string IfsIncDiffLimitVarName = "IFS IncDifLim";
        public const string IfsDepthIncVarName = "IFS DepthInc";
        public const string IfsMinNMeasVarName = "IFS MinNMeas";
        public const string IfsStartDepthVarName = "IFS StartDepth";
        public const string IfsTieMwdVarName = "IFS TieMWD";
        public const string IfsUseAngDiffFilterVarName = "IFS UseAngDif";

        // IFS data record variable names (TDA indexed — CI only)
        public const string DepthVarName = "Depth";
        public const string InclinationVarName = "Inclination";
        public const string AzimuthVarName = "Azimuth";
        public const string TimeDateVarName = "Time & Date";
        // Activity filter — numeric value representing "Drilling" state
        public const ushort DrillingActivityValue = 1;

        // Survey record — additional row filters (only include rows where these columns are blank)
        public const string SurveyRecordName = "Survey";
        public const string ShortOfFullSurveyVarName = "Survey S/F";
        public const string PrimaryOrSteeringVarName = "Survey P/S";

        public const string SurveySourceVarName = "Survey Source";
        public const string PcdcSourceValue = "PCDC";

        // iCruise AZM datasets — UI should warn the operator before using these
        public static readonly HashSet<string> ICruiseAzmRecordNames = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            "RG Cont RT",
            "RG GP RT",
            "RG AZI RT",
        };

        // Default IFS configuration values used when InSite config columns are missing or zero.
        public const double DefaultIncDiffLimit = 5.0;
        public const double DefaultDepthIncrement = 30.0;
        public const int DefaultMinNMeas = 3;

        // Whitelist of known Sperry INC datasets from "Sperry RT INC Datasets List".
        // Each well only exposes the records that actually exist in InSite AND appear here, so
        // the IFS Record/Description selectors show the intersection (not every ADI record).
        // Keyed as "RecordName|Description" (same convention used across the IFS data keys).
        public static readonly HashSet<string> KnownIncDatasetKeys = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            "RG Cont RT|Realtime",
            "RG Cont RT|Insite Read_DM_CDM",
            "RG GP RT|Realtime",
            "GABI RT INC|Realtime",
            "GABI INC|Insite Read",
            "Radian INC RT|Realtime",
            "Radian Inc|Insite Read",
            "ABI Inclination|Realtime",
            "ABI Inclination|Insite Read",
            "Survey|Realtime",
            "Live Inc|Realtime",
        };

        // Record names that appear in the INC dataset whitelist above (used to filter the
        // Record Name selector before descriptions are loaded).
        public static readonly HashSet<string> KnownIncRecordNames = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            "RG Cont RT",
            "RG GP RT",
            "GABI RT INC",
            "GABI INC",
            "Radian INC RT",
            "Radian Inc",
            "ABI Inclination",
            "Survey",
            "Live Inc",
        };
    }
}
