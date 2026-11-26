using Newtonsoft.Json;

namespace Sperry.MxS.Core.Common.Models.Sag
{
    /// <summary>
    /// SagInput - Parent table storing the Sag Correction input parameters for a run.
    /// One row per run; replaced on resubmit. Enum values (ToolType, DdeMode) are stored as strings.
    /// </summary>
    public class SagInput
    {
        public Guid Id { get; set; }

        public Guid WellId { get; set; }

        public Guid RunId { get; set; }

        [JsonIgnore]
        public Run Run { get; set; }

        /// <summary>
        /// InSite record name the inputs were built from.
        /// </summary>
        public string RecordName { get; set; }

        /// <summary>
        /// InSite record description the inputs were built from.
        /// </summary>
        public string Description { get; set; }

        public double MudWeightPpg { get; set; }

        public double FormationIndex { get; set; }

        public string ToolType { get; set; }

        public bool Rss { get; set; }

        public bool UsePseudoStabilizers { get; set; } = true;

        public double SurveyToBit { get; set; }

        public double DlsUnitFactor { get; set; } = 1.0;

        public double DepthUnitFactor { get; set; } = 1.0;

        public bool CalcHoleSize { get; set; }

        public bool GeoPilotIsEdl { get; set; }

        public double RegulusActuatorForce { get; set; }

        public double RegulusActuatorPos { get; set; }

        public string DdeMode { get; set; } = "LinearV3";

        public DateTime CreatedDate { get; set; }

        public string CreatedBy { get; set; }

        public List<SagComponent> Components { get; set; } = new List<SagComponent>();

        public List<SagHoleSection> HoleSections { get; set; } = new List<SagHoleSection>();

        public SagInput()
        {
            Id = Guid.NewGuid();
        }
    }
}
