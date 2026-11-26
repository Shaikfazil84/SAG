using System;

namespace Sperry.MxS.CoordSys.Common.Models
{
    /// <summary>
    /// Represents the hierarchical structure of INSITE survey data
    /// </summary>
    [Serializable]
    public class InsiteHierarchy
    {
        public InsiteHierarchy()
        {
        }

        public InsiteHierarchy(string well, string run, string record, string description)
        {
            Well = well;
            Run = run;
            Record = record;
            Description = description;
        }

        /// <summary>
        /// Well name
        /// </summary>
        public string Well { get; set; }

        /// <summary>
        /// Run number
        /// </summary>
        public string Run { get; set; }

        /// <summary>
        /// Record type (e.g., "Survey")
        /// </summary>
        public string Record { get; set; }

        /// <summary>
        /// Survey description (e.g., "Realtime")
        /// </summary>
        public string Description { get; set; }
    }
}
