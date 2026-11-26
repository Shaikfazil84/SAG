using Sperry.MxS.Core.Common.Models;
using Sperry.MxS.Core.Common.Models.Results;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sperry.MxS.DataProvider.Common.Interfaces
{
    public interface IMxSBgsWebsiteService
    {
        ResultObject<BGSWebsiteInfo> GetBgsWebsiteInfo(Guid id);
        
        ResultObject<List<BGSWebsiteInfo>> GetAllBgsWebsiteInfo();
        
        ResultObject DeleteWebsiteInfo(Guid id);
        
        ResultObject<Guid> AddBgsWebsiteInfo(BGSWebsiteInfo website, string username = null);
        
        ResultObject<List<BGSWebsiteInfo>> GetAll();
    }
}
