using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sperry.Geometry.Common
{
    public class JsonSerialUtil
    {
        public static void Serialize<T>(string jsonFileName, T @object)
        {
            using (StreamWriter writer = new StreamWriter(jsonFileName))
            {
                JsonSerializer jsonSerializer = new JsonSerializer();
                jsonSerializer.Serialize(writer, @object);
            }
        }

        public static T Deserialize<T>(string jsonFileName)
        {
            T @object = default(T);
            using (StreamReader reader = new StreamReader(jsonFileName))
            {
                JsonSerializer jsonSerializer = new JsonSerializer();
                @object = (T)jsonSerializer.Deserialize(reader, typeof(T));
            }
            return @object;
        }
    }
}
