using System;
using System.Collections.Generic;
using System.IO.Compression;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json.Serialization;
using Newtonsoft.Json;

namespace MaxSurvey.Agent.Common.Helpers
{
    public static class BinarySerializationHelper
    {
        public static byte[] SerializeAndCompress(this object obj, bool isCamelCasingRequired = false)
        {
            byte[] compressedBytes = new byte[0];

            string filePath = Path.GetTempFileName();
            try
            {
                using (FileStream fs = new FileStream(filePath, FileMode.Create))
                {
                    using (GZipStream zs = new GZipStream(fs, CompressionMode.Compress, true))
                    {
                        using (StreamWriter sw = new StreamWriter(zs))
                        {
                            using (JsonTextWriter jsonWriter = new JsonTextWriter(sw))
                            {
                                JsonSerializer ser = new JsonSerializer();

                                if (isCamelCasingRequired)
                                {
                                    ser.ContractResolver = new DefaultContractResolver()
                                    {
                                        NamingStrategy = new CamelCaseNamingStrategy()
                                    };
                                }

                                ser.Serialize(jsonWriter, obj);
                            }
                        }
                    }
                }
                compressedBytes = File.ReadAllBytes(filePath);
                return compressedBytes;
            }
            catch (Exception) { }
            finally
            {
                try { File.Delete(filePath); } catch { }
            }
            return compressedBytes;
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
