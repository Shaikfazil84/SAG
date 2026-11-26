using Energistics.DataAccess;
using Energistics.Etp;
using Energistics.Etp.Common;
using Energistics.Etp.Common.Datatypes;
using Sperry.Witsml.Service.Models.ETP;
using System;
using System.Collections.Generic;
using System.Net;

namespace Sperry.Witsml.Service
{
    /// <summary>
    ///  Defines methods that can be used to configure Witsml store connections.
    /// </summary>
    public class EtpConnection : AbstractWebServiceConnection
    {
        #region Constructor
        public EtpConnection(string url) : base(url)
        {
            IsAuthenticationBasic = true;
        }
        #endregion

        #region Public Properties
        
        public string SubProtocol { get; set; }

        public string ApplicationName { get; set; }

        public string ApplicationVersion { get; set; }

        public bool IsAuthenticationBasic { get; set; }

        public string JsonWebToken { get; set; }

        public WebSocketType Socket { get; set; }

        public string Password { get; set; }

        public bool AcceptInvalidCertificate { get; set; }
        
        #endregion

        #region Public Method
        /// <summary>
        /// Creates a Json client for the current connection uri.
        /// </summary>
        /// <returns>An <see cref="JsonClient"/> instance.</returns>
        public JsonClient CreateJsonClient(string username, string password, IWebProxy proxy)
        {
            return IsAuthenticationBasic
                ? new JsonClient(username, password, proxy)
                : new JsonClient(JsonWebToken, proxy);
        }


        public IEtpClient CreateEtpClient(string sessionName = "")
        {
            LogDebugMessage("Inside CreateEtpClient Method");
            IEtpClient client = null;
            var headers = GetAuthorizationHeader(Password);
            LogDebugMessage("Headers created.");
            SetServerCertificateValidation();
            if (AcceptInvalidCertificate) { LogDebugMessage($"Accepts Invalid certificate. Security Protocol: {ServicePointManager.SecurityProtocol}"); }
            else
            {
                LogDebugMessage($"Not accepting invalid certificate. Security Protocol: {ServicePointManager.SecurityProtocol}");
            }
            LogDebugMessage("Certification Validation done.");
            try
            {
                if (!string.IsNullOrEmpty(sessionName)) { ApplicationName = sessionName; }
                LogDebugMessage($"Application Name:{ApplicationName}");
                LogDebugMessage($"Before creating client, SocketType: {Socket}, URL:{Url}, Version:{ApplicationVersion}, SubProtocol:{SubProtocol}, Headers:{headers.Keys.Count}");
                client = EtpFactory.CreateClient(Socket, Url, ApplicationName, ApplicationVersion, SubProtocol, headers);
                LogDebugMessage("Client created successfully.");
                if (Proxy != null && Proxy.Address != null)
                {
                    LogDebugMessage($"Proxy:{Proxy.Address.DnsSafeHost}, Port:{Proxy.Address.Port}");
                    client.SetProxy(Proxy.Address.DnsSafeHost, Proxy.Address.Port, Username, Password);
                }
                else
                {
                    LogDebugMessage("Proxy is null");
                }
            }
            catch (Exception ex)
            {
                client = null;
                LogDebugMessage($"Exception:{ex.Message}");
                LogDebugMessage($"StackTrace:{ex.StackTrace}");
                LogDebugMessage($"Source:{ex.Source}");

                if (ex.InnerException != null)
                {
                    LogDebugMessage("Inner Exception");
                    LogDebugMessage(ex.InnerException.Message);
                    LogDebugMessage(ex.InnerException.Source);
                }
                LogDebugMessage(ex.StackTrace);
            }
            return client;
        }

        /// <summary>
        /// Gets the ETP server capabilities for the connection.
        /// </summary>
        /// <returns>The server capabilities result</returns>
        public object GetEtpServerCapabilities(string username, string password, IWebProxy proxy)
        {

            var jsonClient = CreateJsonClient(username, password, proxy);
            return jsonClient.GetServerCapabilities(GetEtpServerCapabilitiesUrl());
        }

