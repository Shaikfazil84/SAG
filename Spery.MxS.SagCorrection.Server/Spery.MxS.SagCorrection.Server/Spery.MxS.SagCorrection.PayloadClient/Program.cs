using System;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;

namespace Spery.MxS.SagCorrection.PayloadClient
{
    /// <summary>
    /// Standalone client for the Sag Correction API. Reads a request payload from a JSON file and
    /// POSTs it to the server, then prints the HTTP status and the (pretty-printed) response.
    /// No reference to the algorithm library or INSITE — just a file and an HTTP call.
    /// </summary>
    internal static class Program
    {
        private const string DefaultUrl = "https://localhost:5001";
        private const string DefaultPath = "/api/sagcorrection/correct";

        private static async Task<int> Main(string[] args)
        {
            var options = CliOptions.Parse(args);
            if (options == null)
            {
                PrintUsage();
                return 2;
            }

            if (!File.Exists(options.File))
            {
                Console.Error.WriteLine($"Request file not found: {options.File}");
                return 2;
            }

            string payload = File.ReadAllText(options.File);

            // Fail fast on malformed JSON before hitting the network.
            try
            {
                JsonConvert.DeserializeObject(payload);
            }
            catch (JsonException ex)
            {
                Console.Error.WriteLine($"Request file is not valid JSON: {ex.Message}");
                return 2;
            }

            string endpoint = options.Url.TrimEnd('/') + options.Path;
            Console.WriteLine($"POST {endpoint}");
            Console.WriteLine($"Body: {options.File} ({payload.Length} chars)");
            Console.WriteLine(new string('-', 60));

            var handler = new HttpClientHandler();
            if (options.Insecure)
            {
                // Dev convenience: trust the local ASP.NET self-signed cert.
                handler.ServerCertificateCustomValidationCallback = (m, c, ch, e) => true;
            }
            ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;

            using (var client = new HttpClient(handler))
            {
                client.Timeout = TimeSpan.FromMinutes(5);
                var content = new StringContent(payload, Encoding.UTF8, "application/json");

                try
                {
                    using (HttpResponseMessage response = await client.PostAsync(endpoint, content))
                    {
                        string body = await response.Content.ReadAsStringAsync();
                        Console.WriteLine($"HTTP {(int)response.StatusCode} {response.StatusCode}");
                        Console.WriteLine(new string('-', 60));
                        Console.WriteLine(TryPretty(body));
                        return response.IsSuccessStatusCode ? 0 : 1;
                    }
                }
                catch (HttpRequestException ex)
                {
                    Console.Error.WriteLine($"Request failed: {ex.Message}");
                    if (ex.InnerException != null)
                        Console.Error.WriteLine($"  {ex.InnerException.Message}");
                    return 1;
                }
            }
        }

        private static string TryPretty(string json)
        {
            if (string.IsNullOrWhiteSpace(json)) return "(empty response)";
            try
            {
                object parsed = JsonConvert.DeserializeObject(json);
                return JsonConvert.SerializeObject(parsed, Formatting.Indented);
            }
            catch
            {
                return json;
            }
        }

        private static void PrintUsage()
        {
            Console.WriteLine("Sag Correction payload client");
            Console.WriteLine();
            Console.WriteLine("Usage:");
            Console.WriteLine("  PayloadClient --file <request.json> [--url <baseUrl>] [--path <apiPath>] [--secure]");
            Console.WriteLine();
            Console.WriteLine("Options:");
            Console.WriteLine("  --file   Path to the request payload JSON (required).");
            Console.WriteLine($"  --url    Server base URL (default {DefaultUrl}).");
            Console.WriteLine($"  --path   API path (default {DefaultPath}).");
            Console.WriteLine("  --secure Validate the server TLS certificate (default: skipped for localhost).");
            Console.WriteLine();
            Console.WriteLine("Examples:");
            Console.WriteLine("  PayloadClient --file samples\\motor-request.json");
            Console.WriteLine("  PayloadClient --file samples\\regulus-request.json --url https://my-host:5001");
        }

        private sealed class CliOptions
        {
            public string File;
            public string Url = DefaultUrl;
            public string Path = DefaultPath;
            public bool Insecure = true;

            public static CliOptions Parse(string[] args)
            {
                var o = new CliOptions();
                for (int i = 0; i < args.Length; i++)
                {
                    switch (args[i].ToLowerInvariant())
                    {
                        case "--file": o.File = Next(args, ref i); break;
                        case "--url": o.Url = Next(args, ref i); break;
                        case "--path": o.Path = Next(args, ref i); break;
                        case "--secure": o.Insecure = false; break;
                        case "-h":
                        case "--help": return null;
                        default:
                            Console.Error.WriteLine($"Unknown argument: {args[i]}");
                            return null;
                    }
                }

                return string.IsNullOrEmpty(o.File) ? null : o;
            }

            private static string Next(string[] args, ref int i)
            {
                return (i + 1 < args.Length) ? args[++i] : null;
            }
        }
    }
}
