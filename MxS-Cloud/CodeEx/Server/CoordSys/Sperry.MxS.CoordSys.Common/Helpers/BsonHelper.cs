using Newtonsoft.Json;
using Newtonsoft.Json.Bson;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sperry.MxS.CoordSys.Common.Helpers
{
    public static class BsonHelper
    {
        public static byte[] ToBson<T>(T value)
        {
            using (MemoryStream ms = new MemoryStream())
            {
                using (BsonDataWriter datawriter = new BsonDataWriter(ms))
                {
                    JsonSerializer serializer = new JsonSerializer() { ReferenceLoopHandling = ReferenceLoopHandling.Serialize };
                    serializer.NullValueHandling = NullValueHandling.Ignore;
                    serializer.Serialize(datawriter, value);
                    return ms.ToArray();
                }
            }
        }

        public static T FromBson<T>(byte[] data)
        {
            using (MemoryStream ms = new MemoryStream(data))
            {
                using (BsonDataReader reader = new BsonDataReader(ms))
                {
                    JsonSerializer serializer = new JsonSerializer() { ReferenceLoopHandling = ReferenceLoopHandling.Serialize };
                    serializer.NullValueHandling = NullValueHandling.Ignore;
                    return serializer.Deserialize<T>(reader);
                }
            }
        }
    }
}
