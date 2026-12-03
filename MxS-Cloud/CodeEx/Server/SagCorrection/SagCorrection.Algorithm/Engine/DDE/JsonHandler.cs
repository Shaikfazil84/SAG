using Newtonsoft.Json;
using Newtonsoft.Json.Converters;

namespace GenericBHAModel.DDE
{
    public class JsonHandler
    {
        public enum TypeHandling { Objects, None }

        public static string Serialize<T>(T obj, TypeHandling typeHandling = TypeHandling.Objects)
        {
            var json = JsonConvert.SerializeObject(obj, Formatting.Indented, GetJsonSerializerSettings(typeHandling));
            return json;
        }

        public static T Deserialize<T>(string json, TypeHandling typeHandling = TypeHandling.Objects)
        {
            var t = JsonConvert.DeserializeObject<T>(json, GetJsonSerializerSettings(typeHandling));
            return t;
        }

        public static JsonSerializerSettings GetJsonSerializerSettings(TypeHandling typeHandling)
        {
            var jsonTypeHandling = typeHandling == TypeHandling.Objects
                ? TypeNameHandling.Objects
                : TypeNameHandling.None;

            return new JsonSerializerSettings
            {
                TypeNameHandling = jsonTypeHandling,
                NullValueHandling = NullValueHandling.Ignore,
                Converters = new JsonConverter[] { new StringEnumConverter() }
            };
        }
    }
}