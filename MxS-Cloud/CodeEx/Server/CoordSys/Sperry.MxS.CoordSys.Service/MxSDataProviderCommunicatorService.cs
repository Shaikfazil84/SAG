using Microsoft.Extensions.Logging;
using Sperry.MxS.CoordSys.Common.Interfaces.IServiceManager;
using Sperry.MxS.CoordSys.Common.Models.Comms;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sperry.MxS.CoordSys.Service
{
    public class MxSDataProviderCommunicatorService : CommunicatorServiceBase, IMxSDataProviderCommunicator
    {
        public MxSDataProviderCommunicatorService(ILogger<CommunicatorServiceBase> logger, MxSDataProviderCommunicationInfo mxSDataProviderCommunicationInfo)
            : base(logger)
        {
            URL = mxSDataProviderCommunicationInfo.Address;
        }
        public override string URL { get; protected set; }
    }
}
