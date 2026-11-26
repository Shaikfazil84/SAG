using Sperry.MxS.Core.Common.Models;
using Sperry.MxS.Core.Common.Models.Configurations;
using Sperry.MxS.Core.Common.Models.Results;
using Sperry.MxS.WellTransfer.App.Authentication;
using Sperry.MxS.WellTransfer.Common.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sperry.MxS.WellTransfer.App.Interfaces
{
    public interface ICommunicationService
    {
        ResultObject<List<Well>> GetWells(ApiServerSettings settings, AuthenticationResult auth);

        ResultObject<byte[]> GetCompressedWell(ApiServerSettings settings, Guid wellId, AuthenticationResult auth);

        ResultObject<bool> SaveWell(ApiServerSettings settings, SaveWellPayload payload, AuthenticationResult auth);

    }
}
