using Sperry.MxS.Core.Common.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sperry.MxS.Core.Common.Helper 
{ 
    public static class IgnorePropertiesHelper
    {
        private static List<string> WellProperties = new List<string>
        {
            "AllCorrectedSurveys",
            "AllShortSurveys",
            "AllPlanSurveys",
            "AllRawSurveys",
            "AllSolutions",
            "Errors",
            "FilterIndex",
            "LastSurveyTaken",
            "MagDip",
            "MagFieldStrength",
            "Observatories",
            "RunsFilters",
            "SelectedRunFilter",
            "SelectedLocalImportTemplate",
            "SelectedLocalExportTemplate",
            "IsDefinitiveOnly",
            "SelectedSurveyCategory",
            "SelectedRawSurveyCategory",
            "TimeOffset",
            "UnitSet",
            "CartesianCordUnitSet",
            "SkipPreview",
            "AverageReturnTimeForWell",
            "IsPinnnedInDashBoard",
            "IsRecentlyUpdated",
            "MappedAppUsers",
            "MergeRequired",
            "StateChanged",
            "PendingRunNotification",
            "WaitingObservatoryNotification",
            "RigStaleNotification",
            "IsMFMIFR1ValidationFailed",
            "MFMIFR1ValidationFailedErrorMessage",
            "LastSurveyDepth",
            "SinceLastSurveyTime",
            "ProcessingStatus",
            "NewSurveysCount",
            "IsPendingReview",
            "MagneticValuesNeedsUpdating",
            "MagneticFieldStrength",
            "MagneticDipAngle",
            "MagneticDeclination",
            "TotalCorrection",
            "ImportTemplateName",
            "ExportTemplateName",
            "IFSImportTemplateName",
            "IFSExportTemplateName",
            "ChartsData"
        };

        private static List<string> RunProperties = new List<string>
        {
            "ShowEnd",
            "AverageReturnTimeForRun",
            "Well"
        };

        private static List<string> RawSurveyProperties = new List<string>
        {
            "Run",
            "GtRawQC",
            "HighSide",
            "InsiteAzimType",
            "InsiteAzimStat",
            "InsiteAzimAmb1",
            "InsiteAzimAmb2",
            "RunNo",
            "Solution",
            "SurveyIdentifier",
            "CreatedBy",
            "LastEditedTime"
        };

        private static List<string> CorrectedSurveyProperties = new List<string>
        {
            "SurveyRecorded",
            "Run",
            "RunNo",
            "Solution",
            "RawSurvey",
            "UncertaintyValue",
            "UncertaintySigmaN",
            "UncertaintySigmaH",
            "UncertaintySigmaL",
            "UncertaintySigmaA",
            "UncertaintySigmaE",
            "UncertaintySigmaV",
            "UncertaintyBiasA",
            "UncertaintyBiasE",
            "UncertaintyBiasH",
            "UncertaintyBiasL",
            "UncertaintyBiasN",
            "UncertaintyBiasV",
            "UncertaintyCorrHL",
            "UncertaintyCorrHA",
            "UncertaintyCorrLA",
            "UncertaintyCovEE",
            "UncertaintyCovEV",
            "UncertaintyCovNE",
            "UncertaintyCovNN",
            "UncertaintyCovNV",
            "UncertaintyCovVV",
            "UncertaintyHMajSA",
            "UncertaintyHMinSA",
            "UncertaintySemiAx1",
            "UncertaintySemiAx2",
            "UncertaintySemiAx3",
            "UncertaintyRotAng",
            "UncertaintyToolCode",
            "MaxSurveyRuleSetResponse",
            "QCLimits",
            "BtLimitForCharts",
            "DipLimitForCharts",
            "NomAzimSc",
            "NomAzimLc",
            "GtQcDelta",
            "BtQcDelta",
            "DipQcDelta",
            "BtDipQcDelta",
            "InclinationDelta",
            "AzimuthLcQcDelta",
            "AzimuthScQcDelta",
            "HighSide",
            "AziErrorAzimuth",
            "AziErrorAzimuthMagnetic",
            "AziErrorInclination",
            "AziErrorDipe",
            "AziErrorBe",
            "AziErrorDecle",
            "AziErrorConve",
            "AziErrordDecle",
            "MsaState",
            "IcarusResult",
            "ObservatoryStation",
            "SurveyReturnTime",
            "SurveyTotalTime",
            "SurveyProcessTime",
            "DipQcLimit",
            "GTotalQcLimit",
            "GTotalQcMax",
            "GTotalQcMin",
            "DipQcMax",
            "DipQcMin",
            "BTotalNomMin",
            "BTotalNomMax",
            "BTotalMFMQCMin",
            "BTotalMFMQCMax",
            "BTotalIFRQCMin",
            "BTotalIFRQCMax",
            "BTotalIIFRQCMin",
            "BTotalIIFRQCMax",
            "GtLimit",
            "Temperature",
            "AzimLcLevel",
            "AzimScLevel",
            "InclinationLevel"
        };

        private static List<string> CorrectedSurveyValuesProperties = new List<string>
        {
            "CorrectedSurvey",
            "DateTime",
            "Depth",
            "BTotalMFMQCMax",
            "BTotalMFMQCMin",
            "BTotalIFRQCMax",
            "BTotalIFRQCMin",
            "BTotalIIFRQCMax",
            "BTotalIIFRQCMin",
            "AzRSSMin",
            "AzRSSMax",
            "BTotalNomMin",
            "BTotalNomMax",
            "DipNomMin",
            "DipNomMax",
            "BtDipNomMax",
            "DipMFMQCMin",
            "DipMFMQCMax",
            "DipIFRQCMin",
            "DipIFRQCMax",
            "DipIIFRQCMin",
            "DipIIFRQCMax",
            "CreatedBy",
            "CreatedTime",
            "LastEditedBy",
            "LastEditedTime"
        };

        private static List<string> SolutionProperties = new List<string>
        {
            "Run",
            "ObservatoryStation",
            "AsaFailActions",
            "AsaPassActions",
            "IsEndDepthValid",
            "IsQCTypeEnabled",
            "IsSolutionActive",
            "IsSolutionTypeEnabled",
            "IsStartDepthValid",
            "MSASummary",
            "AllowedPumpStatus",
            "QCTypes",
            "RigTimeOffsetForBinding",
            "SolutionTypes",
            "EndEditable",
            "ShowEnd",
            "MagneticModelChangedFlag",
            "CalculationDateChangedFlag",
            "UseMFMAsIFR1",
            "SigmaValues",
            "CertainityValue",
            "AziErrorIgnoredSurveys",
            "AziErrorExcludedSurveys",
            "AziErrorDipe",
            "AziErrorBe",
            "AziErrorDecle",
            "AziErrordDipe",
            "AziErrordBe",
            "AziErrordDecle",
            "AziErrordBz",
            "AziErrorSxy",
            "AziErrorBGm",
            "AziErrorGridConvergence",
            "UseNominalValuesForAziError",
            "UseMovingAverageForAziError",
            "AziErrorSurveySource",
            "AziErrorCazandraSolution",
            "AziErrorSelectedAziType",
            "AziErrorDEC",
            "AziErrorDBH",
            "AziErrorSigma",
        };

        private static List<string> WaypointProperties = new List<string>
        {
            "IsGeographicLocationInDecimal",
            "EndEditable",
            "ShowEnd",
            "IsStartDepthValid",
            "IsEndDepthValid",
            "BTotal",
            "Dip",
            "MagneticFieldStrength",
            "MagneticDipAngle",
            "MagneticDeclination",
            "Well"
        };

        private static List<string> BGSDataPointProperties = new List<string>
        {
            "CorrectedSurvey",
            "CreatedBy",
            "CreatedTime",
            "LastEditedBy",
            "LastEditedTime"
        };

        private static List<string> PlanSurveyProperties = new List<string>
        {
            "Solution",
            "AziErrorAzimuth",
            "AziErrorInclination",
            "AziErrorBe",
            "AziErrorDecle",
            "AziErrorConve",
            "AziErrordDecle",
            "AziErrorDipe",
            "AziErrorAzimuthMagnetic",
            "SolInc",
            "SolAzm",
            "RunNo",
            "CreatedBy",
            "LastEditedBy",
            "LastEditedTime"
        };

        private static List<string> OdisseusToolCodeSectionProperties = new List<string>
        {
            "Well",
            "PreviousWpEndDepth",
            "IsStartDepthValid",
            "IsEndDepthValid",
            "ShowEnd",
            "IsEndDepthEnabled"
        };

        private static List<string> OdisseusToolCodeParamsProperties = new List<string>
        {
            "Well",
            "DepthUnits",
            "TieinN",
            "TieinE",
            "TieinV",
            "SurveyLegNo",
            "ModelType",
            "ToolType",
            "SAGCorrected",
            "StdIFRIIFR",
            "BiasSymmetric",
            "MagneticMud",
            "ISCWSA_ERRORS",
            "DREFr_Fix",
            "DREF_Fix",
            "DREFr_Float",
            "DREF_Float",
            "ISCWSA_GYRO",
            "AccXYBias",
            "AccZBias",
            "AccSFE",
            "AccMis",
            "GravityB",
            "GyroXYrN",
            "GyroXYB1",
            "GyroXYB2",
            "GyroXYGdep1",
            "GyroXYGdep2",
            "GyroXYGdep3",
            "GyroXYGdep4",
            "GyroZrN",
            "GyroZB",
            "GyroZGdep1",
            "GyroZGdep2",
            "GyroSFE",
            "GyroMis",
            "WOLFFdeWARDT_ERRORS",
            "RelDepth",
            "Misalign",
            "TrueInc",
            "CompassRef",
            "DStringMag",
            "GyroError",
            "BPTYPEERRORS",
            "AzimuthRef",
            "GyroCompass",
            "ConeInclination",
            "ConeAzimuth",
            "MassUnbalInput",
            "MassUnbalSpin",
            "GyroDrift",
            "IsStartDepthValid",
            "CreatedBy",
            "CreatedTime",
            "LastEditedBy",
            "LastEditedTime"
        };

        private static List<string> OdisseusToolCodeProperties = new List<string>
        {
            "FilePath",
            "OdisseusToolCodeParameters"
        };

        private static List<string> MaxSurveyRuleSetResponseProperties = new List<string>
        {
            "CorrectedSurvey",
            "CreatedBy",
            "CreatedTime",
            "LastEditedBy",
            "LastEditedTime"
        };

        private static List<string> MaxSurveyActionResultProperties = new List<string>
        {
            "MaxSurveyRuleSetResponse",
            "CreatedBy",
            "CreatedTime",
            "LastEditedBy",
            "LastEditedTime"
        };

        private static List<string> MaxSurveyRuleResponseProperties = new List<string>
        {
            "MaxSurveyRuleSetResponse",
            "CreatedBy",
            "CreatedTime",
            "LastEditedBy",
            "LastEditedTime"
        };

        private static List<string> MaxSurveyPreConditionRuleProperties = new List<string>
        {
            "Solution"
        };

        private static List<string> UncertaintyProperties = new List<string>
        {
            "CorrectedSurvey",
            "CreatedBy",
            "CreatedTime",
            "LastEditedBy",
            "LastEditedTime"
        };

        private static List<string> MaxSurveyRuleProperties = new List<string>
        {
            "Solution",
            "PreConditionRule",
        };

        private static List<string> ShortSurveyProperties = new List<string>
        {
            "Run"
        };

        public static Dictionary<string, List<string>> ByProperty = new Dictionary<string, List<string>>
        {
            {"Well", WellProperties },
            {"Runs", RunProperties },
            {"RawSurveys", RawSurveyProperties },
            {"CorrectedSurvey", CorrectedSurveyProperties },
            {"Values", CorrectedSurveyValuesProperties },
            {"Solutions", SolutionProperties },
            {"Waypoints", WaypointProperties },
            {"BgsDataPoints", BGSDataPointProperties },
            {"PlanSurveys", PlanSurveyProperties },
            {"OdisseusToolCodeSections", OdisseusToolCodeSectionProperties },
            {"OdisseusToolCodeParams", OdisseusToolCodeParamsProperties },
            {"OdisseusToolCode", OdisseusToolCodeProperties },
            {"RulesResponse", MaxSurveyRuleResponseProperties },
            {"ActionResults", MaxSurveyActionResultProperties },
            {"ASARules", MaxSurveyRuleProperties },
            {"ShortSurveys",ShortSurveyProperties},
            {"ASAPreconditionRules",MaxSurveyPreConditionRuleProperties},
            {"RuleSetResponse",MaxSurveyRuleSetResponseProperties},
            {"MaxSurveyRuleSetResponse",MaxSurveyRuleSetResponseProperties},
            {"UncertaintyValues",UncertaintyProperties},
            {"OdisseusToolCodeParameters",OdisseusToolCodeParamsProperties},
        };

        public static Dictionary<string, List<string>> ByTable = new Dictionary<string, List<string>>
        {
            {"Well", WellProperties },
            {"Run", RunProperties },
            {"RawSurvey", RawSurveyProperties },
            {"CorrectedSurvey", CorrectedSurveyProperties },
            {"CorrectedSurveyValues", CorrectedSurveyValuesProperties },
            {"Solution", SolutionProperties },
            {"Waypoint", WaypointProperties },
            {"BgsDataPoint", BGSDataPointProperties },
            {"PlanSurvey", PlanSurveyProperties },
            {"OdisseusToolCodeSection", OdisseusToolCodeSectionProperties },
            {"OdisseusToolCodeParams", OdisseusToolCodeParamsProperties },
            {"OdisseusToolCode", OdisseusToolCodeProperties },
            {"MaxSurveyRuleResponse", MaxSurveyRuleResponseProperties },
            {"MaxSurveyActionResult", MaxSurveyActionResultProperties },
            {"MaxSurveyRule", MaxSurveyRuleProperties },
            {"ShortSurvey",ShortSurveyProperties},
            {"MaxSurveyPreConditionRule",MaxSurveyPreConditionRuleProperties},
            {"MaxSurveyRuleSetResponse",MaxSurveyRuleSetResponseProperties},
            {"Uncertainty",UncertaintyProperties},
        };
    }
}
