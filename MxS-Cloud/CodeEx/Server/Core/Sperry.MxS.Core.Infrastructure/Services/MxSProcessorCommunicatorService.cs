using Microsoft.Extensions.Logging;
using Sperry.MxS.Core.Common.Models.Comms;
using Sperry.MxS.Core.Common.Helpers;
using Sperry.MxS.Core.Common.Interfaces.IServiceManager;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sperry.MxS.Core.Infrastructure.Services
{
    public class MxSProcessorCommunicatorService : CommunicatorServiceBase, IMxSProcessorCommunicator
    {
        public MxSProcessorCommunicatorService(ILoggerFactory loggerFactory , MxSProcessorCommunicationInfo mxsProcessorCommunicationInfo)
            : base(loggerFactory)
        {
            URL = mxsProcessorCommunicationInfo.Address;
        }

        public override string URL { get; protected set; }
    }
}
