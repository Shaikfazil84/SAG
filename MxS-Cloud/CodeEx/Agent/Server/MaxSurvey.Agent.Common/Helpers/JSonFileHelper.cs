using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MaxSurvey.Agent.Common.Helpers
{
    public class JSonFileHelper
    {
        public static T ReadFromFile<T>(string filePath)
        {
            if (File.Exists(filePath))
            {
                using (StreamReader file = new StreamReader(filePath))
                {
                    string json = file.ReadToEnd();
                    return JsonConvert.DeserializeObject<T>(json);
                }
            }
            else
            {
                return default(T);
            }

        }
    }
}
