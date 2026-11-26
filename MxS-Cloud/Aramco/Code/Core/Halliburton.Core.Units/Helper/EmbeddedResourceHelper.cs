using Newtonsoft.Json;
using Serilog;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace Halliburton.Core.Units.Helper
{
    public static class EmbeddedResourceHelper
    {
        public static T ReadResource<T>(string fileName)
        {
            try
            {
                var assebmly = Assembly.GetExecutingAssembly();
                using (var stream = assebmly.GetManifestResourceStream(assebmly.GetName().Name + ".Resources." + fileName))
                {
                    using (var reader = new StreamReader(stream))
                    {
                        string content = reader.ReadToEnd();
                        return JsonConvert.DeserializeObject<T>(content);
                    }
                }
            }
            catch (Exception ex)
            {
                Log.Error(ex, "An error occurred while reading the resource file '{FileName}'. Exception: {Message}", fileName, ex.Message);
            }
            return default(T);
        }

        public static string ReadResource(string fileName)
        {
            try
            {
                var assebmly = Assembly.GetExecutingAssembly();
                using (var stream = assebmly.GetManifestResourceStream(assebmly.GetName().Name + ".Resources." + fileName))
                {
                    using (var reader = new StreamReader(stream))
                    {
                        return reader.ReadToEnd();
                    }
                }
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Error occurred while reading the resource file '{FileName}'.", fileName);
            }
            return "";
        }
    }
}
