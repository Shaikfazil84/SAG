using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MaxSurvey.Agent.Common.Helpers
{
    public static class FileHelper
    {
        public static bool OpenFolder(string path)
        {
            if (Directory.Exists(path))
            {
                ProcessStartInfo psi = new ProcessStartInfo
                {
                    FileName = path,
                    UseShellExecute = true,
                    Verb = "open"
                };

                Process.Start(psi);
                return true;
            }

            return false;
        }
    }
}
