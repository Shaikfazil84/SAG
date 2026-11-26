using Sperry.MxS.Core.Common.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sperry.MxS.Core.Common.Interfaces.Repositories
{
    public interface IMxSBgsWebsiteRepository
    {
        BGSWebsiteInfo? GetBgsWebsiteInfo(Guid id);

        List<BGSWebsiteInfo> GetAllBgsWebsiteInfo();

        bool DeleteWebsiteInfo(Guid id);

        Guid AddBgsWebsiteInfo(BGSWebsiteInfo activeWebsite);
    }
}
