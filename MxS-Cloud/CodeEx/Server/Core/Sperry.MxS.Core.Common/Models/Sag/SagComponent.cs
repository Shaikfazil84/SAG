using Newtonsoft.Json;

namespace Sperry.MxS.Core.Common.Models.Sag
{
    /// <summary>
    /// SagComponent - Child table storing a single BHA component for a SagInput.
    /// </summary>
    public class SagComponent
    {
        public Guid Id { get; set; }

        public Guid SagInputId { get; set; }

        /// <summary>
        /// Preserves BHA ordering.
        /// </summary>
        public int SortOrder { get; set; }

        public string Kind { get; set; }

        public double BitDistance { get; set; }

        public double Od { get; set; }

        /// <summary>
        /// Component inner diameter (DTO field 'Id'); renamed to avoid clashing with the primary key.
        /// </summary>
        public double InnerDiameter { get; set; }

        public double Weight { get; set; }

        public string Material { get; set; }

        public double EnduranceBendingStress { get; set; }

        public double YoungsModulus { get; set; }

        public double Gauge { get; set; }

        public int Blades { get; set; }

        public string StabilizerType { get; set; }

        public bool Bearing { get; set; }

        public bool Removable { get; set; }

        public double Force { get; set; }

        public double AngleDegrees { get; set; }

        [JsonIgnore]
        public SagInput SagInput { get; set; }

        public SagComponent()
        {
            Id = Guid.NewGuid();
        }
    }
}
