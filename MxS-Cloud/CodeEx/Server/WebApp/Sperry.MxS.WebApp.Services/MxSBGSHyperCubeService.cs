using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Sperry.MxS.Core.Common.Interfaces;
using Sperry.MxS.Core.Common.Interfaces.IServiceManager;
using Sperry.MxS.Core.Common.Models;
using Sperry.MxS.Core.Common.Models.Results;
using Sperry.MxS.Core.Common.Constants.Routes.DataProvider;
using Sperry.MxS.WebApp.Common.Interfaces;

namespace Sperry.MxS.WebApp.Services
{
    public class MxSBGSHyperCubeService : IMxSBGSHyperCubeService
    {
        private readonly IMxSDataProviderCommunicator _dataProviderCommunicator;

        public MxSBGSHyperCubeService(IMxSDataProviderCommunicator dataProviderCommunicator)
        {
            _dataProviderCommunicator = dataProviderCommunicator;
        }
        
        public ResultObject<List<HypercubeWebsiteInfo>> GetHypercubeWebSites(string accessToken, bool showActiveOnly)
        {
            return _dataProviderCommunicator.GetServerResponse<List<HypercubeWebsiteInfo>>($"{DataProviderRouteConstants.GetHypercubeWebSites}?Active={showActiveOnly}", accessToken);
        }
        
        public ResultObject<List<ResultObject<BGSDataPoint>>> GetBgsDataForSurveys(string accessToken, string hyperCubeId, IEnumerable<BGSDataPoint> surveys)
        {
            return _dataProviderCommunicator.PostToServer<List<ResultObject<BGSDataPoint>>>($"{DataProviderRouteConstants.GetBgsDataForSurveys}?hypercubeId={hyperCubeId}", surveys, accessToken);
        }

        public ResultObject AddHypercubeWebSite(string accessToken, HypercubeWebsiteInfo hypercubeWebsite)
        {
            return _dataProviderCommunicator.PostToServer<bool>($"{DataProviderRouteConstants.AddHypercubeWebSite}", hypercubeWebsite, accessToken);

        }
        
        public ResultObject DeleteHypercubeWebSite(string accessToken, Guid hyperCubeId)
        {
            return _dataProviderCommunicator.GetServerResponse<bool>($"{DataProviderRouteConstants.DeleteHypercubeWebSite}?hyperCubeId={hyperCubeId}", accessToken);
        }
        
        public ResultObject<BGSDataPoint> GetHyperCubePoint(string accessToken, string hyperCubeId, BGSDataPoint requestedBgsDataPoint)
        {
            return _dataProviderCommunicator.PostToServer<BGSDataPoint>($"{DataProviderRouteConstants.GetHyperCubePoint}?hypercubeId={hyperCubeId}", requestedBgsDataPoint, accessToken);
        }

        public ResultObject<BGSDataPoint> GetHyperCubePoint(string accessToken, BgsHyperCubeRequestHeader bgsHyperCubeRequestHeader)
        {
            return _dataProviderCommunicator.PostToServer<BGSDataPoint>($"{DataProviderRouteConstants.GetHyperCubePoint}", bgsHyperCubeRequestHeader);
        }
    }
}
