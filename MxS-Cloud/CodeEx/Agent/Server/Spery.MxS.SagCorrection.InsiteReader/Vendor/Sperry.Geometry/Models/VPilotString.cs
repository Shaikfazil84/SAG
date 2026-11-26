using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Sperry.Geometry.Interfaces;
using GenericBHAModel;

namespace Sperry.Geometry.Models
{
    public class VPilotString : IDrillString
    {
        public string VPilotGUID { get; set; }
        public DrillStringData StringData { get; set; }
        public BHAToolType ToolStringType { get { return BHAToolType.VPilot; } }
        public double MotorPositon { get; set; }
    }
}
