using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sperry.MxS.WebApp.Common
{
    public class SecurityOptions
    {
        public SecurityOptions()
        {
            AssertionNamespace = "urn:oasis:names:tc:SAML:1.0:assertion";
            SignatureNamespace = "http://www.w3.org/2000/09/xmldsig#";
            CertificateSubject = new string[0];
        }
        public string AssertionNamespace { get; set; }
        public string SignatureNamespace { get; set; }

        public string[] CertificateSubject { get; set; }
        public string CertificateIssuer { get; set; }

        public string NameIdentifier { get; set; }

        public string DefaultPage { get; set; }

        public string InternalDomain { get; set; }

        public int TicketExpirationMinutes { get; set; }

        public string LogoutUrl { get; set; }

        public SecurityCode[] SecurityCodes { get; set; }

        public SecurityCode GetSecurityCodeForMachine()
        {
            var code = this.SecurityCodes?.FirstOrDefault(sc => string.Equals(sc.Server, Environment.MachineName, StringComparison.CurrentCultureIgnoreCase));
            if (code == null)
                code = this.SecurityCodes?.FirstOrDefault(sc => string.Equals(sc.Server, "Default", StringComparison.CurrentCultureIgnoreCase));
            return code;
        }
    }

    public class SecurityCode
    {
        public string Server { get; set; }
        public string Code { get; set; }
        public string MetadataFile { get; set; }
    }
}
