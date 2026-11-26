using GenericBHAModel;
using Sperry.Geometry.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sperry.Geometry.Models
{
    public class BoreHoleData : IBorehole
    {
        public List<HoleConfigData> HoleData { get; set; } = new List<HoleConfigData>();

        public BoreHoleData()
        {
                
        }
    }
}
