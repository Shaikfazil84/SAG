using Microsoft.Extensions.Logging;
using Sperry.MxS.Core.Common.Interfaces.Repositories;
using Sperry.MxS.Core.Common.Models;
using Sperry.MxS.Core.Common.Models.Results;
using Sperry.MxS.ObservatoryService.Common.Interface.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sperry.MxS.ObservatoryService.Services
{
    public class BGSWaypointService : IMxSBGSWaypointServerService
    {
        private readonly IMxSBgsWebsiteRepository _mxsBgsrepository;
        private readonly ILogger<BGSWaypointService> _log;
        public BGSWaypointService(ILogger<BGSWaypointService> logger , IMxSBgsWebsiteRepository mxSBgsWebsiteRepository)
        {
            _log = logger;
            _mxsBgsrepository = mxSBgsWebsiteRepository;
        }
        public ResultObject<List<BGSWebsiteInfo>> GetBgsWebsiteInfo()
        {
            var result = new ResultObject<List<BGSWebsiteInfo>>();
            try
            {
                var websiteInfos = _mxsBgsrepository.GetAllBgsWebsiteInfo();
                result.Data = websiteInfos;
            }
            catch (Exception ex)
            {
                var errorMsg = "exception getting BgsWebsiteInfo";
                result.AddMessageWithException(errorMsg, ex);
                _log.LogCritical(0, ex, errorMsg);
            }
            return result;
        }

    }
}
