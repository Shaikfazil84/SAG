using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;

namespace Sperry.MxS.Core.Common.Requests
{
    [JsonObject(MemberSerialization = MemberSerialization.OptIn)]
    [Serializable]
    public class ExternalWebRequest
    {
        public ExternalWebRequest()
        {
            ProxyDomain = CredentialCache.DefaultNetworkCredentials.Domain;
            ProxyPassword = CredentialCache.DefaultNetworkCredentials.Password;
            ProxyUserName = CredentialCache.DefaultNetworkCredentials.UserName;
            Timeout = TimeSpan.Zero;
        }

        public ExternalWebRequest(ExternalWebRequest requestToCopy)
        {
            ProxyDomain = requestToCopy.ProxyDomain;
            ProxyPassword = requestToCopy.ProxyPassword;
            ProxyUserName = requestToCopy.ProxyUserName;
            ProxyUrl = requestToCopy.ProxyUrl;
            Url = requestToCopy.Url;
            UserName = requestToCopy.UserName;
            Password = requestToCopy.Password;
            Timeout = requestToCopy.Timeout;
        }

        [JsonProperty]
        public string Url { get; set; }

        [JsonProperty]
        public string UserName { get; set; }
        [JsonProperty]
        public string Password { get; set; }

        [JsonProperty]
        public string ProxyUserName { get; set; }
        [JsonProperty]
        
        public string ProxyPassword { get; set; }

        [JsonProperty]
        public string ProxyDomain { get; set; }

        [JsonProperty]
        public string ProxyUrl { get; set; }

        public TimeSpan Timeout { get; set; }
    }

    public class BgsExternalWebRequest : ExternalWebRequest
    {
        public string BgsWebSiteName { get; set; }
    }
}
