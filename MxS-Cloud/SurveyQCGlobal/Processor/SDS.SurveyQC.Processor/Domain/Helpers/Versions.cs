namespace SDS.SurveyQC.Processor.Domain.Helpers;

/// <summary>
/// Contains version information for API versioning.
/// </summary>
public static class Versions
{
    /// <summary>
    /// Current API version.
    /// </summary>
    public static readonly Version CurrentVersion = new Version(Strings.CurrentVersion);

    /// <summary>
    /// String representation of API versions.
    /// </summary>
    public static class Strings
    {
        /// <summary>
        /// Current version string.
        /// </summary>
        public const string CurrentVersion = _1_0;

        /// <summary>
        /// Version 1.0.
        /// </summary>
        public const string _1_0 = "1.0";

        /// <summary>
        /// Version 2.0.
        /// </summary>
        public const string _2_0 = "2.0";
    }
}
