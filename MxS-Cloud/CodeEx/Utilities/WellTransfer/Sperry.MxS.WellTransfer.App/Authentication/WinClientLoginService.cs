using Sperry.MxS.Core.Common.Models.Configurations;
using Sperry.MxS.WellTransfer.App.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Security.Authentication;
using System.Text;
using System.Threading.Tasks;

namespace Sperry.MxS.WellTransfer.App.Authentication
{
    public interface IClientLoginService
    {
        AuthenticationResult Login(ApiServerSettings serverSettings);
    }

    public class WinClientLoginService : IClientLoginService
    {
        private AuthenticationResult _auth;
        public WinClientLoginService()
        {
            _auth = new AuthenticationResult();
        }

        [DllImport("wininet.dll", CharSet = CharSet.Auto, SetLastError = true)]
        static extern bool InternetGetCookieEx(string pchURL, string pchCookieName, StringBuilder pchCookieData, ref uint pcchCookieData, int dwFlags, IntPtr lpReserved);

        private const int INTERNET_COOKIE_HTTPONLY = 0x00002000;
        private const string COOKIEFINDER = ".AspNetCore.Cookies" + "=";
        private const string PROVIDERFINDER = "okta" + "=";

        public AuthenticationResult Login(ApiServerSettings serverSettings)
        {
            if (serverSettings != null)
            {
                var loginUrl = GetAbsoluteUri(serverSettings, serverSettings.LoginUrl);
                var loggedinUrl = GetAbsoluteUri(serverSettings, serverSettings.LoggedInUrl);

                // var loginUrl = "https://maxsurveystage.halliburton.com/Server/Login?Source=Internal";
                //var loggedinUrl = "https://maxsurveystage.halliburton.com/Server/Internal";

                //Check to see if already logged in.
                if (!CheckLogin(loggedinUrl))
                {
                    var authForm = new Authentication(loginUrl, loggedinUrl);
                    if (authForm.ShowDialog() ?? false)
                    {
                        if (!CheckLogin(authForm.GetCookies()))
                        {
                            throw new AuthenticationException("Failed to authenticate");
                        }
                    }
                }
            }
            return _auth;
        }

        private bool CheckLogin(IEnumerable<KeyValuePair<string, string>> cookies)
        {
            var cookie = cookies.FirstOrDefault(c => c.Key == AuthenticationResult.TokenName);
            var cookie2 = cookies.FirstOrDefault(c => c.Key == AuthenticationResult.ProviderName);
            if (cookie.Key == AuthenticationResult.TokenName && cookie2.Key == AuthenticationResult.ProviderName)
            {
                _auth.UpdateSession(cookie.Value, cookie2.Value);
                return true;
            }
            else if (cookie.Key == AuthenticationResult.TokenName)
            {
                _auth.UpdateSession(cookie.Value, "");
                return true;
            }

            return false;
        }

        private bool CheckLogin(string loggedinUrl)
        {
            var cookie = GetGlobalCookies(loggedinUrl);
            var cookies = cookie?.Split(';') ?? new string[0];
            var session = cookies.FirstOrDefault(c => c.Trim().StartsWith(COOKIEFINDER))?.Trim();
            var token = cookies.FirstOrDefault(c => c.Trim().StartsWith(PROVIDERFINDER))?.Trim();
            if (string.IsNullOrEmpty(session))
            {
                return false;
            }
            _auth.UpdateSession(session.Substring(COOKIEFINDER.Length), token?.Substring(PROVIDERFINDER.Length) ?? "");
            return true;
        }

        private static string GetGlobalCookies(string uri)
        {
            uint datasize = 1024;
            StringBuilder cookieData = new StringBuilder((int)datasize);
            if (InternetGetCookieEx(uri, null, cookieData, ref datasize, INTERNET_COOKIE_HTTPONLY, IntPtr.Zero)
                && cookieData.Length > 0)
            {
                return cookieData.ToString();
            }
            else
            {
                return null;
            }
        }
        private string GetAbsoluteUri(ApiServerSettings serverSettings, string relativeUrl)
        {
            Uri result;
            if (Uri.TryCreate(serverSettings.GetBaseUri(), relativeUrl, out result))
                return result.AbsoluteUri;
            else
                return $"{serverSettings.GetBaseUri()}{relativeUrl}";
        }

    }
}
