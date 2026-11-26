using MxSTokenGenerator.Controllers;
using System.Diagnostics;
using System.IdentityModel.Tokens.Jwt;

namespace MxSTokenGenerator
{
    public class MxSAuthenticationService : IMxSAuthenticationService
    {
        private string _host = $"http://localhost:4200";
        private bool _isTokenReceived = false;
        private OktaResponse? _oktaResponse = null;

        public OktaResponse Login(string source = "")
        {
            if (_oktaResponse == null)
            {
                StartWebClient();
                while (!_isTokenReceived) { Thread.Sleep(1000); }
                OktaResponse oktaResponse = new OktaResponse()
                {
                    AccessToken = _oktaResponse != null ? _oktaResponse.AccessToken : string.Empty,
                    Email = _oktaResponse != null ? _oktaResponse.Email : string.Empty,
                };
                _oktaResponse = null;
                _isTokenReceived = false;
                return oktaResponse;
            }
            return _oktaResponse;
        }

        public void SaveToken(OktaResponse oktaResponse)
        {
            _oktaResponse = oktaResponse;
            if (_oktaResponse != null)
            {
                 _oktaResponse.Email = GetEmail(_oktaResponse.AccessToken);
                _isTokenReceived = true;
            }
        }

        private string GetEmail(string token)
        {
            try
            {
                var handler = new JwtSecurityTokenHandler();
                var jwtSecurityToken = handler.ReadJwtToken(token).Payload;
                string Email = (string)jwtSecurityToken["email"];
                if (!string.IsNullOrEmpty(Email))
                    return Email;
            }
            catch { }
            return string.Empty;
        }

        private void StartWebClient()
        {
            try
            {
                using (Process p = Process.Start("C:\\Program Files (x86)\\Microsoft\\Edge\\Application\\msedge.exe", "--InPrivate " + _host)) { } ;
            }
            catch (Exception) 
            {
                using (Process p = Process.Start("C:\\Program Files\\Google\\Chrome\\Application\\chrome.exe", "--incognito " + _host)) { } ;
            }
        }
    }

    public interface IMxSAuthenticationService
    {
        public OktaResponse Login(string source = "");
        public void SaveToken(OktaResponse oktaResponse);
    }
}
