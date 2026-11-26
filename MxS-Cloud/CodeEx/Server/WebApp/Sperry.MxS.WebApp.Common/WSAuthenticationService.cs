using DocumentFormat.OpenXml.Spreadsheet;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Http;
using Sperry.MxS.Core.Common.Enums;
using Sperry.MxS.Core.Common.Models.Security;
using Sperry.MxS.WebApp.Common.Helpers;
using System;
using System.Collections.Generic;
using System.DirectoryServices.AccountManagement;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
using IAuthenticationService = Sperry.MxS.WebApp.Common.Interfaces.IAuthenticationService;


namespace Sperry.MxS.WebApp.Common
{
    public class WSAuthenticationService : IAuthenticationService
    {
        private MxSUser _user;
        private HttpContext Context { get; set; }
        public WSAuthenticationService(IHttpContextAccessor httpContextAccessor)
        {
            this.Context = httpContextAccessor.HttpContext;
        }

        public static ClaimsPrincipal CreateClaims(MxSUser user)
        {
            return CreateClaims(user, "Federation");
        }

        private static ClaimsPrincipal CreateClaims(MxSUser user, string authenticationType)
        {
            List<Claim> claims = new List<Claim>();
            claims.Add(new Claim("FirstName", user.FirstName));
            claims.Add(new Claim("LastName", user.LastName));
            claims.Add(new Claim("Email", user.Email ?? ""));

            claims.Add(new Claim("NetworkId", user.NetworkId));
            claims.Add(new Claim("UserType", user.Type.ToString()));
            claims.Add(new Claim("Domain", user.Domain));

            //TODO: Need to implement roles if any

            string nameIdentifier;
            if (user.Type == MxSUserType.Internal)
                nameIdentifier = "NetworkId";
            else
                nameIdentifier = "Email";

            var identity = new ClaimsIdentity(claims, authenticationType, nameIdentifier, "UserType");
            var claimsUser = new ClaimsPrincipal(identity);
            return claimsUser;

        }

        public static ClaimsPrincipal CreateInternalClaims(string identityUserName)
        {
            //TODO: Validate domain name
            UserPrincipal principal = UserPrincipal.FindByIdentity(new PrincipalContext(ContextType.Domain), identityUserName);
            if (principal == null)
            {
                //messageContent = "Unable to authenticate. Please contact administrator";
                return null;
            }
            else
            {
                var user = new MxSUser();
                user.FirstName = principal.GivenName ?? "";
                user.LastName = principal.Surname ?? "";
                user.Email = principal.EmailAddress ?? "";
                user.NetworkId = AuthenticationHelper.RemoveDomainFromNetworkId(identityUserName) ?? "";
                user.Type = MxSUserType.Internal;
                user.Domain = AuthenticationHelper.GetDomainFromNetworkId(identityUserName) ?? "";

                return CreateClaims(user, "Negotiate");

            }
            //messageContent = "Login completed";
        }

        public async Task<bool> LogoutAsync()
        {
            await Context.SignOutAsync("Cookies");
            return true;
        }

        private MxSUser User
        {
            get { return _user; }
            set { _user = value; }// this need to private once auth is working
        }

        public string GetUserDisplayName()
        {
            return Context.User.Identity.Name;
        }
    }
}
