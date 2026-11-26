using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using Sperry.MxS.Core.Common.Helpers;
using Sperry.MxS.Core.Common.Models.Results;
using Sperry.MxS.Core.Common.Models.Security;
using System.IdentityModel.Tokens.Jwt;
using System.Net;

namespace Sperry.MxS.Core.Common.Middleware
{
    public class UserAuthorizationMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger _logger;

        private const string HEADER_AUTHORIZATION = "Authorization";
        private const string MxSUser = "MxSUser";
        private const string TOKEN_MAIL = "email";
        private const string TOKEN_FirstName = "GivenName";
        private const string TOKEN_LastName = "FamilyName";
        private const string TOKEN_NetworkId = "email";
        private const string APP_NAME = "AppName";

        public UserAuthorizationMiddleware(RequestDelegate next, ILoggerFactory loggerFactory)
        {
            _logger = loggerFactory.CreateLogger<UserAuthorizationMiddleware>();
            _next = next;
        }

        public async Task Invoke(HttpContext context)
        {
            if (context.Request.Headers.TryGetValue("Authorization", out var userToken))
            {
                string jwt = userToken.ToString().Substring(7);
                MxSUser mxSUser = GetUserEmail(jwt);
                context.Items.TryAdd("MxSUser", mxSUser);
            }
            else
            {
                MxSUser mxSUser = null;
                if (EnvironmentHelper.IsRigSite())
                {
                    Console.WriteLine("Rigsite is true in middelware");
                    mxSUser = new MxSUser
                    {
                        Email = "RigSiteUser@Halliburton.com",
                        FirstName = "RigSite",
                        LastName = "User",
                        NetworkId = "rigsite-user"
                    };
                }
                context.Items.TryAdd("MxSUser", mxSUser);
            }

            try
            {
                await _next.Invoke(context);
            }
            catch (Exception ex)
            {
                await HandleExceptionAsync(context, ex);
            }
        }

        private MxSUser GetUserEmail(string jwt)
        {
            MxSUser loggedInUser = new MxSUser();
            try
            {
                var handlerx = new JwtSecurityTokenHandler();
                JwtPayload jwtPayload = handlerx.ReadJwtToken(jwt).Payload;
                if (!jwtPayload.ContainsKey(TOKEN_MAIL))
                {
                    loggedInUser.Email = (string)jwtPayload[APP_NAME];
                    loggedInUser.FirstName = (string)jwtPayload[APP_NAME];
                    loggedInUser.LastName = (string)jwtPayload[APP_NAME];
                    loggedInUser.NetworkId = (string)jwtPayload[APP_NAME];
                }
                else
                {
                    loggedInUser.Email = (string)jwtPayload[TOKEN_MAIL];
                    loggedInUser.FirstName = (string)jwtPayload[TOKEN_FirstName];
                    loggedInUser.LastName = (string)jwtPayload[TOKEN_LastName];
                    loggedInUser.NetworkId = (string)jwtPayload[TOKEN_NetworkId];
                }
            }
            catch (Exception ex) { }
            return loggedInUser;
        }


        private static Task HandleExceptionAsync(HttpContext context, Exception exception)
        {
            var code = HttpStatusCode.InternalServerError; // 500 if unexpected

            var resultObject = new ResultObject();
            resultObject.AddException(exception);

            var result = JsonConvert.SerializeObject(resultObject);
            context.Response.ContentType = "application/json";
            context.Response.StatusCode = (int)code;
            return context.Response.WriteAsync(result);
        }
    }
}