        public IETPExtender CreateEtpExtender(IEtpSession session, IList<ETPProtocolItem> protocolItems)
        {
            return new ETP11Extender(session, protocolItems) as IETPExtender;
        }

        public IETPExtender CreateEtpExtender(IEtpSession session)
        {
            IList<ETPProtocolItem> protocolItems = GetProtocols(session);
            return new ETP11Extender(session, protocolItems) as IETPExtender;
        }

        ///// <summary>
        ///// Gets the ETP versions for the connection.
        ///// </summary>
        ///// <returns>The ETP versions</returns>
        ////public IList<string> GetEtpVersions()
        //{
        //    var url = $"{GetEtpServerCapabilitiesUrl(false)}?{EtpSettings.EtpEncodingHeader}=true";
        //    return CreateJsonClient().GetEtpVersions(url);
        //} 
        #endregion

        #region Private Method

        private List<ETPProtocolItem> GetProtocols(IEtpSession client)
        {
            List<ETPProtocolItem> requestedProtocols = new List<ETPProtocolItem>();
            if (client.SupportedVersion == EtpVersion.v12)
            {
                requestedProtocols.Add(new ETPProtocolItem(Energistics.Etp.v12.Protocols.Discovery, "store", true));
                requestedProtocols.Add(new ETPProtocolItem(Energistics.Etp.v12.Protocols.Store, "store", true));
            }
            else
            {
                requestedProtocols.Add(new ETPProtocolItem(Energistics.Etp.v11.Protocols.Discovery, "store", true));
                requestedProtocols.Add(new ETPProtocolItem(Energistics.Etp.v11.Protocols.Store, "store", true));
                requestedProtocols.Add(new ETPProtocolItem(Energistics.Etp.v11.Protocols.Store, "consumer", true));
                requestedProtocols.Add(new ETPProtocolItem(Energistics.Etp.v11.Protocols.ChannelStreaming, "producer", true));
            }

            return requestedProtocols;
        }

        /// <summary>
        /// Gets the authorization header for the current connection.
        /// </summary>
        /// <returns>The authorization header, as a dictionary.</returns>
        private IDictionary<string, string> GetAuthorizationHeader(string password)
        {
            return IsAuthenticationBasic
                ? Energistics.Etp.Security.Authorization.Basic(Username, password)
                : Energistics.Etp.Security.Authorization.Bearer(JsonWebToken);
        }


        /// <summary>
        /// Sets the server certificate validation.
        /// </summary>
        private void SetServerCertificateValidation()
        {
            ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
            if (AcceptInvalidCertificate)
            {
                ServicePointManager.ServerCertificateValidationCallback =
                    ValidateServerCertificate;
            }
            else
            {
                ServicePointManager.ServerCertificateValidationCallback = null;
            }
        }

        private static bool ValidateServerCertificate(
            object sender,
            System.Security.Cryptography.X509Certificates.X509Certificate certificate,
            System.Security.Cryptography.X509Certificates.X509Chain chain,
            System.Net.Security.SslPolicyErrors sslPolicyErrors)
        {
            if (sslPolicyErrors != System.Net.Security.SslPolicyErrors.None)
            {
                System.Diagnostics.Trace.TraceWarning(
                    $"SSL certificate validation: Policy errors encountered - {sslPolicyErrors}");
            }
            return true;
        }

        /// <summary>
        /// Gets the ETP server capabilities URL for the connection.
        /// </summary>
        /// <param name="includeGetVersion">if set to <c>true</c> include the GetVersion query parameter.</param>
        /// <returns>The well-known server capabilities URL.</returns>
        private string GetEtpServerCapabilitiesUrl(bool includeGetVersion = true)
        {
            if (string.IsNullOrWhiteSpace(Url))
                return string.Empty;

            var etpVersion = includeGetVersion
                ? $"?{EtpSettings.EtpEncodingHeader}={WebUtility.UrlEncode(EtpSettings.Etp11SubProtocol)}"
                : string.Empty;

            return $"http{Url.Substring(2)}/.well-known/etp-server-capabilities{etpVersion}";
        }

        private void LogDebugMessage(string message)
        {
            //ToDo:- need to implement
        }
        #endregion
    }
}
