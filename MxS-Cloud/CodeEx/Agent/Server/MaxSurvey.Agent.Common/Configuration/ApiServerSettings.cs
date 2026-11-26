using MaxSurvey.Agent.Common.Constants;
using MaxSurvey.Agent.Common.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace MaxSurvey.Agent.Common.Configuration
{
    [Serializable]
    [DataContract(Namespace = "http://sperry.halliburton.com/insite/surveyanalysis", IsReference = true)]

    public class ApiServerSettings : DataModelBase
    {

        private UriBuilder _uriBuilder;

        private string _signalRUrl = string.Empty;

        public ApiServerSettings()
        {
            _uriBuilder = new UriBuilder();
            HostUrl = "localhost";
            SignalRUrl = @"https:\\localhost";
            Name = "local";
            Port = 80;
            BaseResource = $"{MaxSurveyApiEndPointConstants.ServerRoot}{MaxSurveyApiEndPointConstants.ResourceRoot}";
            BgsBaseResource = $"/BgsServer{MaxSurveyApiEndPointConstants.ResourceRoot}";
            Username = string.Empty;
            Password = string.Empty;
            BgsUserName = "";
            BgsPassword = "";
            BgsObservatoryUrl = "";
            ProxyUrl = "";
            LoginUrl = $"{MaxSurveyApiEndPointConstants.ServerRoot}{"/WinLogin?Source=Internal"}";
            LoggedInUrl = $"{MaxSurveyApiEndPointConstants.ServerRoot}{"/Internal"}";
            LogoutUrl = $"{MaxSurveyApiEndPointConstants.ServerRoot}{"/Logout"}";
        }
        public ApiServerSettings(ApiServerSettings apiServerSettings)
        {
            _uriBuilder = apiServerSettings._uriBuilder;
            HostUrl = apiServerSettings.HostUrl;
            SignalRUrl = apiServerSettings.SignalRUrl;
            Name = apiServerSettings.Name;
            Port = apiServerSettings.Port;
            BaseResource = apiServerSettings.BaseResource;
            BgsBaseResource = apiServerSettings.BgsBaseResource;
            Username = apiServerSettings.Username;
            Password = apiServerSettings.Password;
            BgsUserName = apiServerSettings.BgsUserName;
            BgsPassword = apiServerSettings.BgsPassword;
            BgsObservatoryUrl = apiServerSettings.BgsObservatoryUrl;
            ProxyUrl = apiServerSettings.ProxyUrl;
            LoginUrl = apiServerSettings.LoginUrl;
            LoggedInUrl = apiServerSettings.LoggedInUrl;
            LogoutUrl = apiServerSettings.LogoutUrl;
        }

        [DataMember]
        public string BaseResource { get; set; }

        [DataMember]
        public string BgsBaseResource { get; set; }

        string _hostUrl = string.Empty;
        [DataMember]
        public string HostUrl
        {
            get { return _hostUrl; }
            set
            {
                _hostUrl = value;
            }
        }

        [DataMember]
        public string Name { get; set; }

        [DataMember]
        public string Password { get; set; }

        [DataMember]
        public string BgsUserName { get; set; }

        [DataMember]
        public string BgsPassword { get; set; }

        [DataMember]
        public string BgsObservatoryUrl { get; set; }

        [DataMember]
        public string ProxyUrl { get; set; }

        int _port;
        [DataMember]
        public int Port
        {
            get { return _port; }
            set
            {
                _port = value;
            }
        }

        [DataMember]
        public bool IsProductionServer { get; set; }

        [DataMember]
        public string Username { get; set; }

        [DataMember]
        public string LoginUrl { get; set; }

        [DataMember]
        public string LoggedInUrl { get; set; }

        [DataMember]
        public string LogoutUrl { get; set; }

        [DataMember]
        public string SignalRUrl
        {
            get
            {
                _signalRUrl = GetSignalRUrlString();
                return _signalRUrl;
            }
            set
            {
                try
                {
                    _signalRUrl = GetUrlString(value);
                }
                catch
                {
                    _signalRUrl = string.Empty;
                }

            }
        }


        private string GetUrlString(string value)
        {
            var signalRUriBuilder = new UriBuilder(value);
            return signalRUriBuilder.ToString();
        }

        private string GetSignalRUrlString()
        {
            var scheme = Port == 443 ? Uri.UriSchemeHttps : Uri.UriSchemeHttp;
            var signalRUriBuilder = new UriBuilder(scheme, HostUrl, Port);
            return $"{signalRUriBuilder.ToString()}{MaxSurveyApiEndPointConstants.ServerRoot}";
        }

        public Uri GetBaseUri()
        {
            _uriBuilder.Port = Port;
            _uriBuilder.Host = HostUrl;
            _uriBuilder.Scheme = Port == 443 ? Uri.UriSchemeHttps : Uri.UriSchemeHttp;
            return _uriBuilder.Uri;
        }

    }
}

