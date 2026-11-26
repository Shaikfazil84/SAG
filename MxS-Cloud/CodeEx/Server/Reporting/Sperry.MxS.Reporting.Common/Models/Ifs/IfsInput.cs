using System;

namespace Sperry.MxS.Reporting.Common.Models
{
    public class IfsInput
    {
        public Guid Id { get; set; }
        public Guid SessionId { get; set; }
        public double Depth { get; set; }
        public double Inc { get; set; }
        public double? Az { get; set; }
        public DateTime? DateTime { get; set; }
        public bool Enabled { get; set; }
    }
}
