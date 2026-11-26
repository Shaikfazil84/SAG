using Sperry.MxS.CoordSys.Common.Constants;
using Sperry.MxS.CoordSys.Common.Helpers;
//using Sperry.MxS.CoordSys.Common.Utilities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Resources;
using System.Text;
using System.Threading.Tasks;

namespace Sperry.MxS.CoordSys.Common.Extensions
{
    public static class Configurations
    {
        public static string UnitSets => EmbeddedResourceHelper.ReadResource("UnitSets.xml");

        public static string FormatType => EmbeddedResourceHelper.ReadResource("FormatType.xml");

    }
}
