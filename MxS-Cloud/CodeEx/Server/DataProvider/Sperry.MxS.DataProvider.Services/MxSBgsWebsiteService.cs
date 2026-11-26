using Sperry.MxS.DataProvider.Common.Interfaces;
using Sperry.MxS.Core.Common.Interfaces;
using Sperry.MxS.Core.Common.Interfaces.Repositories;
using Sperry.MxS.Core.Common.Constants;
using Sperry.MxS.Core.Common.Models.Results;
using Sperry.MxS.Core.Common.Models;
using Sperry.MxS.Core.Common.Enums;

namespace Sperry.MxS.DataProvider.Services
{
    public class MxSBgsWebsiteService : IMxSBgsWebsiteService
    {
        private readonly IMxSAuditService _auditService;
        private readonly IMxSBgsWebsiteRepository _bgsWebsiteRepository;
        private readonly IMxSClientRealtimeservice _clientRealtimeservice;
        private const string ActiveWebsiteStatus = MxSObservatoryConstant.ActiveWebsiteStatus;
        public MxSBgsWebsiteService(IMxSBgsWebsiteRepository bgsWebsiteRepository, IMxSAuditService auditService, IMxSClientRealtimeservice clientRealtimeservice)
        {
            _auditService = auditService;
            _bgsWebsiteRepository = bgsWebsiteRepository;
            _clientRealtimeservice = clientRealtimeservice;
        }
        public ResultObject<List<BGSWebsiteInfo>> GetAll()
        {
            ResultObject<List<BGSWebsiteInfo>> result = new ResultObject<List<BGSWebsiteInfo>>();

            List<BGSWebsiteInfo> datas = _bgsWebsiteRepository.GetAllBgsWebsiteInfo();
            result.Data = datas;

            return result;
        }
        public ResultObject<List<BGSWebsiteInfo>> GetAllBgsWebsiteInfo()
        {
            ResultObject<List<BGSWebsiteInfo>> result = new ResultObject<List<BGSWebsiteInfo>>();
            List<BGSWebsiteInfo> bgsWebsiteInfo = _bgsWebsiteRepository.GetAllBgsWebsiteInfo();
            if (bgsWebsiteInfo != null || bgsWebsiteInfo.Any())
            {
                result.Data = bgsWebsiteInfo;
            }
            else
            {
                string message = $"Empty Website";
                result.AddError(message);
            }

            return result;
        }
        public ResultObject<BGSWebsiteInfo> GetBgsWebsiteInfo(Guid id)
        {
            ResultObject<BGSWebsiteInfo> result = new ResultObject<BGSWebsiteInfo>();

            BGSWebsiteInfo bgsWebsiteInfo = _bgsWebsiteRepository.GetBgsWebsiteInfo(id);
            if (bgsWebsiteInfo != null)
            {
                //result.ResetState();
            }
            else
            {
                string message = "Id does not Exist";
                result.AddMessage(message);

            }
            result.Data = bgsWebsiteInfo;
            return result;
        }

        public ResultObject<Guid> AddBgsWebsiteInfo(BGSWebsiteInfo website, string username)
        {
            ResultObject<Guid> result = new ResultObject<Guid>();
            if (ActiveWebsiteStatus.Equals(website.SiteStatus))
            {
                BGSWebsiteInfo activeWebsite = _bgsWebsiteRepository.GetAllBgsWebsiteInfo().FirstOrDefault(x => ActiveWebsiteStatus == (x.SiteStatus));
                if (activeWebsite != null && (website.Id == Guid.Empty || website.Id != activeWebsite.Id))
                {
                    activeWebsite.ChangeSiteStatus(MxSObservatoryConstant.StandbyWebsiteStatus);
                    _bgsWebsiteRepository.AddBgsWebsiteInfo(activeWebsite);
                }
            }
            _bgsWebsiteRepository.AddBgsWebsiteInfo(website);
            _auditService.LogAuditData(website);
            result.Data = website.Id;
            _clientRealtimeservice.BroadcastAdminUpdate(website.Id, MxSUpdateType.BgsWebsiteInfo, MxSUpdateActionType.Save);
            return result;
        }
        public ResultObject DeleteWebsiteInfo(Guid id)
        {
            ResultObject result = new ResultObject();

            bool resultObject = _bgsWebsiteRepository.DeleteWebsiteInfo(id);
            if (resultObject)
            {
                result.Success = true;
            }
            else
            {
                string message = $"Website not found {id}";
                result.AddError(message);
                result.Success = false;
            }
            _clientRealtimeservice.BroadcastAdminUpdate(id, MxSUpdateType.BgsWebsiteInfo, MxSUpdateActionType.Delete);
            return result;
        }
    }
}
