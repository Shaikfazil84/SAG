using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

namespace Sperry.TempMgr.App.Dialogs
{
    public class AuthenticationHandler
    {
        private readonly Uri _loginUrl;
        private IEnumerable<KeyValuePair<string, string>> _cookies;

        public AuthenticationHandler(string loginUrl, string loggedInUrl)
        {
            _loginUrl = new Uri("http://localhost:4200/Login?Source=Internal");
            Login();
        }

        public IEnumerable<KeyValuePair<string, string>> GetCookies()
        {
            return _cookies;
        }

        private void Login()
        {
            HttpClientHandler handler = new HttpClientHandler();
            handler.UseCookies = true;
            HttpClient httpClient = new HttpClient(handler);
            httpClient.Timeout = new TimeSpan(0, 2, 0);

            HttpResponseMessage httpResponseMessage = httpClient.GetAsync(_loginUrl).Result;
            if (httpResponseMessage.IsSuccessStatusCode)
            {
                OktaResponse oktaResponse = JsonConvert.DeserializeObject<OktaResponse>(httpResponseMessage.Content.ReadAsStringAsync().Result);
                if (oktaResponse != null && IsUSerInternal(oktaResponse.Email))
                {
                    List<KeyValuePair<string, string>> keyValuePairs = new List<KeyValuePair<string, string>>();
                    keyValuePairs.Add(new KeyValuePair<string, string>("okta", oktaResponse.AccessToken));
                    keyValuePairs.Add(new KeyValuePair<string, string>(".AspNetCore.Cookies", oktaResponse.AccessToken));
                    _cookies = keyValuePairs.ToArray();
                    LoginSuccessful = true;
                }
            }
        }

        private bool IsUSerInternal(string email)
        {
            if (!string.IsNullOrEmpty(email))
            {
                if ((email.EndsWith("@Halliburton.com", StringComparison.InvariantCultureIgnoreCase)) || (email.EndsWith("@corp.halliburton.com", StringComparison.InvariantCultureIgnoreCase)))
                {
                    return true;
                }
            }
            return false;
        }

        public bool LoginSuccessful { get; internal set; } = false;
    }

    public class OktaResponse
    {
        public string AccessToken { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;
    }
}
