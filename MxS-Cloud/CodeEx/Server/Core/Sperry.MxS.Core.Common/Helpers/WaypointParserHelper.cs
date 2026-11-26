using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace Sperry.MxS.Core.Common.Helpers
{
    public static class WaypointParserHelper
    {
        public static List<string> ParseIfrFileNames(string src)
        {
            var wpFiles = new List<string>();
            if (!string.IsNullOrEmpty(src))
            {
                var lines = src.Split('\n');
                var waypointFileExpression = new Regex(@">([\w_-]*\.dat)<");

                foreach (string line in lines)
                {
                    var match = waypointFileExpression.Match(line);
                    if (match.Success)
                    {
                        wpFiles.Add(match.Result("${1}"));
                    }
                }
            }
            return wpFiles;
        }
    }
}
