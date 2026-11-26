using Sperry.MxS.Core.Common.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sperry.MxS.Core.Common.Interfaces.Repositories
{
    public interface IMxSBGSHypercubeRepository
    {
        List<HypercubeWebsiteInfo> GetAllHypercubeWebSites();

        HypercubeWebsiteInfo GetHypercubeWebSite(Guid hypercubeId);

        bool AddHypercubeWebSite(HypercubeWebsiteInfo hypercubeWebsite);

        bool DeleteHypercubeWebSite(HypercubeWebsiteInfo hypercubeWebsite);


    }

}
