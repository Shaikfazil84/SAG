using System;

namespace MaxSurvey.ThirdPartyMWD.Models
{
    public class ThirdPartyWell
    {
        public WellHeaders Headers = default(WellHeaders);

        public Guid Id { get; set; } = Guid.Empty;

        public string Rig { get; set; } = string.Empty;

        public string Status { get; set; } = string.Empty;

        public string Company { get; set; } = string.Empty;

        public string Latitude { get; set; } = string.Empty;

        public string Customer { get; set; } = string.Empty;

        public string WellName { get; set; } = string.Empty;

        public string Longitude { get; set; } = string.Empty;

        public string UnitSystem { get; set; } = string.Empty;

        public string NorthReference { get; set; } = string.Empty;

        public double Easting { get; set; } = default(double);

        public double Northing { get; set; } = default(double);
     
        public double Elevation { get; set; } = default(double);

        public double TotalCorrection { get; set; } = default(double);

        public SurveyGrid RawSurveys { get; set; } = new SurveyGrid();

        public SurveyGrid CorrectedDefinitiveSurveys { get; set; } = new SurveyGrid();
    }
}
