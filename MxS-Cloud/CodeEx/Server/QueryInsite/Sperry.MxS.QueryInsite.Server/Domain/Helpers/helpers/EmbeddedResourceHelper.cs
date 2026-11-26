using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace Sperry.MxS.CoordSys.Common.Helpers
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
                //Log.Error(ex, MethodNameHelper.GetMethodContextName());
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
                //Log.Error(ex, MethodNameHelper.GetMethodContextName());
            }
            return "";
        }
    }
}
