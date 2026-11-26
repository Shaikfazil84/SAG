using System;
using System.Collections.Generic;
using System.Text;

namespace Sperry.Survey.QC.Common.Models
{
    public class WellboreServiceCompanyInfo
    {
        public DatabaseMember<string> ServiceCompany { get; set; } = new DatabaseMember<string>("", "");

        public DatabaseMember<string> AzimuthReference { get; set; } = new DatabaseMember<string>("", "");

        public DatabaseMember<float?> MagneticDeclinationUsed { get; set; } = new DatabaseMember<float?>("dega");

        public DatabaseMember<float?> GridConvergenceUsed { get; set; } = new DatabaseMember<float?>("dega");

        public DatabaseMember<float?> AzimuthVerticalSection { get; set; } = new DatabaseMember<float?>("dega");
    }
}
