using MaxSurvey.Core.Infrastructure.Security;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sperry.TempMgr.App.Services
{
    public class TokenManager
    {
        private static IAuthenticationResult _token;

        public static void SetToken(IAuthenticationResult token)
        {
            _token = token;
        }

        public static IAuthenticationResult GetToken()
        {
            return _token;
        }
    }

}
