using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using System.Xml.Serialization;
using System.IO;
using GenericBHAModel;

namespace GenericBHAModel.Tests
{
    public class Result
    {
        public const double DELTA = 0.00001;

        public CalculationResult calcresult;
        public Profile p = new Profile();
        public List<Stab> stabs = new List<Stab>();
        public double tangent;
        public double bitangle;
        public double dls;
        public double build;
        public double turn;
        public double fi;
        public double HousingForce;
        public bool HousingContact;
        public double WallForce;
        public bool MandrelContact;

        public Result()
        {

        }

        public Result(ComplexModel bm)
        {
            calcresult = bm.CalcResult;
            tangent = bm.WellboreTangentDistance;
            bitangle = bm.BitAngle;

            dls = bm.DoglegSeverity;
            build = bm.BuildRate;
            turn = bm.TurnRate;
            fi = bm.FormationIndex;

            HousingForce = bm.EZPilot.HousingForce;
            HousingContact = bm.EZPilot.HousingContact;
            WallForce = bm.EZPilot.WallForce;
            MandrelContact = bm.EZPilot.MandrelContact;

            if (bm.CalcResult == CalculationResult.Success)
            {
                bm.GetOptionalProfileArray(ChartType.E_DISP, out p.disp);
                bm.GetOptionalProfileArray(ChartType.E_E_STRESS, out p.stress);
                bm.GetOptionalProfileArray(ChartType.E_MOMENT, out p.moment);
                bm.GetOptionalProfileArray(ChartType.E_SHEAR, out p.shear);
                bm.GetOptionalProfileArray(ChartType.E_SLOPE, out p.slope);
            }

            for (int i = 0; i < bm.NumStab; i++)
            {
                Stabilizer stb = bm.GetStablizer(i);
                Stab r = new Stab();
                r.dfb = stb.bitDistance;
                r.force = stb.force;
                r.type = stb.stbType;
                stabs.Add(r);
            }
        }

        public override bool Equals(object obj)
        {
            Result res = obj as Result;

            Assert.IsNotNull(res, "Result is null");
            if (res == null)
                return false;

            Assert.AreEqual(calcresult, res.calcresult, "CalcResult mismatch");
            Assert.AreEqual(p, res.p, "Profile mismatch");
            Assert.AreEqual(stabs.Count, res.stabs.Count, "Stabilizer count mismatch");
            Assert.AreEqual(tangent, res.tangent, DELTA, "Tangent mismatch");
            Assert.AreEqual(bitangle, res.bitangle, DELTA, "BitAngle mismatch");
            Assert.AreEqual(dls, res.dls, DELTA, "DoglegSeverity mismatch");
            Assert.AreEqual(build, res.build, DELTA, "BuildRate mismatch");
            Assert.AreEqual(turn, res.turn, DELTA, "TurnRate mismatch");
            Assert.AreEqual(fi, res.fi, DELTA, "FormationIndex mismatch");
            if (calcresult != res.calcresult ||
                !p.Equals(res.p) ||
                stabs.Count != res.stabs.Count ||
                Math.Abs(tangent - res.tangent) > DELTA ||
                Math.Abs(bitangle - res.bitangle) > DELTA ||
                Math.Abs(dls - res.dls) > DELTA ||
                Math.Abs(fi - res.fi) > DELTA)
                return false;

            Assert.AreEqual(HousingForce, res.HousingForce, DELTA, "EZP HousingForce mismatch");
            Assert.AreEqual(HousingContact, res.HousingContact, "EZP HousingContact mismatch");
            Assert.AreEqual(WallForce, res.WallForce, DELTA, "EZP WallForce mismatch");
            Assert.AreEqual(MandrelContact, res.MandrelContact, "EZP MandrelContact mismatch");
            if (Math.Abs(HousingForce - res.HousingForce) > DELTA ||
                HousingContact != res.HousingContact ||
                Math.Abs(WallForce - res.WallForce) > DELTA ||
                MandrelContact != res.MandrelContact)
                return false;

            for (int i = 0; i < stabs.Count; i++)
            {
                Assert.AreEqual(stabs[i], res.stabs[i], "Stabilizer " + i.ToString() + " mismatch");
                if (!stabs[i].Equals(res.stabs[i]))
                    return false;
            }

            return true;
        }
    }

    public class Profile
    {
        [XmlElement]
        public double[] disp;
        [XmlElement]
        public double[] slope;
        [XmlElement]
        public double[] shear;
        [XmlElement]
        public double[] moment;
        [XmlElement]
        public double[] stress;

        public override bool Equals(object obj)
        {
            Profile p = obj as Profile;
            if (p == null)
                return false;

            if (!areEqual(disp, p.disp) ||
                !areEqual(slope, p.slope) ||
                !areEqual(shear, p.shear) ||
                !areEqual(moment, p.moment) ||
                !areEqual(stress, p.stress))
                return false;

            return true;
        }

        private bool areEqual(double[] a, double[] b)
        {
            if (a == null && b == null)
                return true;

            if ((a != null && b == null) ||
                (a == null && b != null))
                return false;

            if (a.Length != b.Length)
                return false;

            for (int i = 0; i < a.Length; i++)
                if (Math.Abs(a[i] - b[i]) > 0.01)
                    return false;

            return true;
        }
    }

    public class Stab
    {
        public double dfb;
        public double force;
        public StbType type;

        public override bool Equals(object obj)
        {
            Stab s = obj as Stab;
            if (s == null)
                return false;

            if (Math.Abs(dfb - s.dfb) > Result.DELTA ||
                Math.Abs(force - s.force) > 1.0 ||
                type != s.type)
                return false;

            return true;
        }
    }
}
