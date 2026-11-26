using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sperry.MxS.WebApp.Common.Helpers
{
    public class AuthenticationHelper
    {
        public static string RemoveDomainFromNetworkId(string id)
        {
            string networkId = id;
            if (!string.IsNullOrWhiteSpace(networkId))
            {
                if (networkId.LastIndexOf("\\") >= 0)
                {
                    networkId = networkId.Substring(networkId.LastIndexOf("\\") + 1).Trim();
                }

                if (networkId.LastIndexOf("-") >= 0)
                {
                    networkId = networkId.Substring(networkId.LastIndexOf("-") + 1).Trim();
                }
            }
            return networkId.ToLower();
        }

        public static string GetDomainFromNetworkId(string id)
        {
            string domain = id;
            if (!string.IsNullOrWhiteSpace(domain))
            {
                if (domain.IndexOf("\\") >= 0)
                {
                    domain = domain.Substring(0, domain.IndexOf("\\")).Trim();
                }

                if (domain.IndexOf("-") >= 0)
                {
                    domain = domain.Substring(0, domain.IndexOf("-")).Trim();
                }
            }
            return domain;
        }
    }
}
