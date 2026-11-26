using SagCorrection.Algorithm.Models;

namespace SagCorrection.Algorithm.Calc
{
    /// <summary>Sentinel for missing values, matching the old app's DATA.INVALID / -999.25.</summary>
    internal static class InvalidValue
    {
        public const double Invalid = -999.25;
    }

    /// <summary>
    /// Calculation arguments ported from the old app's <c>SvyCorrArg</c> (calculation-relevant
    /// fields only; well/run/descriptions and DB concerns removed).
    /// </summary>
    internal sealed class EngineArg
    {
        public bool RSS;
        public SagToolType MaxBhaToolType;
        public bool MUtg;
        public double SurveyToBit;
        public double UtDepth;
        public double UtDls;
        public bool CalcHoleSize;
    }

    /// <summary>
    /// Per-station working data ported from the old app's <c>SurveyCorrectionData</c> struct, as a
    /// reference type. <see cref="RawInclination"/> is in radians internally (as in the algorithm).
    /// </summary>
    internal sealed class SurveyPoint
    {
        public double Time;
        public double Depth;
        public double HoleSize;
        public double RawInclination;
        public double Azimuth;
        public double CorrectedInclination;
        public double DeltaInclination;
        public double Toolface;
        public double GPToolface;
        public double GPDeflection;
        public double DLS;
        public double TVD1;
        public double TVD2;
        public int SurveySource;
        public int SagResult;
    }

    /// <summary>Ported from the old app's <c>SurveyCorrectionDlsType</c>.</summary>
    internal struct SurveyDlsInfo
    {
        public double DistBitSS;
        public double SSIncl;
        public double SSMD;
        public double StbMD;
        public double BitMD;
        public double StbIncl1;
        public double StbMD1;
        public double StbIncl2;
        public double StbMD2;
        public double BitIncl1;
        public double BitMD1;
        public double BitIncl2;
        public double BitMD2;
        public double TF;
        public double DF;
    }
}
