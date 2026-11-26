using MaxSurvey.Agent.Common.Models.Results;

namespace MaxSurvey.Agent.Common.Interfaces
{
    public interface ISagInputService
    {
        /// <summary>
        /// Reads the sag correction inputs for a well/run from INSITE (BHA, hole sections, run
        /// parameters) and submits them to the WebApp for storage. Called on run creation.
        /// </summary>
        ResultObject<bool> SubmitSagInputsToWebApp(string well, string run, string token);
    }
}
