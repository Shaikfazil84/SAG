using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sperry.MxS.Core.Common.Constants
{
    public static class MxSProcessorEndPointConstants
    {
        public const string BaseRoot = "api/v1";

        public const string ParseSurveysFromExcel = "SurveyImporter/ProcessSurvey/{wellId}";
        public const string ParseIfsSurveysFromExcel = "SurveyImporter/ParseIfsSurveys/{wellId}";

        public const string ThirdPartySubmitSurveys = "SurveyImporter/ThirdPartySubmitSurveys/{wellId}";

        public const string GetCellColors = "SurveyImporter/CellColors";

        public const string SubmitSurvey = "Well/SubmitSurvey";

        public const string SubmitSurveysFromAgent = "Well/SubmitSurveysFromAgent";

        public const string RetrieveCorrectedSurvey = "Well/RetrieveCorrectedSurvey";

        public const string ProcessWorkBenchView = "WorkBench/ProcessWorkBenchView";

        public const string OpenWorkBenchViewForPlanSurvey = "WorkBench/OpenWorkBenchViewForPlanSurvey";

        public const string ProcessSurveysFromWorkBench = "WorkBench/ProcessSurveysFromWorkBench";

        public const string ProcessRawSurveys = "ProcessSurveys/ProcessRawSurveys";

        public const string ProcessCorrectedSurveys = "ProcessSurveys/ProcessCorrectedSurveys";

        public const string RestoreCorrectedSurveys = "ProcessSurveys/RestoreCorrectedSurveys";

        public const string ProcessPlanSurveys = "ProcessSurveys/ProcessPlanSurveys";

        public const string ParseImportSurveys = "SurveyImporter/ProcessSurvey";

        public const string ImportRawSurveys = "ProcessSurveys/ImportRawSurveys";

        public const string ImportRawSurveysSkipPreview = "ProcessSurveys/ImportRawSurveysSkipPreview";

        public const string ProcessSurveyTypeChange = "ProcessSurveys/ProcessSurveyTypeChange";

        public const string RetrieveCorrectedSurveyFromAgent = "Well/RetrieveCorrectedSurveyFromAgent";

        public const string ReadDataFromMRDFile = "ProcessSurveys/ReadDataFromMRDFile";

        public const string ReadPlanSurveys = "ProcessSurveys/ReadPlanSurveys";

        public const string GetUnitsForASARules = "Well/GetUnitsForASARules";

        public const string SimulateRules = "ASA/Simulate";

        public const string EquationToUnitConverter = "ASA/ConvertExpressionToUnit";

        public const string ConvertRulesForUnitSystem = "ASA/ConvertRulesForUnitSystem";

        public const string ImportSurveysFromGrid = "ProcessSurveys/ImportSurveysFromGrid";

        public const string ProcessIfsCalculation = "Ifs/ProcessIfsCalculation";
    }
}
