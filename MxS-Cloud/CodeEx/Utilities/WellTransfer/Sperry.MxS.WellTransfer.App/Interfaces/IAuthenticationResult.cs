using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sperry.MxS.WellTransfer.App.Interfaces
{
    public interface IAuthenticationResult
    {
        bool IsValid();
        string Session { get; }
        string Token { get; }
        //IUser LoggedInUser { get; set; }
        void UpdateSession(string session);
        void UpdateSession(string session, string token);
        //string GetUserDisplayName();
    }
}
