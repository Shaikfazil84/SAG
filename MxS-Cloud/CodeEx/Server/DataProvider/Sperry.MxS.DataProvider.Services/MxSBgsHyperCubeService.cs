
using Sperry.MxS.Core.Common.Enums;
using Sperry.MxS.Core.Common.Interfaces;
using Sperry.MxS.Core.Common.Interfaces.Repositories;
using Sperry.MxS.Core.Common.Models;
using Sperry.MxS.Core.Common.Models.Results;

namespace Sperry.MxS.DataProvider.Services
{
    public class MxSBgsHyperCubeService : IMxSBgsHyperCubeService
    {
        private readonly IMxSBGSHypercubeRepository _bgsHypercubeRepository;
        private readonly IMxSClientRealtimeservice _clientRealtimeservice;

        public MxSBgsHyperCubeService(IMxSBGSHypercubeRepository bgsHypercubeRepository, IMxSClientRealtimeservice clientRealtimeservice)
        {
            _bgsHypercubeRepository = bgsHypercubeRepository;
            _clientRealtimeservice = clientRealtimeservice;
        }
        public ResultObject<List<HypercubeWebsiteInfo>> GetHypercubeWebSites(bool showActiveOnly)
        {
            ResultObject<List<HypercubeWebsiteInfo>> result = new ResultObject<List<HypercubeWebsiteInfo>>();
            List<HypercubeWebsiteInfo> datas = new List<HypercubeWebsiteInfo>();
            if (showActiveOnly)
            {
                datas = _bgsHypercubeRepository.GetAllHypercubeWebSites().Where(x => x.SiteStatus == "Active").ToList();
            }
            else
            {
                datas = _bgsHypercubeRepository.GetAllHypercubeWebSites().ToList();
            }
            result.Data = datas;
            return result;
        }
        public ResultObject AddHypercubeWebSite(HypercubeWebsiteInfo hypercubeWebsite)
        {
            ResultObject result = new ResultObject();

            bool flag = _bgsHypercubeRepository.AddHypercubeWebSite(hypercubeWebsite);
            if (flag)
            {
                return result;
            }
            else
            {
                string message = "HypercubeWebsite Id is already exists";
                result.AddError(message);
            }
            return result;
        }

        public ResultObject DeleteHypercubeWebSite(Guid hyperCubeId)
        {
            ResultObject result = new ResultObject();

            HypercubeWebsiteInfo hypercubeWebsite = _bgsHypercubeRepository.GetHypercubeWebSite(hyperCubeId);
            if (hypercubeWebsite != null)
            {
                _bgsHypercubeRepository.DeleteHypercubeWebSite(hypercubeWebsite);
                result.AddMessage($"HyperCube Website {hyperCubeId} Deleted Successfully ");
            }
            else
            {
                string message = $"HyperCube Website not found  {hyperCubeId}";
                result.AddError(message);
            }
            _clientRealtimeservice.BroadcastAdminUpdate(hyperCubeId, MxSUpdateType.HypercubeWebsiteInfo, MxSUpdateActionType.Delete);

            return result;
        }

        public ResultObject<BGSDataPoint> GetHyperCubePoint(string hyperCubeId, BGSDataPoint requestedBgsDataPoint)
        {
            throw new NotImplementedException();
        }

        public ResultObject<BGSDataPoint> GetHyperCubePoint(BgsHyperCubeRequestHeader bgsHyperCubeRequestHeader)
        {
            throw new NotImplementedException();
        }

        public ResultObject<List<ResultObject<BGSDataPoint>>> GetBgsDataForSurveys(string hyperCubeId, IEnumerable<BGSDataPoint> requestedBgsDataPoints)
        {
            throw new NotImplementedException();
        }
    }
}
