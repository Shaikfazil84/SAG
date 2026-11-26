using System;
using System.Collections.Generic;
using Sperry.MxS.Core.Common.Enums;

namespace Sperry.MxS.Core.Common.Models.Ifs
{
    /// <summary>
    /// Request model for the new IFS processing API.
    /// Accepts CI data, well info, and limit configuration directly (no Excel upload).
    /// MWD data is sourced server-side from the RawSurvey table.
    /// </summary>
    public class IfsProcessRequest
    {
        public IfsProcessInputs Inputs { get; set; }

        public IfsWellInfo WellInfo { get; set; }

        public IfsLimitConfig LimitConfig { get; set; }

        public bool StoreInputData { get; set; }
        
        public MxSIfsInputMode InputMode { get; set; } = MxSIfsInputMode.Append;
    }

    public class IfsProcessInputs
    {
        public List<IfsCiReading> CiData { get; set; } = new();
    }

    public class IfsWellInfo
    {
        public Guid? WellId { get; set; }

        public string InsiteWellId { get; set; }

        public string RunNumber { get; set; }

        public string SerialNumber { get; set; }

        public string RecordName { get; set; }

        public string Description { get; set; }
    }

    public class IfsLimitConfig
    {
        public double IncDiffLimit { get; set; }

        public double DepthIncrement { get; set; }

        public int MinNMeas { get; set; }

        public double StartDepth { get; set; }

        public bool TieMWD { get; set; } = true;

        /// <summary>
        /// When true, filter checks both Inc and Az differences against IncDiffLimit.
        /// </summary>
        public bool UseAngDiffFilter { get; set; }
    }
}
