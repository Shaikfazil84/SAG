using Sperry.MxS.Core.Common.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sperry.MxS.WebApp.Common.Interfaces
{
    public interface IServerRealtimeService
    {
        void BroadcastWellChange(Guid wellId, MxSSaveCallerEnum saveCallerEnum);

        void BroadcastWellState(Guid wellId, MxSUpdateActionType wellAction);

        void BroadcastCustomerReportGeneratedForWell(Guid wellId, bool isLoadBalancerCall = false);

        void BroadcastSaveWellFailed(Guid wellId, string errorMessage);

        void BroadcastIfsComplete(Guid wellId, Guid sessionId, Guid? runId, int mwdCount, int finalCount);

        void BroadcastIfsApprovalChanged(Guid wellId, Guid sessionId, bool isApproved);
    }
}
