using Sperry.MxS.Core.Common.Constants;
using Sperry.MxS.Core.Common.Models.Results;
using Sperry.MxS.Core.Common.Models;
using Sperry.MxS.ObservatoryService.Common.Interface.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Sperry.MxS.Core.Common.Interfaces.Repositories;
using Microsoft.Extensions.Logging;

namespace Sperry.MxS.ObservatoryService.Services
{
    public class BgsWebsiteService : IMxSBgsWebsiteService
    {
        private const string ActiveWebsiteStatus = ObservatoryConstant.ActiveWebsiteStatus;
        private readonly IMxSBgsWebsiteRepository _mxsBgsrepository;
        private readonly ILogger<BGSWaypointService> _log;
        public BgsWebsiteService(ILogger<BGSWaypointService> logger , IMxSBgsWebsiteRepository mxSBgsWebsiteRepository)
        {
            _log = logger;
            _mxsBgsrepository = mxSBgsWebsiteRepository;
        }
        public ResultObject<bool> SwitchBgsWebsite()
        {
            var bgsWebSites = _mxsBgsrepository.GetAllBgsWebsiteInfo();
            var totalCount = bgsWebSites.Count();

            var activeWebsite = bgsWebSites.Where(x => x.SiteStatus == ActiveWebsiteStatus).FirstOrDefault();
            var indexOfActiveWebsite = bgsWebSites.IndexOf(activeWebsite) + 1;

            ResultObject<bool> result = null;
            BGSWebsiteInfo nextActiveWebsite = null;

            try
            {
                if (totalCount > 1) //only 1 item exist,  (Or) No Data in Table
                {
                    nextActiveWebsite = (totalCount == indexOfActiveWebsite) ?
                        nextActiveWebsite = bgsWebSites.First()
                        : bgsWebSites[indexOfActiveWebsite];

                    activeWebsite.ChangeSiteStatus(ObservatoryConstant.StandbyWebsiteStatus);
                    nextActiveWebsite.ChangeSiteStatus(ActiveWebsiteStatus);

                    _mxsBgsrepository.AddBgsWebsiteInfo(activeWebsite);
                    _mxsBgsrepository.AddBgsWebsiteInfo(nextActiveWebsite);

                    _log.LogInformation(0, $"***** Switching bgs web site from {activeWebsite.Websiteurl} To-> {nextActiveWebsite.Websiteurl}");
                }
                result = new ResultObject<bool>() { Success = true, };
            }
            catch (Exception ex)
            {
                var errorMsg = "Error on Switching the BgsWebsite";
                result.AddMessageWithException(errorMsg, ex);
                _log.LogCritical(0, ex, errorMsg);
            }
            return result;
        }
    }
}
