using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using RestSharp.Serializers;
using System.IO;
using Newtonsoft.Json;
using RestSharp.Deserializers;
using RestSharp;

namespace Sperry.TempMgr.App
{
    namespace RestSharp.Serializers
    {
        /// <summary>
        /// Default JSON serializer for request bodies
        /// Doesn't currently use the SerializeAs attribute, defers to Newtonsoft's attributes
        /// </summary>
        public class ApiJsonSerializer : ISerializer, IDeserializer
        {
            private readonly Newtonsoft.Json.JsonSerializer _serializer;

            /// <summary>
            /// Default serializer
            /// </summary>
            public ApiJsonSerializer()
            {
                ContentType = "application/json";
                _serializer = new Newtonsoft.Json.JsonSerializer
                {
                    MissingMemberHandling = MissingMemberHandling.Ignore,
                    NullValueHandling = NullValueHandling.Include,
                    DefaultValueHandling = DefaultValueHandling.Include
                };
            }

            /// <summary>
            /// Default serializer with overload for allowing custom Json.NET settings
            /// </summary>
            public ApiJsonSerializer(Newtonsoft.Json.JsonSerializer serializer)
            {
                ContentType = "application/json";
                _serializer = serializer;
            }

            /// <summary>
            /// Serialize the object as JSON
            /// </summary>
            /// <param name="obj">Object to serialize</param>
            /// <returns>JSON as String</returns>
            public string Serialize(object obj)
            {
                using (var stringWriter = new StringWriter())
                {
                    using (var jsonTextWriter = new JsonTextWriter(stringWriter))
                    {
                        jsonTextWriter.Formatting = Formatting.Indented;
                        jsonTextWriter.QuoteChar = '"';
                        _serializer.Serialize(jsonTextWriter, obj);
                        jsonTextWriter.Flush();
                        jsonTextWriter.Close();
                        var result = stringWriter.ToString();
                        stringWriter.FlushAsync();
                        stringWriter.Close();
                        return result;
                    }
                }
            }

            public StringBuilder SerializeToStringBuilder(object obj)
            {
                using (var stringWriter = new StringWriter())
                {
                    using (var jsonTextWriter = new JsonTextWriter(stringWriter))
                    {
                        jsonTextWriter.Formatting = Formatting.Indented;
                        jsonTextWriter.QuoteChar = '"';

                        _serializer.Serialize(jsonTextWriter, obj);
                        jsonTextWriter.Flush();
                        jsonTextWriter.Close();
                        var result = stringWriter.GetStringBuilder();
                        stringWriter.FlushAsync();
                        stringWriter.Close();
                        return result;
                    }
                }
            }

            public T Deserialize<T>(IRestResponse response)
            {
                var content = response.Content;
                return StringToObject<T>(content);
            }

            public T Deserialize<T>(string response)
            {
                return StringToObject<T>(response);
            }

            private T StringToObject<T>(string content)
            {
                using (var stringReader = new StringReader(content))
                {
                    using (var jsonTextReader = new JsonTextReader(stringReader))
                    {
                        return _serializer.Deserialize<T>(jsonTextReader);
                    }
                }
            }


            public T Deserialize<T>(TextReader textReader)
            {
                using (var jsonTextReader = new JsonTextReader(textReader))
                {
                    return _serializer.Deserialize<T>(jsonTextReader);
                }
            }

            /// <summary>
            /// Unused for JSON Serialization
            /// </summary>
            public string DateFormat { get; set; }

            /// <summary>
            /// Unused for JSON Serialization
            /// </summary>
            public string RootElement { get; set; }

            /// <summary>
            /// Unused for JSON Serialization
            /// </summary>
            public string Namespace { get; set; }

            /// <summary>
            /// Content type for serialized content
            /// </summary>
            public string ContentType { get; set; }
        }

    }
}
