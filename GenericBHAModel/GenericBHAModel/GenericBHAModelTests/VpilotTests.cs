using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace GenericBHAModel.Tests
{
    [TestClass]
    public class VpilotTests : TestBase
    {
        [TestMethod]
        public void CalcForce_Vp()
        {
            bool failed = false;

            List<double[]> paramsList = new List<double[]>();
            paramsList.Add(new double[2] { 8000, 0.74 });
            paramsList.Add(new double[2] { 3000, 0.74 });
            paramsList.Add(new double[2] { 3000, 0.40 });
            paramsList.Add(new double[2] { 3000, 2.00 });

            List<string> filter = new List<string>();
            filter.Add("vpilot");

            foreach (KeyValuePair<string, ComplexModel> pair in LoadDrillstrings(filter))
            {
                for (int p = 0; p < paramsList.Count; p++)
                {
                    string bhaName = pair.Key;
                    string testName = FormatTestName("force_vp_" + p, bhaName);
                    ComplexModel bm = pair.Value;

                    try
                    {
                        bm.ToolType = BHAToolType.VPilot;

                        double[] arr = paramsList[p];
                        bm.VPilot.MaxPadForce = arr[0];
                        bm.VPilot.MaxPadExtension = arr[1];
                        bm.VPilot.PadPosition = bm.GetStablizer(1).bitDistance; bm.CalcForce();

                        Result res = new Result(bm);

                        // SaveResults(res, testName);

                        Result exp = results[testName];

                        Assert.AreEqual(exp, res);
                    }
                    catch (Exception e)
                    {
                        TestContext.WriteLine("CalculateForceVp with {0} and param {2}, {1}", bhaName, e.Message, p);
                        failed = true;
                    }
                }
            }

            if (failed)
                throw new AssertFailedException();
        }

        [TestMethod]
        public void CalcEq_Vp()
        {
            bool failed = false;

            List<double[]> paramsList = new List<double[]>();
            paramsList.Add(new double[2] { 8000, 0.74 });
            paramsList.Add(new double[2] { 3000, 0.74 });
            paramsList.Add(new double[2] { 3000, 0.40 });
            paramsList.Add(new double[2] { 3000, 2.00 });

            List<string> filter = new List<string>();
            filter.Add("vpilot");

            foreach (KeyValuePair<string, ComplexModel> pair in LoadDrillstrings(filter))
            {
                for (int p = 0; p < paramsList.Count; p++)
                {
                    string bhaName = pair.Key;
                    string testName = FormatTestName("eqrate_vp_" + p, bhaName);
                    ComplexModel bm = pair.Value;

                    try
                    {
                        bm.ToolType = BHAToolType.VPilot;

                        double[] arr = paramsList[p];
                        bm.VPilot.MaxPadForce = arr[0];
                        bm.VPilot.MaxPadExtension = arr[1];
                        bm.VPilot.PadPosition = bm.GetStablizer(1).bitDistance;

                        bm.CalcEqRate();

                        Result res = new Result(bm);

                        // SaveResults(res, testName);

                        Result exp = results[testName];

                        Assert.AreEqual(exp, res);
                    }
                    catch (Exception e)
                    {
                        TestContext.WriteLine("CalculateForceVp with {0} and param {2}, {1}", bhaName, e.Message, p);
                        failed = true;
                    }
                }
            }

            if (failed)
                throw new AssertFailedException();
        }

        [TestMethod]
        public void ValidatePad_Default()
        {
            string bhaName = "bp400_vpilot";
            ComplexModel bm = LoadDrillstring(bhaName);

            if (bm == null)
                Assert.Fail("{0} is missing!".FormatWith(bhaName));

            bm.AddBend(10, .4);
            bm.SaveBHAConfig();

            Stabilizer stb = bm.GetStablizer(1);
            stb.gauge = 1;

            double maxPad = 0.0;
            Stabilizer pad;
            bool res = bm.ValidatePadThickness(out pad, out maxPad);
            Assert.AreEqual(false, res, "Pad size should throw warning");
            Assert.AreEqual(0.035864863657201505, maxPad, "Max pad value incorrect");

            stb.gauge = maxPad;
            res = bm.ValidatePadThickness(out pad, out maxPad);
            Assert.AreEqual(true, res, "Pad size should not throw warning");
        }

        [TestMethod]
        public void GetVPilotPad_Default()
        {
            string bhaName = "bp400_vpilot";
            ComplexModel bm = LoadDrillstring(bhaName);

            bm.ToolType = BHAToolType.VPilot;
            bm.VPilot.PadPosition = bm.GetStablizer(1).bitDistance;

            Stabilizer pad = bm.VPilot.GetVPilotPad();

            Assert.IsNotNull(pad, "VPilot pad was not found");
            Assert.AreEqual(5.951, pad.bitDistance, "VPilot pad distance wrong");
        }
    }
}
