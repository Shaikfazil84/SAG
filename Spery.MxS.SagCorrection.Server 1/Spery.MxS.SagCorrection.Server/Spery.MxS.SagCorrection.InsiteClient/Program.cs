using System;
using System.Threading.Tasks;
using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;

namespace Spery.MxS.SagCorrection.InsiteClient
{
    /// <summary>
    /// Reads sag-correction inputs from INSITE (hard-coded well/run/server in <see cref="Options"/>),
    /// builds the server request payload, and POSTs it to the Sag Correction API.
    /// Runs as x86 / net481 (INSITE assemblies are x86).
    /// </summary>
    internal static class Program
    {
        private static readonly JsonSerializerSettings JsonSettings = new JsonSerializerSettings
        {
            ContractResolver = new CamelCasePropertyNamesContractResolver(),
            Formatting = Formatting.Indented,
            NullValueHandling = NullValueHandling.Ignore,
        };

        private static async Task<int> Main(string[] args)
         {
            // All inputs are hard-coded in Options (well/run/server/tool type/descriptions, etc.).
            var o = new Options();

            SagRequest request;
            try
            {
                var reader = new InsiteReader();
                Console.WriteLine($"Connecting to INSITE server '{(string.IsNullOrEmpty(o.Server) ? "(default)" : o.Server)}'...");
                reader.Connect(o.Server);
                Console.WriteLine($"Reading well '{o.Well}' run '{o.Run}' (drillstring '{o.DrillStringDesc}')...");
                request = reader.BuildRequest(o);
                Console.WriteLine($"Built request: {request.Components.Count} components, " +
                                  $"{request.HoleSections.Count} hole sections, {request.Stations.Count} stations.");
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"Failed to build request from INSITE: {ex.Message}");
                return 1;
            }

            string json = JsonConvert.SerializeObject(request, JsonSettings);

            var client = new SagApiClient(o.Url, o.Path, o.Insecure);
            Console.WriteLine($"POST {client.Endpoint}");
            try
            {
                (int status, string body) = await client.SendAsync(json);
                Console.WriteLine($"HTTP {status}");
                Console.WriteLine(TryPretty(body));
                return (status >= 200 && status < 300) ? 0 : 1;
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"Request to server failed: {ex.Message}");
                if (ex.InnerException != null) Console.Error.WriteLine($"  {ex.InnerException.Message}");
                return 1;
            }
        }

        private static string TryPretty(string json)
        {
            if (string.IsNullOrWhiteSpace(json)) return "(empty response)";
            try { return JsonConvert.SerializeObject(JsonConvert.DeserializeObject(json), Formatting.Indented); }
            catch { return json; }
        }
    }
}
