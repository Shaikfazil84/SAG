using Sperry.MxS.Core.Common.Constants.Routes.DataProvider;
using Sperry.MxS.Core.Common.Interfaces.IServiceManager;
using Sperry.MxS.Core.Common.Models.Results;
using Sperry.MxS.Core.Common.Models;
using Sperry.MxS.WebApp.Common.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Sperry.MxS.Core.Common.Requests;
using Sperry.MxS.Core.Common.Utilities;
using System.Text.RegularExpressions;
using Sperry.MxS.Core.Common.Helpers;
using DocumentFormat.OpenXml.Office2016.Drawing.ChartDrawing;
using Sperry.MxS.Core.Common.Constants;

namespace Sperry.MxS.WebApp.Services
{
    public class MxSBGSWaypointService : IMxSBGSWaypointService
    {
        private readonly IMxSDataProviderCommunicator _dataProviderCommunicator;
        private readonly IMxSBgsWebsiteService _bgsWebsiteService;

        public MxSBGSWaypointService(IMxSDataProviderCommunicator dataProviderServiceBase, IMxSBgsWebsiteService bgsWebsiteService)
        {
            _dataProviderCommunicator = dataProviderServiceBase;
            _bgsWebsiteService = bgsWebsiteService;
        }
        public ResultObject<List<BGSWaypoint>> GetBgsWaypoints(string accessToken, Guid bgsWaypointSummaryId)
        {
            return _dataProviderCommunicator.PostToServer<List<BGSWaypoint>>($"{DataProviderRouteConstants.GetBgsWaypoints}", bgsWaypointSummaryId, accessToken);
        }
        public ResultObject<BGSWaypointsSummary> AddBgsWaypointsSummary(string accessToken, BGSWaypointsSummary bgsWaypointsSummary)
        {
            return _dataProviderCommunicator.PostToServer<BGSWaypointsSummary>($"{DataProviderRouteConstants.AddBgsWaypointsSummary}", bgsWaypointsSummary, accessToken);
        }
        public ResultObject<List<BGSWaypointsSummary>> GetBgsWaypointsSummaries(string accessToken)
        {
            return _dataProviderCommunicator.GetServerResponse<List<BGSWaypointsSummary>>($"{DataProviderRouteConstants.GetBgsWaypointsSummaries}", accessToken);
        }

        public async Task<ResultObject<List<string>>> GetWaypointsFileNamesFromWebsite(string accessToken, Guid websiteId)
        {
            ResultObject<ExternalWebRequest> webRequest = _bgsWebsiteService.BuildIfr1WebRequest(accessToken, websiteId);
            if (!webRequest.Success || webRequest.Data == null)
            {
                ResultObject<List<string>> failure = new ResultObject<List<string>>();
                failure.AddError(webRequest.Message);
                return failure;
            }

            var response = await HTTPUtilities.GetWebpageSourceAsyncEx(webRequest.Data);
            var fileNames = WaypointParserHelper.ParseIfrFileNames(response);
            if (fileNames != null && fileNames.Count > 0)
            {
                fileNames.Sort(); 
               
                return new ResultObject<List<string>> { Data = fileNames };
            }
            return new ResultObject<List<string>>();
        }

        public async Task<ResultObject<string>> GetWaypointsFromWebsite(string accessToken, Guid websiteId, string filename)
        {
            ResultObject<ExternalWebRequest> webRequest = _bgsWebsiteService.BuildIfr1WebRequest(accessToken, websiteId);
            if (!webRequest.Success || webRequest.Data == null)
            {
                ResultObject<string> failure = new ResultObject<string>();
                failure.AddError(webRequest.Message);
                return failure;
            }

            webRequest.Data.Url = $"{webRequest.Data.Url}{filename}";
            var ifrDataBody = await HTTPUtilities.GetWebpageSourceAsync(webRequest.Data);
            if (ifrDataBody == null)
            {
                return new ResultObject<string>(); 
            }
            return new ResultObject<string> { Data = ifrDataBody };
        }

    }
}
