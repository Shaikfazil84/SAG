using System;

namespace Sperry.SurveyCombiner.Core.Common.Models.Configuration
{
    [Serializable]
    public class AuthValues
    {
        public string Audience { get; set; }
        public string Authority { get; set; }
    }
}
