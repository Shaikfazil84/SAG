using Sperry.MxS.Core.Common.Constants.Routes.DataProvider;
using Sperry.MxS.Core.Common.Interfaces.IServiceManager;
using Sperry.MxS.Core.Common.Interfaces;
using Sperry.MxS.Core.Common.Models.Results;
using Sperry.MxS.Core.Common.Models;
using Sperry.MxS.WebApp.Common.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Sperry.MxS.Core.Common.Constants;
using Sperry.MxS.Core.Common.Helpers;
using Sperry.MxS.Core.Common.Requests;

namespace Sperry.MxS.WebApp.Services
{
    public class MxSBgsWebsiteService : IMxSBgsWebsiteService
    {
        private readonly IMxSDataProviderCommunicator _dataProviderCommunicator;

        private readonly IMxSConnectionUtility _mxSConnectionUtility;
       
        public MxSBgsWebsiteService(IMxSDataProviderCommunicator dataProviderCommunicator, IMxSConnectionUtility mxSConnectionUtility)
        {
            _dataProviderCommunicator = dataProviderCommunicator;
            _mxSConnectionUtility = mxSConnectionUtility;
        }
        
        public ResultObject<Guid> AddBgsWebsiteInfo(string accessToken, BGSWebsiteInfo website)
        {
            return _dataProviderCommunicator.PostToServer<Guid>($"{DataProviderRouteConstants.AddBgsWebsiteInfo}?username={RequestInfoHelper.GetEmailFromToken(accessToken)}", website, accessToken);
        }
        
        public ResultObject DeleteWebsiteInfo(string accessToken, Guid id)
        {
            return _dataProviderCommunicator.PostToServer<bool>($"{DataProviderRouteConstants.DeleteWebsiteInfo}", id, accessToken);
        }
        
        public ResultObject<List<BGSWebsiteInfo>> GetAllBgsWebsiteInfo(string accessToken)
        {
            return _dataProviderCommunicator.GetServerResponse<List<BGSWebsiteInfo>>($"{DataProviderRouteConstants.GetAllBgsWebsiteInfo}", accessToken);
        }
        
        public ResultObject<BGSWebsiteInfo> GetBgsWebsiteInfo(string accessToken, Guid id)
        {
            return _dataProviderCommunicator.PostToServer<BGSWebsiteInfo>($"{DataProviderRouteConstants.GetBgsWebsiteInfo}", id, accessToken);
        }
        
        public ResultObject<string> VerifyIfr1Connection(string accessToken, Guid websiteId)
        {
            ResultObject<string> result = new ResultObject<string>();

            ResultObject<ExternalWebRequest> webRequest = BuildIfr1WebRequest(accessToken, websiteId);
            if (!webRequest.Success || webRequest.Data == null)
            {
                result.AddError(webRequest.Message);
                return result;
            }

            BGSWebsiteInfo probe = new BGSWebsiteInfo
            {
                Websiteurl = webRequest.Data.Url,
                Username = webRequest.Data.UserName,
                Password = webRequest.Data.Password
            };

            string failure = _mxSConnectionUtility.Verify(probe);
            if (!string.IsNullOrEmpty(failure))
            {
                result.AddError(failure);
                return result;
            }

            result.Data = webRequest.Data.Url;
            return result;
        }
        
        public ResultObject<string> VerifyTestConnectionForAdmin(string accessToken, BGSWebsiteInfo info)
        {
            ResultObject<string> result = new ResultObject<string>();
            string failure = _mxSConnectionUtility.Verify(info);
            result.Data = failure;
            if (!string.IsNullOrEmpty(failure))
            {
                result.AddError(failure);
            }
            return result;
        }

        public ResultObject<List<BgsWebsiteSummary>> GetBgsWebsiteList(string accessToken)
        {
            ResultObject<List<BgsWebsiteSummary>> result = new ResultObject<List<BgsWebsiteSummary>>();

            ResultObject<List<BGSWebsiteInfo>> websites = GetAllBgsWebsiteInfo(accessToken);
            if (!websites.Success || websites.Data == null)
            {
                result.AddError("Unable to retrieve the list of BGS websites.");
                return result;
            }

            // Only sites whose URL follows the BGS layout can serve IFR1 waypoints.
            result.Data = websites.Data
                .Where(x => BgsWaypointUrlHelper.TryGetIfr1Url(x.Websiteurl, out _))
                .Select(x => new BgsWebsiteSummary
                {
                    Id = x.Id,
                    Websitename = x.Websitename,
                    Websiteurl = x.Websiteurl,
                    SiteStatus = x.SiteStatus
                })
                .ToList();

            return result;
        }

        public ResultObject<ExternalWebRequest> BuildIfr1WebRequest(string accessToken, Guid websiteId)
        {
            ResultObject<ExternalWebRequest> result = new ResultObject<ExternalWebRequest>();

            BGSWebsiteInfo info = ResolveWebsite(accessToken, websiteId);
            if (info == null)
            {
                result.AddError("The selected BGS website could not be found. Please contact an administrator.");
                return result;
            }

            if (!BgsWaypointUrlHelper.TryGetIfr1Url(info.Websiteurl, out string ifr1Url))
            {
                result.AddError($"The BGS website '{info.Websitename}' is not configured for IFR1 waypoints.");
                return result;
            }

            result.Data = new ExternalWebRequest
            {
                Url = ifr1Url,
                UserName = info.Username,
                Password = info.Password
            };

            return result;
        }

        // Falls back to the active website so a client with no stored selection still resolves correctly.
        private BGSWebsiteInfo ResolveWebsite(string accessToken, Guid websiteId)
        {
            if (websiteId != Guid.Empty)
            {
                ResultObject<BGSWebsiteInfo> single = GetBgsWebsiteInfo(accessToken, websiteId);
                return single.Success ? single.Data : null;
            }

            ResultObject<List<BGSWebsiteInfo>> all = GetAllBgsWebsiteInfo(accessToken);
            if (!all.Success || all.Data == null)
            {
                return null;
            }

            return all.Data.FirstOrDefault(x => MxSObservatoryConstant.ActiveWebsiteStatus.Equals(x.SiteStatus))
                   ?? all.Data.FirstOrDefault();
        }

        public ResultObject<bool> SwitchBgsWebsite(string accessToken)
        {
            return _dataProviderCommunicator.GetServerResponse<bool>($"{DataProviderRouteConstants.GetAllBgsWebsiteInfo}", accessToken);
        }
    }
}
