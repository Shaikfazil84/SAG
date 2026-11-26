using Microsoft.Extensions.Logging;
using Sperry.MxS.Core.Common.Models.CustomerReport;
using Sperry.MxS.Core.Common.Models.Results;
using Sperry.MxS.Reporting.Common.Constants.Routes.DataProvider;
using Sperry.MxS.Reporting.Common.Interfaces;
using Sperry.MxS.Reporting.Common.Interfaces.IServiceManager;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sperry.MxS.Reporting.Services
{
    public class MxSDataProviderService : IMxSDataProviderService
    {
        private readonly ILogger _logger;
        private readonly IMxSDataProviderCommunicator _dataProviderCommunicator;

        public MxSDataProviderService(ILoggerFactory loggerFactory, IMxSDataProviderCommunicator dataProviderCommunicator)
        {
            _logger = loggerFactory.CreateLogger<MxSCustomerReportService>();
            _dataProviderCommunicator = dataProviderCommunicator;
        }
        public ResultObject<CustomerImages> GetImage(Guid wellId, string imageName)
        {
            return _dataProviderCommunicator.GetServerResponse<CustomerImages>($"{DataProviderRouteConstants.GetImage}?wellId={wellId}&imageName={imageName}");
        }

        public ResultObject<CustomerReportTemplateData> GetReportTemplateData(Guid templateId)
        {
            return _dataProviderCommunicator.GetServerResponse<CustomerReportTemplateData>($"{DataProviderRouteConstants.DownloadTemplate}?templateId={templateId}");
        }
    }
}
