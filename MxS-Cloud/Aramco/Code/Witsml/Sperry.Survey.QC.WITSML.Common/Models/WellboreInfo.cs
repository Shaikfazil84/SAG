using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sperry.Survey.QC.Witsml.Common.Models
{
    public class WellboreInfo
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        public DatabaseMember<string> WellId { get; set; } = new DatabaseMember<string>("", "");

        public DatabaseMember<string> WellboreId { get; set; } = new DatabaseMember<string>("", "");

        public DatabaseMember<string> CustomerName { get; set; } = new DatabaseMember<string>("", "");

        public DatabaseMember<string> ServiceCompany { get; set; } = new DatabaseMember<string>("", "");

        public DatabaseMember<string> AzimuthReference { get; set; } = new DatabaseMember<string>("", "");

        public DatabaseMember<float?> MagneticDeclinationUsed { get; set; } = new DatabaseMember<float?>("dega");

        public DatabaseMember<float?> GridConvergenceUsed { get; set; } = new DatabaseMember<float?>("dega");

        public DatabaseMember<float?> AzimuthVerticalSection { get; set; } = new DatabaseMember<float?>("dega");

        public DatabaseMember<double?> Latitude { get; set; } = new DatabaseMember<double?>("");

        public DatabaseMember<double?> Longitude { get; set; } = new DatabaseMember<double?>("");
    }
}
