using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MaxSurvey.Agent.Infrastructure.Helpers
{
    public static class RegistryHelper
    {
        public static string GetInsitePath()
        {
            string ProductRegistryBasePath = "SOFTWARE\\IDAS";
            string strDirectoryInsiteDirectoryResides = "";
            RegistryKey RegKey = Registry.LocalMachine;
            object buf = null;

            RegKey = RegKey.OpenSubKey(ProductRegistryBasePath);

            if (RegKey != null)
            {
                buf = RegKey.GetValue("IDASPATH");
                if (buf != null)
                {
                    strDirectoryInsiteDirectoryResides = (string)buf;
                }
                else
                {
                    strDirectoryInsiteDirectoryResides = ".\\";
                }
                RegKey.Close();
            }
            else
            {
                strDirectoryInsiteDirectoryResides = ".\\";
            }
            return strDirectoryInsiteDirectoryResides;
        }


        public static string GetDefaultADIServer()
        {
            string ProductRegistryBasePath = "SOFTWARE\\IDAS";
            string defaultADIServer = "";
            RegistryKey RegKey = Registry.LocalMachine;
            object buf = null;
            RegKey = RegKey.OpenSubKey(ProductRegistryBasePath);
            if (RegKey != null)
            {
                buf = RegKey.GetValue("DEFAULT_ADI");
                if (buf != null)
                {
                    defaultADIServer = (string)buf;
                }
                RegKey.Close();
            }
            return defaultADIServer;
        }
    }
}
