using System;

namespace Sperry.MxS.Core.Common.Models.Ifs
{
    /// <summary>
    /// Request model for updating IFS session configuration parameters.
    /// Used when the user edits IFS config from the Run Properties panel.
    /// </summary>
    public class IfsUpdateConfigRequest
    {
        public Guid SessionId { get; set; }

        public double IncDiffLimit { get; set; }

        public double DepthIncrement { get; set; }

        public int MinNMeas { get; set; }

        public double StartDepth { get; set; }

        public bool TieMWD { get; set; }

        public bool UseAngDiffFilter { get; set; }
    }
}
