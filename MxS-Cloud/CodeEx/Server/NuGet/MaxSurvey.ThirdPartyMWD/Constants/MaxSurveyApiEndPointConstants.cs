
namespace MaxSurvey.ThirdPartyMWD.Constants
{
    public static class MaxSurveyApiEndPointConstants
    {
        public const string GetThirdPartyAllWellsForUser = "/wells/getthirdpartyallwellsforuser";
        public const string GetThirdPartyWellForUser = "/wells/getthirdpartywellforuser/{wellId}";
        public const string ParseSurveysFromExcel = "/SurveyImporter/ProcessSurvey/{wellId}";
        public const string ThirdPartySubmitSurveys = "/SurveyImporter/ThirdPartySubmitSurveys/{wellId}";
    }
}
