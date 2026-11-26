using System;

namespace Sperry.MxS.Core.Common.Models
{
    /// <summary>
    /// Represents the hierarchical structure of INSITE survey data
    /// Used to organize surveys by Well, Run, Record, and Description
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
        /// Well name or identifier from INSITE
        /// </summary>
        public string Well { get; set; }

        /// <summary>
        /// Run number from INSITE
        /// </summary>
        public string Run { get; set; }

        /// <summary>
        /// Record type (e.g., "Survey", "Gamma", etc.)
        /// </summary>
        public string Record { get; set; }

        /// <summary>
        /// Survey description or classification (e.g., "Realtime", "Memory", etc.)
        /// </summary>
        public string Description { get; set; }

        public override string ToString()
        {
            return $"Well: {Well}, Run: {Run}, Record: {Record}, Description: {Description}";
        }
    }
}
