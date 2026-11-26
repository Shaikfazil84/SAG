using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MaxSurvey.Agent.Common.Constants.Routes
{
    public class MxSWebAppEndPointConstants
    {
        public const string BaseUrl = "api/v1/[controller]";

        public const string SubmitSurveys = "receiver/surveys";

        public const string RetrieveSurvey = "receiver";

        public const string SaveWellFromCompressedRequest = "wells/save/compress";

        public const string UpdateWellRequest = "wells/UpdateWell";

        public const string GetASAGlobalMandatoryRules = "asa/globalmandatoryrules";

        public const string GetWellWithInsiteId = "wells/insite/{insitewellid}";

        public const string GetVersion = "serverversion";

        public const string ProcessIfs = "Ifs/ProcessIfs";

        public const string ProcessRealtimeIfsRow = "Ifs/ProcessRealtimeIfsRow";

        public const string GetIfsResults = "Ifs/GetIfsResults";

        public const string GetIfsResultsByWell = "Ifs/GetIfsResultsByWell";

        public const string SubmitSagInputs = "Sag/ProcessSagInputs";

    }
}
