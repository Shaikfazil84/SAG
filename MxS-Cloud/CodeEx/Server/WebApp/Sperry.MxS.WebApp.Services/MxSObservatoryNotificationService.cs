using Sperry.MxS.Core.Common.Enums;
using Sperry.MxS.Core.Common.Helpers;
using Sperry.MxS.Core.Common.Interfaces.IServiceManager;
using Sperry.MxS.Core.Common.Models.Results;
using Sperry.MxS.Core.Common.Models.Surveys;
using Sperry.MxS.Core.Common.Models;
using Sperry.MxS.Core.Common.Requests;
using Sperry.MxS.WebApp.Common.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Sperry.MxS.Core.Common.Constants.Routes.DataProvider;
using Sperry.MxS.Core.Common.Models.Odisseus;

namespace Sperry.MxS.WebApp.Services
{
    public class MxSObservatoryNotificationService : IMxSObservatoryNotificationService
    {
        private readonly IMxSDataProviderCommunicator _dataProviderCommunicator;
        
        public MxSObservatoryNotificationService(IMxSDataProviderCommunicator mxSDataProviderServiceBase)
        {
            _dataProviderCommunicator = mxSDataProviderServiceBase;
        }
      
        public ResultObject BroadcastWellChange(string accessToken, Guid wellId, List<Guid> correctedSurveyIds)
        {
            return _dataProviderCommunicator.PostToServer<bool>($"{DataProviderRouteConstants.BroadcastWellChangeinfo}?wellId={wellId}", correctedSurveyIds, accessToken);
        }
    }
}
