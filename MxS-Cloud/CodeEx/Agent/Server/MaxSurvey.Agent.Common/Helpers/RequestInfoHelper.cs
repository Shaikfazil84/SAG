using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MaxSurvey.Agent.Common.Helpers
{
    public static class RequestInfoHelper
    {
        public static string GetToken(HttpContext httpContext)
        {
            if (httpContext != null && httpContext.Request.Headers.TryGetValue("Authorization", out var userToken))
            {
                var jwt = userToken.ToString().Substring(7);
                return jwt;
            }
            return "";
        }
    }

}
