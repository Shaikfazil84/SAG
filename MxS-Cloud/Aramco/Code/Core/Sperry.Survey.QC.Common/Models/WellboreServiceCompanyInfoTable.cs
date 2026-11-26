using System;
using System.Collections.Generic;
using System.Text;

namespace Sperry.Survey.QC.Common.Models
{
    public  class WellboreServiceCompanyInfoTable
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string Key { get; set; }
        public string ServiceCompany { get; set; } = string.Empty;
        public string AzimuthReference { get; set; } = string.Empty;
        public float? MagneticDeclinationUsed { get; set; }
        public float? GridConvergenceUsed { get; set; }
        public float? AzimuthVerticalSection { get; set; }
        public Guid WellboreInfoId { get; set; }
    }
}
