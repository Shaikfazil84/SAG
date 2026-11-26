using MaxSurvey.Agent.Common.Interfaces;
using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace MaxSurvey.Agent.Infrastructure.Helpers
{
    [Export(typeof(IPersistent))]
    [PartCreationPolicy(CreationPolicy.Shared)]

    public class PersistentHelper : IPersistent
    {
        private readonly object _Lock = new object();

        public void PersistentData<T>(T data, string filename)
        {
            WriteToFile<T>(data, filename);
        }

        public T GetData<T>(string filename)
        {
            try
            {
                lock (_Lock) 
                {
                    if (File.Exists(filename))
                    {
                        using (var stream = File.OpenRead(filename))
                        {
                            var serializer = new XmlSerializer(typeof(T));
                            return (T)serializer.Deserialize(stream);
                        }
                    }
                }
            }
            catch
            {     }
            return default(T);
        }

        private T[] ReadFromFile<T>(string path)
        {
            try
            {
                lock (_Lock) // Ensure thread safety here as well
                {
                    if (File.Exists(path))
                    {
                        using (var stream = File.OpenRead(path))
                        {
                            var serializer = new XmlSerializer(typeof(T[]));
                            var surveys = serializer.Deserialize(stream) as T[];
                            return surveys ?? new T[0];
                        }
                    }
                }
            }
            catch
            {     }
            return new T[0];
        }

        private void WriteToFile<T>(T surveys, string path)
        {
            try
            {
                lock (_Lock) // Locking the writing process to ensure no other thread writes at the same time
                {
                    using (var stream = File.Create(path))
                    {
                        var serializer = new XmlSerializer(typeof(T));
                        serializer.Serialize(stream, surveys);
                    }
                }
            }
            catch (Exception ex)
            {
                // Consider logging the exception for debugging purposes
                Console.WriteLine(ex.Message);
            }
        }
    }
}
