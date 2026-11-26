using System;

namespace Sperry.MxS.QueryInsite.Server.Domain.Models
{
    /// <summary>
    /// Detailed server validation result
    /// Used for comprehensive connection validation responses
    /// </summary>
    [Serializable]
    public class ServerValidationResult
    {
        /// <summary>
        /// Indicates if the connection is valid
        /// </summary>
        public bool IsValid { get; set; }

        /// <summary>
        /// Server IP address that was validated
        /// </summary>
        public string Server { get; set; }

        /// <summary>
        /// Error message if validation failed
        /// </summary>
        public string ErrorMessage { get; set; }

        /// <summary>
        /// Warning message for non-critical issues
        /// </summary>
        public string WarningMessage { get; set; }

        /// <summary>
        /// Type of error encountered
        /// </summary>
        public string ErrorType { get; set; }

        /// <summary>
        /// When the validation was performed
        /// </summary>
        public DateTime ValidationTime { get; set; } = DateTime.Now;

        /// <summary>
        /// Unit set name from the server (if connected)
        /// </summary>
        public string UnitSetName { get; set; }

        /// <summary>
        /// Number of wells available (if connected)
        /// </summary>
        public int? WellCount { get; set; }
    }
}
