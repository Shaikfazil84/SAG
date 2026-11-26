using Sperry.MxS.Core.Common.Models.Results;
using Sperry.MxS.Core.Common.Models;
using Sperry.MxS.Core.Common.Requests;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sperry.MxS.WebApp.Common.Interfaces
{
    public interface IMxSBgsWebsiteService
    {
        ResultObject<List<BGSWebsiteInfo>> GetAllBgsWebsiteInfo(string accessToken);

        ResultObject<List<BgsWebsiteSummary>> GetBgsWebsiteList(string accessToken);

        ResultObject<BGSWebsiteInfo> GetBgsWebsiteInfo(string accessToken,Guid id);

        ResultObject DeleteWebsiteInfo(string accessToken, Guid id);

        ResultObject<Guid> AddBgsWebsiteInfo(string accessToken, BGSWebsiteInfo website);

        ResultObject<string> VerifyIfr1Connection(string accessToken, Guid websiteId);

        ResultObject<string> VerifyTestConnectionForAdmin(string accessToken, BGSWebsiteInfo info);

        /// <summary>
        /// Builds an IFR1 waypoint request using credentials held server-side. Never populated from client input.
        /// </summary>
        ResultObject<ExternalWebRequest> BuildIfr1WebRequest(string accessToken, Guid websiteId);

        ResultObject<bool> SwitchBgsWebsite(string accessToken);
    }
}
