using Newtonsoft.Json;
using DDEWebServer.Models;              // DDEBHAModelInputs (DDEService.Common.dll)
using Sperry.DDEWebServer.Service;      // DDECalcService (copied into this adapter)
using GenericBHAModel.DDE;              // IDdeForceSolver (SagCorrection.Algorithm.dll)

namespace SagCorrection.Algorithm.Matlab
{
    /// <summary>
    /// In-process RSS force/rate solver. Bridges the library's DDE JSON wire format to the MATLAB
    /// <c>DDECalcService</c> (<c>DDEModelv3.dll</c>) with no HTTP: deserialize the config JSON into
    /// <see cref="DDEBHAModelInputs"/>, run MATLAB, serialize the result back to JSON.
    /// Requires MATLAB Runtime R2023b and an x64 process.
    /// </summary>
    public sealed class MatlabDdeForceSolver : IDdeForceSolver
    {
        public string Force(string requestJson) => Run(requestJson, false);
        public string Rate(string requestJson) => Run(requestJson, true);

        private static string Run(string requestJson, bool calcRate)
        {
            var inputs = JsonConvert.DeserializeObject<DDEBHAModelInputs>(requestJson);
            var result = DDECalcService.Instance.CalculateModelForce(inputs, calcRate);
            return JsonConvert.SerializeObject(result);
        }
    }
}
