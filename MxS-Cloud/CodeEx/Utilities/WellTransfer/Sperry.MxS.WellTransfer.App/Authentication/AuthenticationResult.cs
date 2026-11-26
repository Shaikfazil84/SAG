using Sperry.MxS.WellTransfer.App.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sperry.MxS.WellTransfer.App.Authentication
{
    public class AuthenticationResult : IAuthenticationResult
    {
        public const string TokenName = ".AspNetCore.Cookies";
        public const string ProviderName = "okta";
        public bool IsValid()
        {
            return !string.IsNullOrEmpty(Session);
        }
        public string Session { get; private set; }
        public string Token { get; private set; }

        //public IUser LoggedInUser { get; set; }

        public void UpdateSession(string session)
        {
            Session = session;
        }
        public void UpdateSession(string session, string token)
        {
            Session = session;
            Token = token;
        }

        //public string GetUserDisplayName()
        //{
        //    return $"{LoggedInUser?.FirstName}{LoggedInUser?.LastName}({LoggedInUser?.Email})";
        //}
    }
}
