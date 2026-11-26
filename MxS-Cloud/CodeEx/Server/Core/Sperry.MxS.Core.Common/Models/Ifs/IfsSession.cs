using System;
using System.ComponentModel.DataAnnotations.Schema;
using Newtonsoft.Json;
using Sperry.MxS.Core.Common.Models;

namespace Sperry.MxS.Core.Common.Models.Ifs
{
    /// <summary>
    /// IfsSession - Parent table storing session metadata and parameters.
    /// One session per well/run/record+description combination.
    /// </summary>
    public class IfsSession
    {
        public Guid Id { get; set; }

        public Guid WellId { get; set; }

        public Guid? RunId { get; set; }

        [JsonIgnore]
        public Run Run { get; set; }

        /// <summary>
        /// InSite record name (e.g., "IFS")
        /// </summary>
        public string RecordName { get; set; }

        /// <summary>
        /// InSite record description (e.g., "IFS Import1")
        /// </summary>
        public string Description { get; set; }

        /// <summary>
        /// Computed persisted column: RecordName + '|' + Description.
        /// Used as part of the unique constraint to prevent duplicate sessions.
        /// </summary>
        public string RecordDescriptionKey { get; set; }

        public double IncDiffLimit { get; set; }

        public double DepthIncrement { get; set; }

        public int MinNMeas { get; set; }

        public double StartDepth { get; set; }

        /// <summary>
        /// Whether to tie CI data to MWD references during processing.
        /// </summary>
        public bool TieMWD { get; set; }

        /// <summary>
        /// When true, filter checks both Inc and Az differences against IncDiffLimit.
        /// </summary>
        public bool UseAngDiffFilter { get; set; }

        /// <summary>
        /// 1 = Accumulating, 2 = Processed, 3 = Failed
        /// </summary>
        public byte Status { get; set; } = 1;

        public DateTime CreatedDate { get; set; }

        /// <summary>
        /// When results were last calculated for this session.
        /// </summary>
        public DateTime? LastProcessedDate { get; set; }

        /// <summary>
        /// Gates visibility of IFS results for external (third-party) users only.
        /// </summary>
        public bool IsApproved { get; set; } = false;

        public DateTime? ApprovedDate { get; set; }

        public string ApprovedBy { get; set; }

        /// <summary>
        /// Marks that a previously approved session has been invalidated by static-survey changes.
        /// UI shows a "Stale" badge; new IFS syncs are blocked until re-approved.
        /// </summary>
        public bool IsStale { get; set; } = false;

        /// <summary>
        /// True when the run contains at least one Definitive corrected survey.
        /// Not persisted to DB.
        /// </summary>
        [NotMapped]
        public bool HasDefinitive { get; set; }

        public IfsSession()
        {
            Id = Guid.NewGuid();
            CreatedDate = DateTime.UtcNow;
        }
    }
}
