using Sperry.MxS.Core.Common.Interfaces.Repositories;
using Sperry.MxS.Core.Common.Interfaces;
using Sperry.MxS.Core.Common.Models.Okta;
using Sperry.MxS.Core.Common.Models.Results;
using Sperry.MxS.Core.Common.Models.Surveys;
using Sperry.MxS.ObservatoryService.Common.Interface.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Sperry.MxS.Core.Common.Models;
using Sperry.MxS.Core.Common.Enums;
using System.Diagnostics;
using Azure.Core;
using Sperry.MxS.Core.Common.Constants.Routes.DataProvider;
using Sperry.MxS.Core.Common.Interfaces.IServiceManager;
using Sperry.MxS.Core.Common.Models.Comms;
using Sperry.MxS.ObservatoryService.Common.Constants.Routes;
using DocumentFormat.OpenXml.Spreadsheet;
using Sperry.MxS.Core.Common.Helpers;
using DocumentFormat.OpenXml.Office2016.Excel;
using Microsoft.AspNetCore.Http;
using Sperry.MxS.Core.Repository;
using Newtonsoft.Json;
using Sperry.MxS.ObservatoryService.Common.Models;
using Sperry.MxS.Core.Common.Constants.Routes;

namespace Sperry.MxS.ObservatoryService.Services
{
    public class MxSWellService : IMxSWellService
    {
        private readonly IMxSWaitObservatoryCorrectedSurveyRepository _waitObservatoryCorrectedSurveyRepository;
        private readonly IMxSWebAppCommunicator _webappCommunicator;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IMxSWellRepository _wellRepository;
        private readonly IMxSAppUserService _appUserService;
        private string accessToken = string.Empty;
        private DateTime LastUpdatedTime;
        private readonly ClientCredentials _clientCredentials;

        public MxSWellService(IMxSWaitObservatoryCorrectedSurveyRepository waitObservatoryCorrectedSurveyRepository,
            IMxSWebAppCommunicator webappCommunicator, IMxSWellRepository mxSWellRepository, IMxSAppUserService appUserService,
            IHttpContextAccessor httpContextAccessor, ClientCredentials clientCredentials)
        {
            _waitObservatoryCorrectedSurveyRepository = waitObservatoryCorrectedSurveyRepository;
            _webappCommunicator = webappCommunicator;
            _httpContextAccessor = httpContextAccessor;
            _wellRepository = mxSWellRepository;
            _appUserService = appUserService;
            _clientCredentials = clientCredentials;
        }

        public ResultObject<List<WaitObservatoryCorrectedSurvey>> GetSurveysWaitingToBeProcessed()
        {
            var result = new ResultObject<List<WaitObservatoryCorrectedSurvey>>();

            var waitingSurveys = _waitObservatoryCorrectedSurveyRepository.GetAllWaitObservatoryCorrectedSurveys();
            result.Data = waitingSurveys;

            return result;
        }

        public ResultObject<Well> GetWell(Guid wellId)
        {
            ResultObject<Well> result = new ResultObject<Well>();
            TimeSpan timeDifference = DateTime.Now - LastUpdatedTime;
            if (string.IsNullOrEmpty(accessToken))
            {
                GetAccessToken();
            }
            else if (timeDifference.TotalHours >= 12)
            {
                GetAccessToken();
            }
            ResultObject<byte[]> zippedContent = _webappCommunicator.GetServerResponse<byte[]>($"{ObservatoryServiceRouteConstants.GetCompressedWell}{wellId}", accessToken);
            if (zippedContent.Data != null)
            {
                result.Data = GZipCompression.DecompressAndDeserialize<Well>(zippedContent?.Data);
            }
            if (result.Data == null)
            {
                string message = $"No Well was found with Id {wellId}";
                result.AddError(message);
            }
            return result;
        }

        public ResultObject SaveSurveysWaitingToBeProcessed(List<WaitObservatoryCorrectedSurvey> surveysWaitingToProcess)
        {
            var result = new ResultObject();
            try
            {
                foreach (var survey in surveysWaitingToProcess)
                {
                    _waitObservatoryCorrectedSurveyRepository.AddWaitObservatory(survey);
                }
            }
            catch (Exception ex)
            {
                var errorMsg = "exception in SaveSurveysWaitingToBeProcessed; saving survey waiting to be processed";
                result.AddMessageWithException(errorMsg, ex);
            }
            return result;
        }

