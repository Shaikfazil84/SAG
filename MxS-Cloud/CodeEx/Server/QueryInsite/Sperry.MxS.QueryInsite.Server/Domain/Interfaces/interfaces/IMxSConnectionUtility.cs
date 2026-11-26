using Sperry.MxS.CoordSys.Common.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sperry.MxS.CoordSys.Common.Interfaces
{
    public interface IMxSConnectionUtility
    {
         string Verify(BGSWebsiteInfo info);
    }
}
