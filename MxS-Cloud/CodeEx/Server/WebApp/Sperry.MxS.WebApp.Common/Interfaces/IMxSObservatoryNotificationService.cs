using Sperry.MxS.Core.Common.Models.Results;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sperry.MxS.WebApp.Common.Interfaces
{
    public interface IMxSObservatoryNotificationService
    {
        ResultObject BroadcastWellChange(string accessToken, Guid wellId, List<Guid> correctedSurveyIds);
    }
}
