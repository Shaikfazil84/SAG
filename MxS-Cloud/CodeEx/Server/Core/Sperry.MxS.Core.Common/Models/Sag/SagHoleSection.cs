using Newtonsoft.Json;

namespace Sperry.MxS.Core.Common.Models.Sag
{
    /// <summary>
    /// SagHoleSection - Child table storing a single hole section for a SagInput.
    /// </summary>
    public class SagHoleSection
    {
        public Guid Id { get; set; }

        public Guid SagInputId { get; set; }

        /// <summary>
        /// Preserves hole-section ordering.
        /// </summary>
        public int SortOrder { get; set; }

        public double Distance { get; set; }

        public double GaugeInches { get; set; }

        public double Wob { get; set; }

        public double Length { get; set; }

        public double OvergaugeInches { get; set; }

        [JsonIgnore]
        public SagInput SagInput { get; set; }

        public SagHoleSection()
        {
            Id = Guid.NewGuid();
        }
    }
}
