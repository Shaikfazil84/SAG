using Sperry.MxS.Core.Common.Models.Results;
using Sperry.MxS.Core.Common.Models.Security;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sperry.MxS.ObservatoryService.Common.Interface.Services
{
    public interface IMxSAppUserService
    {
        ResultObject<List<AppUser>> GetAppUsersMappedToWell(Guid wellId);
    }
}
