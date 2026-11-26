namespace SagCorrection.Algorithm.Models
{
    /// <summary>
    /// MaxBHA tool type selector, mirroring the old app's <c>ToolType</c> enum (same order).
    /// </summary>
    public enum SagToolType
    {
        MOTOR,
        MOTOR_ROT,
        GEOPILOT,
        EZPILOT,
        VPILOT,
        REGULUS,
        ROTARY,
    }

    /// <summary>Kind of BHA component carried in a <see cref="SagBhaComponent"/>.</summary>
    public enum SagComponentKind
    {
        DrillCollar,
        Stabilizer,
        Bend,
    }

    /// <summary>Stabilizer placement type, mirroring the engine's <c>StbType</c>.</summary>
    public enum SagStabilizerType
    {
        Stabilizer = 0,
        HighSide,
        LowSide,
        Pseudo,
        Wellbore,
    }
}
