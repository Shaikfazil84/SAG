using System;
using System.IO;
using System.Linq;
using System.Text;
using System.Net.Http;
using Newtonsoft.Json;
using System.Reflection;
using Newtonsoft.Json.Linq;
using System.Net.Http.Headers;
using System.Collections.Generic;
using MaxSurvey.ThirdPartyIFS.Models;
using MaxSurvey.ThirdPartyIFS.Services;
using System.ComponentModel.Composition;
using System.Net;
using System.Threading.Tasks;
using MaxSurvey.ThirdPartyIFS.Constants;
using MaxSurvey.ThirdPartyIFS.Interfaces;

namespace MaxSurvey.ThirdPartyIFS
{
    [Export(typeof(IMaxSurveyIfsService)), PartCreationPolicy(CreationPolicy.NonShared)]
    public sealed class MaxSurveyIfsServices : IMaxSurveyIfsService
    {
        #region MemberVariables

        private object _lock = new object();
        private dynamic _mxsServerInformation;
        private ServerConnectionParameters _connectionParameters;
        private MxSConnectionCredentials _mxSConnectionCredentials;
        private TokenInformation _tokenInfo = new TokenInformation();
        public delegate void NotificationHandlerDelegate(Guid wellId);
        private NotificationHandlerDelegate _notificationHandlerDelegate;
        private MxARealtimeService _realtimeService = new MxARealtimeService();
        private const string _connectionErrorMessage = "Connection is not established. Please call Initialize method before requesting for data";
        private const string _wellIdMissingErrorMessage = "WellId cannot be empty or null. Please fix the parameters and try again";
        private const string _runIdMissingErrorMessage = "RunId cannot be empty or null. Please fix the parameters and try again";

        #endregion MemberVariables

        #region Constructor

        [ImportingConstructor]
        public MaxSurveyIfsServices()
        {
            UpdateServerInformation();
        }

        #endregion Constructor

        #region PublicMethods

        #region ServerMethods

        public async Task<ResultObject<List<ThirdPartyWell>>> GetWellList()
        {
            try
            {
                if (IsConnected())
                {
                    return await PostToServer<List<ThirdPartyWell>>(IfsApiEndPointConstants.GetThirdPartyAllWellsForUser);
                }
                else
                {
                    return UpdateErrorMessage(_connectionErrorMessage, new ResultObject<List<ThirdPartyWell>>());
                }
            }
            catch (Exception ex)
            {
                return UpdateErrorMessage(ex.Message + "\n" + ex.StackTrace, new ResultObject<List<ThirdPartyWell>>());
            }
        }

        public async Task<ResultObject<ThirdPartyWell>> GetWell(Guid wellId)
        {
            try
            {
                if (IsConnected())
                {
                    return await PostToServer<ThirdPartyWell>(IfsApiEndPointConstants.GetThirdPartyWellForUser.Replace("{wellId}", wellId.ToString()));
                }
                else
                {
                    return UpdateErrorMessage(_connectionErrorMessage, new ResultObject<ThirdPartyWell>());
                }
            }
            catch (Exception ex)
            {
                return UpdateErrorMessage(ex.Message + "\n" + ex.StackTrace, new ResultObject<ThirdPartyWell>());
            }
        }

        public async Task<ResultObject<ThirdPartyIfsResult>> GetIfsResult(Guid wellId, Guid? runId = null)
        {
            try
            {
                if (wellId == null || wellId == Guid.Empty)
                {
                    return UpdateErrorMessage(_wellIdMissingErrorMessage, new ResultObject<ThirdPartyIfsResult>());
                }

                if (IsConnected())
                {
                    string methodName = IfsApiEndPointConstants.GetThirdPartyIfsResultForUser.Replace("{wellId}", wellId.ToString());
                    if (runId.HasValue && runId.Value != Guid.Empty)
                    {
                        methodName += $"?runId={runId.Value}";
                    }
                    return await PostToServer<ThirdPartyIfsResult>(methodName);
                }
                else
                {
                    return UpdateErrorMessage(_connectionErrorMessage, new ResultObject<ThirdPartyIfsResult>());
                }
            }
            catch (Exception ex)
            {
                return UpdateErrorMessage(ex.Message + "\n" + ex.StackTrace, new ResultObject<ThirdPartyIfsResult>());
            }
        }

