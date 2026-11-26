using Microsoft.Web.WebView2.Core;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Navigation;

namespace Sperry.MxS.WellTransfer.App.Authentication
{
    /// <summary>
    /// Interaction logic for Authentication.xaml
    /// </summary>
    public partial class Authentication : Window, IDisposable
    {
        private readonly Uri _loginUrl;
        private readonly Uri _loggedInUrl;
        private IEnumerable<KeyValuePair<string, string>> _cookies;

        public Authentication(string loginUrl, string loggedInUrl)
        {
            _loginUrl = new Uri(loginUrl);
            _loggedInUrl = new Uri(loggedInUrl);
            InitializeComponent();
            Init();
        }

        public async void Init()
        {
            var AppName = System.AppDomain.CurrentDomain.FriendlyName;
            var webViewPath = Path.Combine(Path.GetTempPath(), AppName);
            CoreWebView2Environment objCoreWebView2Environment = await CoreWebView2Environment.CreateAsync(null, webViewPath, null);
            await Browser.EnsureCoreWebView2Async(objCoreWebView2Environment);
        }
        private void Browser_OnNavigated(object sender, Microsoft.Web.WebView2.Core.CoreWebView2NavigationCompletedEventArgs e)
        {
            //if (Browser.Source.ToString() == "about:blank")
            //{
            //    Browser.CoreWebView2.Navigate(_loginUrl.ToString());
            //}
            //else 
            if (e.IsSuccess && string.Equals(Browser.Source.ToString(), _loggedInUrl.ToString(), StringComparison.OrdinalIgnoreCase))
            {
                //var mc = Browser.CoreWebView2.CallDevToolsProtocolMethodAsync("Network.getCookies", "");
                //mc.Wait(5000);
                //var tcookies = Browser.CoreWebView2.CookieManager.GetCookiesAsync("");
                //tcookies.Wait(5000);
                //if (tcookies.IsCompleted)
                //    _cookies = tcookies.Result.Select(c => new KeyValuePair<string, string>(c.Name, c.Value)).ToList();
                //else
                //    _cookies = Enumerable.Empty<KeyValuePair<string, string>>();
            }
        }

        private void Authentication_OnLoaded(object sender, RoutedEventArgs e)
        {
            if (_loginUrl.IsAbsoluteUri)
            {
                //Browser.CoreWebView2.Navigate(_loginUrl.ToString());
                Browser.Source = _loginUrl;
                //Browser.Source = new Uri("about:blank");
            }
        }

        public IEnumerable<KeyValuePair<string, string>> GetCookies()
        {
            return _cookies;
        }

        public void Dispose()
        {
            this.Loaded -= Authentication_OnLoaded;
            this.Browser.NavigationCompleted -= Browser_OnNavigated;
            Browser = null;
        }

        private void Browser_CoreWebView2InitializationCompleted(object sender, Microsoft.Web.WebView2.Core.CoreWebView2InitializationCompletedEventArgs e)
        {
            //Browser.CoreWebView2.Navigate(_loginUrl.ToString());
            Browser.CoreWebView2.WebResourceResponseReceived += CoreWebView2_WebResourceResponseReceived;
        }

        private void CoreWebView2_WebResourceResponseReceived(object sender, Microsoft.Web.WebView2.Core.CoreWebView2WebResourceResponseReceivedEventArgs e)
        {
            if (string.Equals(Browser.Source.ToString(), _loggedInUrl.ToString(), StringComparison.OrdinalIgnoreCase))
            {
                var cookies = e.Request.Headers.GetHeader("Cookie").Split(';').Select(s =>
                {
                    var c = s.Split('=');
                    return new KeyValuePair<string, string>(c[0].Trim(), c[1].Trim());
                });

                _cookies = cookies.ToArray();
                this.DialogResult = true;
            }
        }
    }
}
