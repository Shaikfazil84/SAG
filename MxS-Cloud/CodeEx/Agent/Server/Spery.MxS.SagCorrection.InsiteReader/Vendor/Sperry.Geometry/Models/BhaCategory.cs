using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sperry.Geometry.Models
{
    public enum BhaComponentBaseType : int
    {
        Stabilizer = 0,
        Collar,
        Bend,
        StabilizeCollar,
    }

    public enum BhaClass : int
    {
        MWD = 0,
        Motor,
        GeoPilot,
        Flex,
        Jar,
        Reamer
    }
}
