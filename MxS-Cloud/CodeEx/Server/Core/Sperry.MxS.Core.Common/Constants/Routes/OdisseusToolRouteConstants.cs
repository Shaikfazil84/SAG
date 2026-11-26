using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sperry.MxS.Core.Common.Constants.Routes
{
    public static class OdisseusToolRouteConstants
    {
        public const string BaseRoute = RouteMapConstants.BaseRoute;
        public const string ToolCode = "toolCodes/file/{id}";
        public const string DownloadToolCode = "toolCodes/file/download/{id}";
        public const string AddToolCode = "toolCodes/file";
        public const string GetToolCodeFiles = "toolCodes/toolcodefile";
        public const string GetToolCodeParamsById = "toolCodes/toolcodeParam/{toolCodeId}";

    }
}
