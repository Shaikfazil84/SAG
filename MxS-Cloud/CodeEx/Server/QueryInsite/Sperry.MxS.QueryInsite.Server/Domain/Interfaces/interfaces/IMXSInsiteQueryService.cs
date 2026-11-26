using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sperry.MxS.CoordSys.Common.Interfaces
{
    public interface IMXSInsiteQueryService
    {
        IEnumerable<string> QueryADI();
    }
}
