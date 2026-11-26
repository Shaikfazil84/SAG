using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sperry.MxS.ObservatoryService.Common.Constants.Routes
{
    public static class ObservatoryServiceRouteConstants
    {
        public const string BaseUrl = "api/v1";
        public const string DataProcessorRun = "Run";
        public const string WaitObservatoryProcessor = "WaitObsRun";
        public const string SaveWellFromCompressedRequest = "wells/save/compress";
        public const string GetCompressedWell = "wells/compressed/";
    }
}
