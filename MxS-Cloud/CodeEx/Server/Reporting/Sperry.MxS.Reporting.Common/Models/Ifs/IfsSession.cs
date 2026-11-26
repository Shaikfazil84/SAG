using System;

namespace Sperry.MxS.Reporting.Common.Models
{
    public class IfsSession
    {
        public Guid Id { get; set; }
        public Guid WellId { get; set; }
        public Guid? RunId { get; set; }
        public string RecordName { get; set; }
        public string Description { get; set; }
        public string RecordDescriptionKey { get; set; }
        public double IncDiffLimit { get; set; }
        public double DepthIncrement { get; set; }
        public int MinNMeas { get; set; }
        public double StartDepth { get; set; }
        public bool TieMWD { get; set; }
        public bool UseAngDiffFilter { get; set; }
        public byte Status { get; set; }
        public DateTime CreatedDate { get; set; }
        public DateTime? LastProcessedDate { get; set; }
        public bool IsApproved { get; set; }
        public DateTime? ApprovedDate { get; set; }
        public string ApprovedBy { get; set; }
        public bool HasDefinitive { get; set; }
    }
}
