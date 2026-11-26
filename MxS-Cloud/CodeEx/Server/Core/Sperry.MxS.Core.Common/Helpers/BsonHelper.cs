using Newtonsoft.Json;
using Newtonsoft.Json.Bson;
using System;
using System.Collections.Generic;
using System.IO.Compression;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sperry.MxS.Core.Common.Helpers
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

        public static T DecompressAndDeserialize<T>(this byte[] data)
        {
            T deserializedObject = default(T);

            for (int i = 0; i < 3; i++)
            {
                string filePath = Path.GetTempFileName();
                try
                {
                    File.WriteAllBytes(filePath, data);

                    using (FileStream fs = new FileStream(filePath, FileMode.Open))
                    {
                        using (GZipStream zs = new GZipStream(fs, CompressionMode.Decompress, true))
                        {
                            using (StreamReader sr = new StreamReader(zs))
                            {
                                using (JsonTextReader jsonReader = new JsonTextReader(sr))
                                {
                                    Newtonsoft.Json.JsonSerializer ser = new Newtonsoft.Json.JsonSerializer();
                                    deserializedObject = ser.Deserialize<T>(jsonReader);
                                    return deserializedObject;
                                }
                            }
                        }
                    }
                }
                catch (Exception) { }
                finally
                {
                    try { File.Delete(filePath); } catch { }
                }
            }
            return deserializedObject;
        }
    }
}
