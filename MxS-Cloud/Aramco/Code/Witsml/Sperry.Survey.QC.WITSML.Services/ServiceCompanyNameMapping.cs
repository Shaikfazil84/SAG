using Sperry.Survey.QC.Common.Helper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sperry.Survey.QC.WITSML.Services
{
    public static class ServiceCompanyNameMapping
    {
        private const string FileName = "ServiceCompanyNames.json";
        public static Dictionary<string, string> Mapping { get; private set; } = LoadMapping();

        private static Dictionary<string, string> LoadMapping()
        {
            return EmbeddedResourceHelper.ReadResource<Dictionary<string, string>>(FileName)
                    ?? new Dictionary<string, string>();
        }
    }
}
