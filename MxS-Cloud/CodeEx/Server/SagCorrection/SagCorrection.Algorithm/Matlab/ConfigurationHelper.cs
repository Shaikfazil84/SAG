using System;
using System.IO;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;

namespace Sperry.DDEWebServer.Common
{
    public class ConfigurationHelper
    {
        public static void SaveConfigurationIfDebug(string path, object obj)
        {
            if ((Environment.GetEnvironmentVariable("DX_DEBUG_LOG") ?? string.Empty) ==
                "xVbdxY1&$34")
                SaveConfiguration(path, obj);
        }

        public static void SaveConfiguration(string path, object obj)
        {
            try
            {
                var input = JsonConvert.SerializeObject(obj, Formatting.Indented);
                File.WriteAllText(path, input);
            }
            catch
            {

            }
        }

        public static T DeserializeFromFile<T>(string fileName) where T : class
        {
            using (StreamReader reader = new StreamReader(fileName))
            {
                string json = reader.ReadToEnd();
                var t = JsonConvert.DeserializeObject<T>(json, GetJsonSerializerSettings(TypeNameHandling.Objects));
                return t;
            }
        }

        public static JsonSerializerSettings GetJsonSerializerSettings(TypeNameHandling typeNameHandling)
        {
            return new JsonSerializerSettings
            {
                TypeNameHandling = typeNameHandling,
                NullValueHandling = NullValueHandling.Ignore,
                Converters = new JsonConverter[]
                {
                    new StringEnumConverter()
                }
            };
        }

    }
}
