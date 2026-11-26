using MaxSurvey.Agent.Common.Constants;
using MaxSurvey.Agent.Common.Interfaces;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MaxSurvey.Agent.Common.Configuration
{
    [PartCreationPolicy(CreationPolicy.Shared)]
    [Export(typeof(IConfigurationProvider))]
    public class ConfigurationProvider : IConfigurationProvider
    {

        public ConfigurationProvider()
        {
        }
        public T GetConfiguration<T>()
        {
            var name = $"{MxSConstants.AgentFolderPath}{typeof(T).Name}.json";            //file check
            T settings = JsonConvert.DeserializeObject<T>(File.ReadAllText(name));
            return settings;

        }
    }
}
