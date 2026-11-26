using Sperry.MxS.CoordSys.Common.Constants.Routes.DataProvider;
using Sperry.MxS.CoordSys.Common.Interfaces;
using Sperry.MxS.CoordSys.Common.Interfaces.IServiceManager;
using Sperry.MxS.CoordSys.Common.Models;
using Sperry.MxS.CoordSys.Common.Models.Results;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sperry.MxS.CoordSys.Service
{
    public class MxSWellService : IMxSWellService
    {
        private readonly IMxSDataProviderCommunicator _dataProviderCommunicator;
        public MxSWellService(IMxSDataProviderCommunicator dataProviderCommunicator)
        {
            _dataProviderCommunicator = dataProviderCommunicator;
        }
        public ResultObject<byte[]> GetWell(string accessToken, Guid id)
        {
            return _dataProviderCommunicator.GetServerResponseWell<byte[]>($"{DataProviderRouteConstants.GetWell}?wellId={id}", accessToken);
        }
    }
}
