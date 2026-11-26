using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Sperry.Geometry.Interfaces;
using GenericBHAModel;

namespace Sperry.Geometry.Models
{
    public class OtherString : IDrillString
    {
        public DrillStringData StringData { get; set; }
        public BHAToolType ToolStringType { get { return BHAToolType.None; } }

        public double MotorPositon { get; set; }
    }
}
