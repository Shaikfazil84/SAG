using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sperry.Survey.QC.Common.Models
{
    public class WellboreInfo
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        public DatabaseMember<string> WellId { get; set; } = new DatabaseMember<string>("", "");

        public DatabaseMember<string> WellboreId { get; set; } = new DatabaseMember<string>("", "");

        public DatabaseMember<string> CustomerName { get; set; } = new DatabaseMember<string>("", "");

        public DatabaseMember<double?> Latitude { get; set; } = new DatabaseMember<double?>("");

        public DatabaseMember<double?> Longitude { get; set; } = new DatabaseMember<double?>("");

        public Dictionary<string, WellboreServiceCompanyInfo> ServiceCompanyInfos { get; set; } = new Dictionary<string, WellboreServiceCompanyInfo>();
    }
}
