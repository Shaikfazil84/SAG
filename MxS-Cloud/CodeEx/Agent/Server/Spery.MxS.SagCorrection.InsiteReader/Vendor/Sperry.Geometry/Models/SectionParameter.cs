using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sperry.Geometry.Models
{
    public class UserCatalogParameters
    {
        public string ToolGUID { get; set; }

        public string Category { get; set; }

        public List<SectionParameter> ToolSections { get; set; }

        public List<StabilizerEquivalentParameter> Stabilizers { get; set; }
    }

    public class SectionParameter
    {
        public double OD { get; set; }

        public double ID { get; set; }

        public double Length { get; set; }

        public double LateralYoungs { get; set; }

        public double LateralDensity { get; set; }

        public double AxialYoungs { get; set; }

        public double AxialDensity { get; set; }

        public double TorsionalYoungs { get; set; }

        public double TorsionalDensity { get; set; }
    }

    public class StabilizerEquivalentParameter
    {
        public int IndexOfToolSections { get; set; }
        public double BitDistance { get; set; }
        public double OD { get; set; }
        public double LateralYoungs { get; set; }
        public double LateralDensity { get; set; }
    }
}
