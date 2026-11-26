namespace Sperry.MxS.Core.Common.Models.Sag
{
    /// <summary>
    /// Response returned after saving Sag Correction inputs.
    /// Contains the resolved IDs for the stored input set, well, and run.
    /// </summary>
    public class SagInputResponse
    {
        public Guid SagInputId { get; set; }
        public Guid WellId { get; set; }
        public Guid RunId { get; set; }
    }
}
