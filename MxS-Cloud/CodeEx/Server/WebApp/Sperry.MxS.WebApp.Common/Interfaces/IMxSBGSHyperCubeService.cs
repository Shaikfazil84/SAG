using Sperry.MxS.Core.Common.Models.Results;
using Sperry.MxS.Core.Common.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sperry.MxS.WebApp.Common.Interfaces
{
    public interface IMxSBGSHyperCubeService
    {
        ResultObject<BGSDataPoint> GetHyperCubePoint(string accessToken,string hyperCubeId, BGSDataPoint requestedBgsDataPoint);

        ResultObject<BGSDataPoint> GetHyperCubePoint(string accessToken,BgsHyperCubeRequestHeader bgsHyperCubeRequestHeader);

        ResultObject<List<ResultObject<BGSDataPoint>>> GetBgsDataForSurveys(string accessToken, string hyperCubeId, IEnumerable<BGSDataPoint> requestedBgsDataPoints);

        ResultObject<List<HypercubeWebsiteInfo>> GetHypercubeWebSites(string accessToken, bool showActiveOnly = false);

        ResultObject AddHypercubeWebSite(string accessToken, HypercubeWebsiteInfo hypercubeWebsite);

        ResultObject DeleteHypercubeWebSite(string accessToken, Guid hyperCubeId);
    }
}
