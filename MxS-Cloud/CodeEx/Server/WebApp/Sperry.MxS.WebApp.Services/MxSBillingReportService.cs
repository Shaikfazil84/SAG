using Sperry.MxS.Core.Common.Constants.Routes.DataProvider;
using Sperry.MxS.Core.Common.Interfaces.IServiceManager;
using Sperry.MxS.Core.Common.Models.Results;
using Sperry.MxS.Core.Common.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Sperry.MxS.WebApp.Common.Interfaces;

namespace Sperry.MxS.WebApp.Services
{
    public class MxSBillingReportService : IMxSBillingReportService
    {
        private readonly IMxSDataProviderCommunicator _dataProviderCommunicator;

        public MxSBillingReportService(IMxSDataProviderCommunicator dataProviderServiceBase)
        {
            _dataProviderCommunicator = dataProviderServiceBase;
        }
        public ResultObject<IEnumerable<BillingReport>> GenernateBillingReport(string accessToken, BillingReportRequest billingReport)
        {
            return _dataProviderCommunicator.PostToServer<IEnumerable<BillingReport>>($"{DataProviderRouteConstants.GenernateBillingReport}", billingReport, accessToken);
        }
    }
}
