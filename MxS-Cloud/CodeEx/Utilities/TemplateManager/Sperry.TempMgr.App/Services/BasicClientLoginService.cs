using MaxSurvey.Core.Infrastructure.Configuration;
using MaxSurvey.Core.Infrastructure.Interfaces.Services;
using MaxSurvey.Core.Infrastructure.Security;
using MaxSurvey.Core.RulesEngine.Interfaces;
using Microsoft.AspNetCore.Http.Features.Authentication;
using Sperry.TempMgr.App.Dialogs;
using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.Linq;
using System.Security.Authentication;
using System.Text;
using System.Threading.Tasks;

namespace Sperry.TempMgr.App.Services
{
    [Export(typeof(IClientLoginService))]
    public class BasicClientLoginService : IClientLoginService
    {

        [ImportingConstructor]
        public BasicClientLoginService( IApiSettingsService apiSettingsService)
        {
            _apiSettingsService = apiSettingsService;
        }

        private IApiSettingsService _apiSettingsService;
        private IAuthenticationResult _result;
        public IAuthenticationResult Login()
        {
            _result = new AuthenticationResult();
            if (_apiSettingsService.SelectedApiServerSettings != null)
            {
                var serverSettings = _apiSettingsService.SelectedApiServerSettings;
                var loginUrl = GetAbsoluteUri(serverSettings, serverSettings.LoginUrl);
                var loggedinUrl = GetAbsoluteUri(serverSettings, serverSettings.LoggedInUrl);
                if (!CheckLogin(loggedinUrl))
                {
                    var authForm = new AuthenticationHandler(loginUrl, loggedinUrl);
                    if (authForm.LoginSuccessful)
                    {
                        var cookies = authForm.GetCookies();
                        if (!CheckLogin(authForm.GetCookies()))
                        {
                            throw new AuthenticationException("Failed to authenticate");
                        }
                    }
                }
            }
            return _result;
        }
        private string GetAbsoluteUri(ApiServerSettings serverSettings, string relativeUrl)
        {
            Uri result;
            if (Uri.TryCreate(serverSettings.GetBaseUri(), relativeUrl, out result))
                return result.AbsoluteUri;
            else
                return $"{serverSettings.GetBaseUri()}{relativeUrl}";
        }

        private bool CheckLogin(string loggedinUrl)
        {
            return false;
        }

        private bool CheckLogin(IEnumerable<KeyValuePair<string, string>> cookies)
        {
            var cookie = cookies.FirstOrDefault(c => c.Key == AuthenticationResult.TokenName);
            var cookie2 = cookies.FirstOrDefault(c => c.Key == AuthenticationResult.ProviderName);
            var refreshCookie = cookies.FirstOrDefault(c => c.Key == AuthenticationResult.RefreshTokenName);
            if (!refreshCookie.Equals(default(KeyValuePair<string, string>)) && refreshCookie.Key == AuthenticationResult.RefreshTokenName)
            {
                _result.UpdateRefreshToken(refreshCookie.Value);
            }
            if (cookie.Key == AuthenticationResult.TokenName && cookie2.Key == AuthenticationResult.ProviderName)
            {
                _result.UpdateSession(cookie.Value, cookie2.Value);
                return true;
            }
            else if (cookie.Key == AuthenticationResult.TokenName)
            {
                _result.UpdateSession(cookie.Value, "");
                return true;
            }

            return false;
        }
    }
}
