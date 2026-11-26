using System;
using System.Collections.Generic;
using GenericBHAModel;
using Sperry.Geometry.Models;

namespace Spery.MxS.SagCorrection.InsiteClient
{
    /// <summary>
    /// Ports the old MaxBHA app's SimplifyModel: collapses the raw drillstring into the reduced
    /// sag model (equivalent-stiffness collars + preserved bends/stabilizers) that the engine
    /// actually uses, so the client produces the same component set as the desktop app.
    /// Operates in place on <see cref="DrillStringData.BaseComponents"/> before the model is built.
    /// </summary>
    internal static class BhaSimplifier
    {
        public static void Simplify(List<BHABaseComponent> bhaComps, bool isEZPilot)
        {
            if (bhaComps == null || bhaComps.Count == 0) return;

            int numStabs = 0;
            foreach (var bc in bhaComps)
                if (bc.ComponentType == BhaComponentBaseType.Stabilizer) numStabs++;

            double bhaLength = 0.0;

            if (numStabs > 0)
            {
                double topStbDist = 0.0;
                foreach (var bc in bhaComps)
                    if (bc.ComponentType == BhaComponentBaseType.Stabilizer && bc.Position > topStbDist)
                        topStbDist = bc.Position;

                for (int i = 0; i < bhaComps.Count; i++)
                {
                    if (bhaComps[i].ComponentType == BhaComponentBaseType.Collar && bhaComps[i].Position > topStbDist)
                    {
                        bhaComps.RemoveAt(i);
                        i--;
                    }
                }

                bhaLength = topStbDist;
            }

            var firstSection = new List<BHABaseComponent>();
            var secondSection = new List<BHABaseComponent>();
            var otherSection = new List<BHABaseComponent>();

            bool complexBegin = false;
            for (int i = bhaComps.Count - 1; i > -1; i--)
            {
                var comp = bhaComps[i];
                if (comp.ComponentType == BhaComponentBaseType.Collar)
                {
                    if (IsComplex(comp) || (isEZPilot && complexBegin))
                    {
                        firstSection.Insert(0, comp);
                        complexBegin = true;
                    }
                    else if (complexBegin == false)
                    {
                        secondSection.Insert(0, comp);
                    }
                }
                else
                {
                    otherSection.Insert(0, comp);
                }
            }

            bhaComps.Clear();

            // First (lower / complex) section.
            if (firstSection.Count > 0)
            {
                if (isEZPilot)
                {
                    // EZPilot: keep complex items unsimplified.
                    foreach (var comp in firstSection)
                        bhaComps.Add(comp);
                }
                else
                {
                    double sumL = 0.0, sumLEI = 0.0, weightedTotalDensity = 0.0, weightedTotalOD = 0.0, youngsMod = 0.0;
                    for (int i = 0; i < firstSection.Count; i++)
                    {
                        var comp = firstSection[i];
                        double length;
                        if (i == firstSection.Count - 1)
                            length = (secondSection.Count > 0 ? secondSection[0].Position : bhaLength) - comp.Position;
                        else
                            length = firstSection[i + 1].Position - comp.Position;

                        sumL += length;
                        youngsMod = comp.NonMagnetic ? MMaterial.E_NONMAG : MMaterial.E_Steel;
                        sumLEI += length / (youngsMod * Math.PI * (Math.Pow(comp.Param0, 4) - Math.Pow(comp.ID, 4)) / 64);
                        weightedTotalDensity += comp.Density * length;
                        weightedTotalOD += comp.Param0 * length;
                    }

                    double I = sumL / MMaterial.E_Steel / sumLEI;
                    double equivalentOD = weightedTotalOD / sumL;
                    double equivalentID = Math.Pow(Math.Pow(equivalentOD, 4) - 64 * I / Math.PI, 0.25);
                    double density = weightedTotalDensity / sumL;

                    bhaComps.Add(new BHABaseComponent
                    {
                        ComponentType = BhaComponentBaseType.Collar,
                        Param0 = equivalentOD,
                        ID = equivalentID,
                        Density = density,
                        Position = 0,
                        NonMagnetic = false,
                        YoungsModulus = youngsMod,
                        Name = "Complex",
                    });
                }
            }

            // Second (upper / plain) section.
            if (secondSection.Count > 0)
            {
                double sumL = 0.0, sumLEI = 0.0, weightedTotalDensity = 0.0, weightedTotalOD = 0.0, youngsMod = 0.0;
                for (int i = 0; i < secondSection.Count; i++)
                {
                    var comp = secondSection[i];
                    if (comp.Name == "Drill Pipe") continue;

                    double length;
                    if (i == secondSection.Count - 1)
                        length = bhaLength - comp.Position;
                    else
                        length = secondSection[i + 1].Position - comp.Position;

                    sumL += length;
                    youngsMod = comp.NonMagnetic ? MMaterial.E_NONMAG : MMaterial.E_Steel;
                    sumLEI += length / (youngsMod * Math.PI * (Math.Pow(comp.Param0, 4) - Math.Pow(comp.ID, 4)) / 64);
                    weightedTotalDensity += comp.Density * length;
                    weightedTotalOD += comp.Param0 * length;
                }

                if (sumL > 0)
                {
                    double I = sumL / MMaterial.E_Steel / sumLEI;
                    double equivalentOD = weightedTotalOD / sumL;
                    double equivalentID = Math.Pow(Math.Pow(equivalentOD, 4) - 64 * I / Math.PI, 0.25);
                    double density = weightedTotalDensity / sumL;

                    bhaComps.Add(new BHABaseComponent
                    {
                        ComponentType = BhaComponentBaseType.Collar,
                        Param0 = equivalentOD,
                        ID = equivalentID,
                        Density = density,
                        Position = secondSection[0].Position,
                        YoungsModulus = youngsMod,
                        NonMagnetic = false,
                        Name = "Simplified",
                    });
                }
            }

            // Add bends and stabilizers back.
            foreach (var comp in otherSection)
                bhaComps.Add(comp);
        }

        private static bool IsComplex(BHABaseComponent bbc)
        {
            if (bbc.IsComplex) return true;
            return bbc.Name != null &&
                   (bbc.Name.Contains("Mud Motor") || bbc.Name.Contains("SperryDrill Lobe"));
        }
    }
}
