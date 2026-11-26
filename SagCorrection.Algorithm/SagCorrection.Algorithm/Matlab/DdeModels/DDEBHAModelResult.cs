// Vendored from DDEService.Common (DDEService.Common.dll). Result contract for the
// in-process MATLAB DDE force/rate solver. Namespace preserved so consumers are unchanged.
using System.Collections.Generic;
using DDEService.Common;

namespace DDEWebServer.Models
{
    public class DdeBhaModelGeneralResultRow
    {
        public double DistanceFromBit { get; set; }
        public double DeflectionBuild { get; set; }
        public double DeflectionTurn { get; set; }
        public double SlopeBuild { get; set; }
        public double BendingMomentTotal { get; set; }
        public double ShearForceBuild { get; set; }
        public double HoleDiameter { get; set; }
        public double StringOdDeflectionTopOrRight { get; set; }
        public double StringOdDeflectionBottomOrLeft { get; set; }
        public double StringIdDeflectionTopOrRight { get; set; }
        public double StringIdDeflectionBottomOrLeft { get; set; }
    }

    public class DDEBHAModelResult
    {
        public const int Profile_Sample_Size = 5000;
        public double EquilibriumRate { get; set; }
        public double BuildRate { get; set; }
        public double TurnRate { get; set; }
        public double BitAngle { get; set; }
        public double BitAngleToolFace { get; set; }
        public double BitForce { get; set; }
        public double BitForceBuild { get; set; }
        public double BitForceTurn { get; set; }
        public double BitForceAngle { get; set; }
        public double WellboreTangent { get; set; }

        public List<DdeBhaModelGeneralResultRow> DdeBhaModelGeneralResults { get; private set; }

        // TODO: Improve performance
        public DdeBhaModelGeneralResultRow GetRow(double distanceFromBit)
        {
            for (int i = 0; i < DdeBhaModelGeneralResults.Count - 1; i++)
            {
                if (DdeBhaModelGeneralResults[i].DistanceFromBit >= distanceFromBit &&
                    DdeBhaModelGeneralResults[i + 1].DistanceFromBit >= distanceFromBit)
                {
                    return DdeBhaModelGeneralResults[i];
                }
            }

            return null;
        }

        #region Deprecated

        public double[] Deflection { get; set; }
        public double[] DeflectionHz { get; set; }
        public double[] Slope { get; set; }
        public double[] BendingMoment { get; set; }
        public double[] ShearForce { get; set; }

        #endregion

        public List<DDECollar> Sections { get; set; }

        public DDEBHAModelResult() 
        { 
            Sections = new List<DDECollar>();
            DdeBhaModelGeneralResults = new List<DdeBhaModelGeneralResultRow>();
        }

        public int SectionCount => Sections.Count;

        public static double[] GetArrayValue(double[,] source, double factor = 1.0)
        {
            var len = source.GetLength(1);
            var result = new double[len];
            for (int i = 0; i < len; i++)
            {
                result[i] = source[0, i] * factor;
            }
            return result;
        }

        public static double[] GetArrayValueByCol(double[,] source, double factor = 1.0)
        {
            var len = source.GetLength(0);
            var result = new double[len];
            for (int i = 0; i < len; i++)
            {
                result[i] = source[i, 0] * factor;
            }
            return result;
        }
    }
}