        public async Task<ResultObject<ImportSurveyResult>> ParseIfsExcelData(Guid wellId, string fileFullPath, Guid? sessionId = null)
        {
            try
            {
                if (wellId == null || wellId == Guid.Empty)
                {
                    return UpdateErrorMessage(_wellIdMissingErrorMessage, new ResultObject<ImportSurveyResult>());
                }

                if (IsConnected())
                {
                    string methodName = IfsApiEndPointConstants.ParseIfsSurveysFromExcel.Replace("{wellId}", wellId.ToString());
                    if (sessionId.HasValue && sessionId.Value != Guid.Empty)
                    {
                        methodName += $"?sessionId={sessionId.Value}";
                    }
                    return await PostFileToServer(methodName, fileFullPath);
                }
                else
                {
                    return UpdateErrorMessage(_connectionErrorMessage, new ResultObject<ImportSurveyResult>());
                }
            }
            catch (Exception ex)
            {
                return UpdateErrorMessage(ex.Message + "\n" + ex.StackTrace, new ResultObject<ImportSurveyResult>());
            }
        }

        public async Task<ResultObject> SubmitIfsSurveys(Guid wellId, Guid runId, ImportSurveyResult importSurveyResult)
        {
            try
            {
                if (wellId == null || wellId == Guid.Empty)
                {
                    return UpdateErrorMessage(_wellIdMissingErrorMessage, new ResultObject());
                }

                if (runId == null || runId == Guid.Empty)
                {
                    return UpdateErrorMessage(_runIdMissingErrorMessage, new ResultObject());
                }

                if (IsConnected())
                {
                    IfsSubmitSurveysRequest submitRequest = new IfsSubmitSurveysRequest
                    {
                        WellId = wellId,
                        RunId = runId,
                        ImportGridData = ToIfsImportGridData(importSurveyResult?.ImportGridData)
                    };

                    StringContent requestContent = new StringContent(JsonConvert.SerializeObject(submitRequest), Encoding.UTF8, "application/json");
                    return await PostToServer(IfsApiEndPointConstants.SubmitIfsSurveys, requestContent);
                }
                else
                {
                    return UpdateErrorMessage(_connectionErrorMessage, new ResultObject());
                }
            }
            catch (Exception ex)
            {
                return UpdateErrorMessage(ex.Message + "\n" + ex.StackTrace, new ResultObject());
            }
        }

        /// <summary>Converts the parsed preview grid into the flat grid shape SubmitIfsSurveys expects.</summary>
        private IfsImportGridData ToIfsImportGridData(SurveyGrid importGridData)
        {
            IfsImportGridData grid = new IfsImportGridData
            {
                Columns = importGridData?.Columns ?? new List<string>()
            };

            if (importGridData?.Rows != null)
            {
                foreach (SurveyRow row in importGridData.Rows)
                {
                    grid.Rows.Add(new IfsImportRow
                    {
                        Values = row.Values.Select(v => new IfsImportCell { Value = v.Value, State = (int)v.State }).ToList()
                    });
                }
            }

            return grid;
        }

        #endregion ServerMethods

        #region SinalRMethods

        public bool IsConnected()
        {
            lock (_lock)
            {
                return (_realtimeService != null && _realtimeService.IsConnected() && !string.IsNullOrEmpty(_tokenInfo.access_token));
            }
        }

        public async Task<bool> Initialize(MxSConnectionCredentials mxSConnectionCredentials, NotificationHandlerDelegate notificationHandler = null)
        {
            if (mxSConnectionCredentials != null)
            {
                if (notificationHandler != null)
                {
                    try
                    {
                        _mxSConnectionCredentials = mxSConnectionCredentials;
                        _notificationHandlerDelegate = notificationHandler;
                        _connectionParameters = new ServerConnectionParameters(_mxsServerInformation[mxSConnectionCredentials.EnvironmentVariable.ToString()]);
                        return await InitializeHubConnection();
                    }
                    catch (Exception ex)
                    {
                        throw new Exception($"Failed to establish signalr connection. \n {ex.Message}");
                    }
                }
                else
                {
                    throw new NullReferenceException("Notification delegate cannot be NULL. Please fix the parameters and try again.");
                }
            }
            else
            {
                throw new NullReferenceException("MxSConnectionCredentials cannot be NULL. Please fix the parameters and try again.");
            }
        }

