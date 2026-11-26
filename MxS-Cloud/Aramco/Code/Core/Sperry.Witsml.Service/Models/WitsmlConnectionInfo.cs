using Sperry.Witsml.Service.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace Sperry.Witsml.Service.Models
{
    public class WitsmlConnectionInfo
    {
        private string _proxyAddress = string.Empty;
        private int _proxyPort = 0;
        private WebProxy _proxy = null;
        
        public WitsmlConnectionInfo() { }
        
        public Guid Id { get; set; }
        
        public string URL { get; set; } = "";
        
        public string Username { get; set; } = "";
        
        public string Password { get; set; } = "";
        
        public int Timeout { get; set; } = 60000;
        
        public string ProxyAddress
        {
            get { return _proxyAddress; }
            set
            {
                _proxyAddress = value;
                UpdateProxy();
            }
        }
        
        public int ProxyPort
        {
            get { return _proxyPort; }
            set
            {
                _proxyPort = value;
                UpdateProxy();
            }
        }
        
        public string ProxyUserName { get; set; }
        
        public string ProxyPassword { get; set; }
        
        public WMLSVersionEnum? Version { get; set; } = WMLSVersionEnum.WITSML141;
        
        public WebProxy GetWebProxy() { return _proxy; }
        
        public bool AcceptInvalidCertificate { get; set; } = false;
        
        public bool IsAuthenticationBasic { get; set; }
        
        public bool PreAuthenticate { get; set; }
        
        public string JsonWebToken { get; set; }

        public EtpSubProtocolsEnum SubProtocol { get; set; }
        
        public string ApplicationName { get; set; }
        
        public string ApplicationVersion { get; set; }
        
        public WebSocketTypeEnum EtpWebSocket { get; set; }

        private void UpdateProxy()
        {
            if (!string.IsNullOrEmpty(_proxyAddress) && ProxyPort > 0)
            {
                _proxy = new WebProxy(_proxyAddress, ProxyPort);
                _proxy.UseDefaultCredentials = true;
            }
            else
            {
                _proxy = new WebProxy();
            }
        }
    }
}
