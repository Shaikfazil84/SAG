using Sperry.MxS.CoordSys.Common.Models.Results;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sperry.MxS.CoordSys.Common.Interfaces
{
    public interface IMxSWellService
    {
        ResultObject<byte[]> GetWell(string accessToken,Guid id);
    }
}