        #endregion SinalRMethods

        #endregion PublicMethods

        #region SupportMethods

        #region ServerMethods

        private void UpdateServerInformation()
        {
            Assembly assembly = Assembly.GetExecutingAssembly();
            string resourceName = assembly.GetManifestResourceNames().Single(str => str.EndsWith("MxSServerInformation.json"));
            using (Stream stream = assembly.GetManifestResourceStream(resourceName))
            {
                using (StreamReader reader = new StreamReader(stream))
                {
                    _mxsServerInformation = JsonConvert.DeserializeObject(reader.ReadToEnd());
                }
            }
        }

        private async Task<HttpClient> GetHttpClient(string methodName)
        {
            TemporaryRedirectHandler handler = new TemporaryRedirectHandler()
            {
                InnerHandler = new HttpClientHandler()
                {
                    AllowAutoRedirect = false
                }
            };
            HttpClient httpClient = new HttpClient(handler);

            if (DateTime.UtcNow >= _tokenInfo.ExpirationAt)
            {
                await SetTokenInformation();
            }

            httpClient.BaseAddress = new Uri(_connectionParameters.BaseUri + methodName, UriKind.Absolute);
            httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", _tokenInfo.access_token);
            httpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

            return httpClient;
        }

        private async Task SetTokenInformation()
        {
            using (HttpClient httpClient = new HttpClient())
            {
                var collection = new List<KeyValuePair<string, string>>
                {
                    new KeyValuePair<string, string>("scope", _mxSConnectionCredentials.Scope),
                    new KeyValuePair<string, string>("grant_type", "client_credentials"),
                    new KeyValuePair<string, string>("client_id", _mxSConnectionCredentials.ClientId),
                    new KeyValuePair<string, string>("client_secret", _mxSConnectionCredentials.ClientSecret)
                };

                HttpRequestMessage req = new HttpRequestMessage(HttpMethod.Post, $"{_connectionParameters.TokenIssuer}/v1/token") { Content = new FormUrlEncodedContent(collection) };

                HttpResponseMessage response = await httpClient.SendAsync(req);

                JToken jt = JObject.Parse(await response.Content.ReadAsStringAsync());

                if (!response.IsSuccessStatusCode)
                {
                    throw new HttpRequestException("Error: " + (string)jt.FirstOrDefault(t => t.Path.Equals("error")) + ", Error Description: " + (string)jt.FirstOrDefault(t => t.Path.Equals("error_description")));
                }

                _tokenInfo = jt.ToObject<TokenInformation>();
                _tokenInfo.ExpirationAt = DateTime.UtcNow.AddSeconds(Convert.ToInt32(_tokenInfo.expires_in) * 0.83);
            }
        }

        private async Task<ResultObject> PostToServer(string methodName, StringContent requestContent)
        {

            ResultObject maxSurveyAPIResult = new ResultObject();

            try
            {
                using (HttpClient httpClient = await GetHttpClient(methodName))
                {
                    HttpResponseMessage responseMessage = new HttpResponseMessage();

                    if (requestContent == null)
                    {
                        responseMessage = await httpClient.GetAsync(httpClient.BaseAddress);
                    }
                    else
                    {
                        responseMessage = await httpClient.PostAsync(httpClient.BaseAddress, requestContent);
                    }

                    if (responseMessage.IsSuccessStatusCode)
                    {
                        maxSurveyAPIResult = JsonConvert.DeserializeObject<ResultObject>(await responseMessage.Content.ReadAsStringAsync());
                    }
                    else
                    {
                        return UpdateErrorMessage(responseMessage.ReasonPhrase, maxSurveyAPIResult);
                    }

                }
            }
            catch (Exception ex)
            {
                return UpdateErrorMessage(ex.Message, new ResultObject());
            }

            return maxSurveyAPIResult;
        }

