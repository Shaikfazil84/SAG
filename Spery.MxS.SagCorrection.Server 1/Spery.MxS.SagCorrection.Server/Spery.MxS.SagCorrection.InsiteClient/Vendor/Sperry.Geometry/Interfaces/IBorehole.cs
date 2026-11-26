using GenericBHAModel;
using Sperry.Geometry.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sperry.Geometry.Interfaces
{
    public interface IBorehole
    {
        //   IDrillString drillString { get; set; }
        List<HoleConfigData> HoleData { get; set; }
    }
}
