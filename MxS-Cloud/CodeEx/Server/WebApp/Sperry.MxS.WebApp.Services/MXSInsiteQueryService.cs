using Halliburton.INSITE.ClassAdi;
using Sperry.MxS.Core.Common.Interfaces;
using Sperry.MxS.Core.Common.Interfaces.IServiceManager;
using Sperry.MxS.Core.Common.Models.Admin;
using Sperry.MxS.Core.Common.Models.CoordSys;
using Sperry.MxS.Core.Common.Models.Results;
using Sperry.MxS.WebApp.Common.Interfaces;
using Sperry.MxS.WebApp.Common.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sperry.MxS.WebApp.Services
{
    public class MXSInsiteQueryService: IMXSInsiteQueryService
    {
        private readonly IMxSCoordSysCommunicator _coordSysCommunicator;
        public MXSInsiteQueryService(IMxSCoordSysCommunicator mxSCoordSysCommunicator )
        {
            _coordSysCommunicator = mxSCoordSysCommunicator;
        }
        public ResultObject<IEnumerable<string>> QueryADI()
        {
           return _coordSysCommunicator.GetServerResponse<IEnumerable<string>>($"InsiteQuery/GetWellListFromInsite");
        }

    }
}
