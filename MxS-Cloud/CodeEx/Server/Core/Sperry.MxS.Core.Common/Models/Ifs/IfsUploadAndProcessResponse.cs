using System;
using System.Collections.Generic;

namespace Sperry.MxS.Core.Common.Models.Ifs
{
    /// <summary>
    /// Response model for the Upload and Process IFS endpoint.
    /// Contains the parsed upload rows, each flagged as new or existing.
    /// </summary>
    public class IfsUploadAndProcessResponse
    {
        /// <summary>
        /// Parsed upload rows preserved in file order. Each row is flagged via
        /// <see cref="IfsUploadRow.IsNew"/> to indicate whether it is a new survey
        /// (Yes) or a duplicate of the run's existing IFS inputs (No).
        /// </summary>
        public List<IfsUploadRow> MergedData { get; set; } = new();
    }

    /// <summary>
    /// Represents a single parsed row from the uploaded IFS Excel file.
    /// All value fields are nullable to preserve the original data as-is
    /// (rows with a null Inclination or DateTime are kept and only skipped on save).
    /// </summary>
    public class IfsUploadRow
    {
        public double? Depth { get; set; }
        public double? Inc { get; set; }
        public double? Az { get; set; }
        public DateTime? DateTime { get; set; }

        /// <summary>
        /// True when the row does not match an existing IFS input (by DateTime + Depth);
        /// false when it duplicates an existing input or an earlier row in the same file.
        /// </summary>
        public bool IsNew { get; set; }
    }
}
