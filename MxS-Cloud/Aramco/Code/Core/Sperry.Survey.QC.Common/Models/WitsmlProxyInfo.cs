using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace Sperry.Survey.QC.Common.Models
{
    public class WitsmlProxyInfo
    {
        private string _proxyAddress = string.Empty;
        private int _proxyPort = 0;
        private string _password = string.Empty;
        private WebProxy _proxy = null;

        public WebProxy GetWebProxy() { return _proxy; }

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
