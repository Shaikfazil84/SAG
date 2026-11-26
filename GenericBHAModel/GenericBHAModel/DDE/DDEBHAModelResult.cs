using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GenericBHAModel.DDE
{
    public class DDEBHAModelResult
    {
        public const int Profile_Sample_Size = 5000;
        public double EquilibriumRate { get; set; }
        public double BitAngle { get; set; }
        public double BitForce { get; set; }
        public double WellboreTangent { get; set; }
        public double[] Deflection { get; set; }
        public double[] Slope { get; set; }
        public double[] BendingMoment { get; set; }
        public double[] ShearForce { get; set; }

        public List<DDECollar> Sections { get; set; }

        public DDEBHAModelResult() { Sections = new List<DDECollar>(); }
        public int SectionCount { get { return Sections.Count; } }
    }

    public class DDECollar
    {
        public double Position { get; set; }
        public double Length { get; set; }
        public double E { get; set; }
        public double W { get; set; }
        public double OD { get; set; }
        public double ID { get; set; }
        public bool IsStabilizer { get; set; }
        public double Force { get; set; }

        public DDECollar()
        {
            IsStabilizer = false;
        }
    }
}
