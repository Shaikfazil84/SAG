
namespace MaxSurvey.ThirdPartyIFS.Constants
{
    public static class IfsApiEndPointConstants
    {
        public const string GetThirdPartyAllWellsForUser = "/wells/getthirdpartyallwellsforuser";
        public const string GetThirdPartyWellForUser = "/wells/getthirdpartywellforuser/{wellId}";
        public const string GetThirdPartyIfsResultForUser = "/wells/getthirdpartyifsresult/{wellId}";
        public const string ParseIfsSurveysFromExcel = "/SurveyImporter/ParseIfsSurveys/{wellId}";
        public const string SubmitIfsSurveys = "/Ifs/SubmitIfsSurveys";
    }
}
