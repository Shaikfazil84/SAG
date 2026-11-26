using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace Sperry.Survey.QC.Common.Models
{
    public class WellboreInfoTable
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        public Guid WellboreStateId { get; set; }

        public string WellId { get; set; } = "";

        public string WellboreId { get; set; } = "";

        public string CustomerName { get; set; } = "";

        public double? Latitude { get; set; }

        public double? Longitude { get; set; }

        public List<WellboreServiceCompanyInfoTable> ServiceCompanyInfos { get; set; } = new List<WellboreServiceCompanyInfoTable>();

        public List<WellboreSurveyTable> surveys { get; set; }
    }

}
