namespace Sperry.MxS.Core.Common.Models.Ifs
{
    /// <summary>
    /// Identifies the type of IFS input data row.
    /// Stored as TINYINT in the database.
    /// </summary>
    public enum IfsDataType : byte
    {
        /// <summary>MWD survey station (Depth, Inc, Az)</summary>
        Mwd = 1,

        /// <summary>Continuous Inclination reading (Depth, Inc)</summary>
        ContinuousInclination = 2
    }
}
