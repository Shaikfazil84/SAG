using Microsoft.Extensions.Logging;
using Sperry.MxS.Core.Common.Interfaces.IServiceManager;
using Sperry.MxS.Core.Common.Models.Comms;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sperry.MxS.Core.Infrastructure.Services
{
    public class MxSCoordSysCommunicatorService : CommunicatorServiceBase, IMxSCoordSysCommunicator
    {
        public MxSCoordSysCommunicatorService(ILoggerFactory loggerFactory, MxSCoordSysCommunicationInfo mxSReportingCommunicationInfo)
           : base(loggerFactory)
        {
            URL = mxSReportingCommunicationInfo.Address;
        }

        public override string URL { get; protected set; }
    }
}
