using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Sperry.Geometry.Interfaces;
using GenericBHAModel;

namespace Sperry.Geometry.Models
{
    public class MotorString : IDrillString
    {
        public string MotorLobe { get; set; }
        public double MotorMaxFlow { get; set; }
        public double MotorRev { get; set; }

        public bool IsTurbine { get; set; }

        public DrillStringData StringData { get; set; }
        public BHAToolType ToolStringType { get { return BHAToolType.Motor; } }

        public double MotorPositon { get; set; }
    }
}