        public ResultObject UpdateSurveysWaitingToBeProcessed(List<WaitObservatoryCorrectedSurvey> surveysWaitingToProcess)
        {
            var result = new ResultObject();
            try
            {
                foreach (var survey in surveysWaitingToProcess)
                {
                    _waitObservatoryCorrectedSurveyRepository.UpdateWaitObservatory(survey);
                }
            }
            catch (Exception ex)
            {
                var errorMsg = "exception in SaveSurveysWaitingToBeProcessed; saving survey waiting to be processed";
                result.AddMessageWithException(errorMsg, ex);
            }
            return result;
        }

        public ResultObject SaveSurveysWaitingToBeDeleted(List<WaitObservatoryCorrectedSurvey> surveysWaitingToProcess)
        {
            var result = new ResultObject();
            try
            {
                _waitObservatoryCorrectedSurveyRepository.DeleteWaitObservatory(surveysWaitingToProcess);
            }
            catch (Exception ex)
            {
                var errorMsg = "exception in SaveSurveysWaitingToBeProcessed to be deleted;";
                result.AddMessageWithException(errorMsg, ex);
            }
            return result;
        }

        public ResultObject<bool> SaveWell(Well well, MxSSaveCallerEnum saveCallerEnum = MxSSaveCallerEnum.Client)
        {
            ResultObject<bool> result = new ResultObject<bool>();
            if (well != null)
            {
                //byte[] data = GZipCompression.SerializeAndCompress(well);
                //var content = new MultipartFormDataContent();
                //content.Add(new ByteArrayContent(data), $"{well.Id}", $"{saveCallerEnum}|{well.InsiteWellId}|{well.LockedBy}");
                TimeSpan timeDifference = DateTime.UtcNow - LastUpdatedTime;
                if (string.IsNullOrEmpty(accessToken))
                {
                    GetAccessToken();
                }
                else if (timeDifference.TotalMinutes >= 25)
                {
                    GetAccessToken();
                }
                //SaveWellPayload saveWellPayload = new SaveWellPayload
                //{
                //    CompressedWell = GZipCompression.SerializeAndCompress(well),
                //    InsiteWellId = well.InsiteWellId,
                //    LockedBy = well.LockedBy,
                //    MergeRequired = false,
                //    SaveFrom = saveCallerEnum.ToString(),
                //    WellId = well.Id
                //};


                //result = _webappCommunicator.PostToServerAsync<bool>($"{ObservatoryServiceRouteConstants.SaveWellFromCompressedRequest}", saveWellPayload, accessToken).Result;

                ResultObject<byte[]> zippedContent = _webappCommunicator.GetServerResponse<byte[]>($"{ObservatoryServiceRouteConstants.GetCompressedWell}{well.Id}", accessToken);
                Well existingWell = null;
                if (zippedContent != null &&  zippedContent.Data != null)
                {
                    existingWell = GZipCompression.DecompressAndDeserialize<Well>(zippedContent?.Data);
                }
                if (existingWell != null)
                {
                    UpdateWellPayload payload = SaveWellHelper.GetUpdateWellPayload(existingWell, well, saveCallerEnum.ToString(), "MxSServer");
                    result = _webappCommunicator.PostToServerAsync<bool>($"{WellRouteConstants.UpdateWell}", payload, accessToken).Result;
                }
                else
                {
                    string message = $"No Well was found with Id {well.Id}";
                    result.AddError(message);
                }
            }
            else
            {
                string message = "Error updating the well, the well object was null";
                result.AddError(message);
            }
            return result;
        }

        private void GetAccessToken()
        {
            try
            {
                using (var client = new HttpClient())
                {
                    var request = new HttpRequestMessage(HttpMethod.Post, _clientCredentials.IssueR);
                    var clientId = _clientCredentials.ClientId;
                    var clientSecret = _clientCredentials.ClientSecret;
                    var formData = new List<KeyValuePair<string, string>>
                        {
                            new("grant_type", "client_credentials"),
                            new("client_id", clientId),
                            new("client_secret", clientSecret),
                            new("scope", "default"),
                        };
                    var content = new FormUrlEncodedContent(formData);
                    request.Content = content;
                    var response = client.SendAsync(request).Result;
                    response.EnsureSuccessStatusCode();
                    string responseBody = response.Content.ReadAsStringAsync().Result;
                    TokenResult? tokenResult = JsonConvert.DeserializeObject<TokenResult>(responseBody);
                    if (tokenResult != null)
                    {
                        accessToken = tokenResult.access_token;
                        LastUpdatedTime = DateTime.UtcNow;
                    }
                }
            }
            catch (Exception ex) { }


        }
    }
}
