using System.ComponentModel;
using System.Runtime.Serialization;

namespace MaxSurvey.Agent.Common.Enums
{
    /// <summary>
    /// Controls how incoming CI data is persisted to the IfsInput table during the ProcessIfs flow.
    /// </summary>
    [DataContract]
    public enum MxSIfsInputMode
    {
        /// <summary>
        /// Replace the existing CI Data for the session with the new CI Data.
        /// </summary>
        [EnumMember]
        [Description("Replace")]
        Replace,

        /// <summary>
        /// Append the new CI Data to the existing CI Data, skipping duplicate
        /// (DateTime + Depth) records and saving only the unique records.
        /// </summary>
        [EnumMember]
        [Description("Append")]
        Append
    }
}
