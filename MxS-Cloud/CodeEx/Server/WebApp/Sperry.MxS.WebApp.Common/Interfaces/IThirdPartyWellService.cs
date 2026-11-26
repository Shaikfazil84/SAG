using Sperry.MxS.Core.Common.Models;
using Sperry.MxS.Core.Common.Models.Ifs;
using Sperry.MxS.Core.Common.Models.Results;
using Sperry.MxS.Core.Common.Models.Security;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace Sperry.MxS.WebApp.Common.Interfaces
{
    public interface IThirdPartyWellService
    {
        ResultObject<ThirdPartyWell> GetThirdPartyWell(MxSUser loggedInUser, string accessToken, Guid wellId);

        ResultObject<ThirdPartyIfsResult> GetThirdPartyIfsResult(string accessToken, Guid wellId, Guid? runId);

        ResultObject<List<ThirdPartyWell>> GetThirdPartyAllWells(string accessToken);
    }
}
