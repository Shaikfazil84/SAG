using System;

namespace Sperry.MxS.Core.Common.Models.Ifs
{
    /// <summary>
    /// Payload item for a batch enable/disable operation on IFS CI input rows.
    /// Each item carries the target input Id and the new Enabled flag to apply.
    /// </summary>
    public class IfsInputEnabledUpdate
    {
        public Guid Id { get; set; }

        public bool Enabled { get; set; }
    }
}
