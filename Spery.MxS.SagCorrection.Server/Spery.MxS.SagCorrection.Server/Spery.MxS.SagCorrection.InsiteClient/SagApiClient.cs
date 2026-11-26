using System;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;

namespace Spery.MxS.SagCorrection.InsiteClient
{
    /// <summary>POSTs the built request payload to the Sag Correction server.</summary>
    internal sealed class SagApiClient
    {
        private readonly string _endpoint;
        private readonly bool _insecure;

        public SagApiClient(string baseUrl, string path, bool insecure)
        {
            _endpoint = baseUrl.TrimEnd('/') + path;
            _insecure = insecure;
        }

        public async Task<(int status, string body)> SendAsync(string json)
        {
            ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;

            // Dev convenience: trust the local self-signed cert. Use the framework-wide callback on
            // ServicePointManager (available across System.Net.Http versions) rather than the
            // HttpClientHandler property, which is missing in the older x86 System.Net.Http here.
            if (_insecure)
                ServicePointManager.ServerCertificateValidationCallback = (sender, cert, chain, errors) => true;

            using (var client = new HttpClient())
            {
                client.Timeout = TimeSpan.FromMinutes(5);
                var content = new StringContent(json, Encoding.UTF8, "application/json");
                using (HttpResponseMessage resp = await client.PostAsync(_endpoint, content))
                {
                    string body = await resp.Content.ReadAsStringAsync();
                    return ((int)resp.StatusCode, body);
                }
            }
        }

        public string Endpoint => _endpoint;
    }
}
