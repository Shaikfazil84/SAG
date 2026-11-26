using Sperry.MxS.Core.Common.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sperry.MxS.DataProvider.Common.Interfaces
{
    public interface IMxSServerRealtimeService
    {
        void BroadcastAdminUpdate(Guid id, MxSUpdateType updateType, MxSUpdateActionType updateTypeAction, bool isLoadBalancerCall = false);
    }
}
