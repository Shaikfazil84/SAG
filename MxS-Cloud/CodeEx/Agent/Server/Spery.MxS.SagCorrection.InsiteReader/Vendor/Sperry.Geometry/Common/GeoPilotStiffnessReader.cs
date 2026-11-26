using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Sperry.Utilities;
using Sperry.Geometry.Models;
using System.IO;

namespace Sperry.Geometry.Common
{
    public class GeoPilotStiffnessReader
    {
        private readonly string UserCatalogParameterFile = "GP7600SectionParametersList.Json";
        public List<UserCatalogParameters> ReadGeoPilot7600StiffnessParameters()
        {
            var configFile = GetGeoPilotStiffnessJsonConfigFilePath() + UserCatalogParameterFile;
            if (System.IO.File.Exists(configFile))
            {
                var gpss = JsonSerialUtil.Deserialize<List<UserCatalogParameters>>(configFile);
                return gpss;
            }
            return null;
        }

        private string GetGeoPilotStiffnessJsonConfigFilePath()
        {
            var path = SperryUtils.GetInsitePath() + "\\Data\\Geometry Editor\\";
            if (!System.IO.Directory.Exists(path))
                System.IO.Directory.CreateDirectory(path);
            return path;
        }
    }
}