        private async Task<ResultObject<T>> PostToServer<T>(string methodName)
        {

            ResultObject<T> maxSurveyAPIResult = new ResultObject<T>();

            try
            {
                using (HttpClient httpClient = await GetHttpClient(methodName))
                {
                    HttpResponseMessage responseMessage = await httpClient.GetAsync(httpClient.BaseAddress);
                    string content = await responseMessage.Content.ReadAsStringAsync();

                    if (responseMessage.IsSuccessStatusCode || (responseMessage.StatusCode == HttpStatusCode.BadRequest && !string.IsNullOrWhiteSpace(content)))
                    {
                        maxSurveyAPIResult = JsonConvert.DeserializeObject<ResultObject<T>>(content);
                    }
                    else
                    {
                        return UpdateErrorMessage<T>(responseMessage.ReasonPhrase, maxSurveyAPIResult);
                    }
                }
            }
            catch (Exception ex)
            {
                return UpdateErrorMessage<T>(ex.Message, new ResultObject<T>());
            }

            return maxSurveyAPIResult;

        }

        private async Task<ResultObject<ImportSurveyResult>> PostFileToServer(string methodName, string fileFullPath)
        {

            ResultObject<ImportSurveyResult> maxSurveyAPIResult = new ResultObject<ImportSurveyResult>();

            try
            {
                using (HttpClient httpClient = await GetHttpClient(methodName))
                {
                    MultipartFormDataContent documentContent = new MultipartFormDataContent();

                    documentContent.Add(new StringContent(Path.GetFileName(fileFullPath)), "fileName");
                    documentContent.Add(new ByteArrayContent(File.ReadAllBytes(fileFullPath)), Path.GetExtension(fileFullPath), Path.GetFileName(fileFullPath));

                    HttpResponseMessage responseMessage = new HttpResponseMessage();

                    responseMessage = await httpClient.PostAsync(httpClient.BaseAddress, documentContent);

                    if (responseMessage.IsSuccessStatusCode)
                    {
                        maxSurveyAPIResult = JsonConvert.DeserializeObject<ResultObject<ImportSurveyResult>>(await responseMessage.Content.ReadAsStringAsync());
                    }
                    else
                    {
                        return UpdateErrorMessage(responseMessage.ReasonPhrase, maxSurveyAPIResult);
                    }
                }
            }
            catch (Exception ex)
            {
                return UpdateErrorMessage(ex.Message, new ResultObject<ImportSurveyResult>());
            }

            return maxSurveyAPIResult;

        }

        private ResultObject<T> UpdateErrorMessage<T>(string message, ResultObject<T> mxAAPIResult)
        {
            mxAAPIResult.AddError(message);
            return mxAAPIResult;
        }

        private ResultObject UpdateErrorMessage(string message, ResultObject mxAAPIResult)
        {
            mxAAPIResult.AddError(message);
            return mxAAPIResult;
        }

        #endregion ServerMethods

        #region SinalRMethods

        private async Task<bool> InitializeHubConnection()
        {

            ClearRealtimeService();

            await SetTokenInformation();

            await _realtimeService.Initialize(_connectionParameters, _notificationHandlerDelegate);

            if (IsConnected())
            {
                ResultObject<List<ThirdPartyWell>> thirdPartyWell = await GetWellList();
                if (thirdPartyWell.Success && thirdPartyWell.Data != null)
                {
                    _realtimeService.Pin(thirdPartyWell.Data[0].Id.ToString());
                    return true;
                }
                else
                {
                    throw new Exception(thirdPartyWell.Message);
                }
            }

            return false;
        }

        #endregion SinalRMethods

        #endregion SupportMethods

        #region Cleanup

        public void Dispose()
        {
            ClearRealtimeService();
        }

        private void ClearRealtimeService()
        {
            if (_realtimeService != null)
            {
                _realtimeService.Dispose();
                _tokenInfo = null;
            }
        }

        #endregion Cleanup
    }
}
