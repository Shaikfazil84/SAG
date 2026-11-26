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
    public class GeopilotEdlTests : TestBase
    {
        [TestMethod]
        public void CalcForce_DefaultHou()
        {
            bool failed = false;

            List<string> filter = new List<string>();
            filter.Add("edl");

            foreach (KeyValuePair<string, ComplexModel> pair in LoadDrillstrings(filter))
            {
                string bhaName = pair.Key;
                string testName = FormatTestName("force_edl_default", bhaName);
                ComplexModel bm = pair.Value;

                try
                {
                    bm.ToolType = BHAToolType.GeoPilot;
                    bm.GeoPilot.GeoPilotPosition = bm.GetDrillCollar(1).bitDistance;
                    bm.GeoPilot.IsEDL = true;
                    bm.GeoPilot.UseDefaultFocalToHousing = true;

                    string errMsg = "";
                    bm.GeoPilot.ValidateEDLConfig(out errMsg);

                    bm.CalcForce();

                    Result res = new Result(bm);

                    //SaveResults(res, testName);

                    Result exp = results[testName];

                    Assert.AreEqual(exp, res);
                }
                catch (Exception e)
                {
                    TestContext.WriteLine("CalcForce_EstTopComp_True with {0}, {1}", bhaName, e.Message);
                    failed = true;
                }
            }

            if (failed)
                throw new AssertFailedException();
        }

        [TestMethod]
        public void CalcForce_NonDefaultHou()
        {
            bool failed = false;

            List<string> filter = new List<string>();
            filter.Add("edl");

            foreach (KeyValuePair<string, ComplexModel> pair in LoadDrillstrings(filter))
            {
                string bhaName = pair.Key;
                string testName = FormatTestName("force_edl_nondefault", bhaName);
                ComplexModel bm = pair.Value;

                try
                {
                    bm.ToolType = BHAToolType.GeoPilot;
                    bm.GeoPilot.GeoPilotPosition = bm.GetDrillCollar(1).bitDistance;
                    bm.GeoPilot.IsEDL = true;
                    bm.GeoPilot.UseDefaultFocalToHousing = false;
                    bm.GeoPilot.FocalToHousing = 1.0;

                    string errMsg = "";
                    bool valid = bm.GeoPilot.ValidateEDLConfig(out errMsg);

                    bm.CalcForce();

                    Result res = new Result(bm);

                    //SaveResults(res, testName);

                    Result exp = results[testName];

                    Assert.AreEqual(exp, res);
                }
                catch (Exception e)
                {
                    TestContext.WriteLine("CalcForce_EstTopComp_True with {0}, {1}", bhaName, e.Message);
                    failed = true;
                }
            }

            if (failed)
                throw new AssertFailedException();
        }

        [TestMethod]
        public void GetFocalOffset_Gp7600Edl()
        {
            ComplexModel bm = LoadDrillstring("bp400_gp7600edl");

            bm.ToolType = BHAToolType.GeoPilot;
            bm.GeoPilot.GeoPilotPosition = bm.GetDrillCollar(1).bitDistance;
            bm.GeoPilot.IsEDL = true;
            bm.GeoPilot.UseDefaultFocalToHousing = true;

            string errMsg = "";
            bm.GeoPilot.ValidateEDLConfig(out errMsg);

            double res = bm.GeoPilot.GetFocalOffset();

            Assert.AreEqual(res, 0.956);
        }

        [TestMethod]
        public void GetDefaulHou_Gp7600Edl()
        {
            ComplexModel bm = LoadDrillstring("bp400_gp7600edl");

            bm.ToolType = BHAToolType.GeoPilot;
            bm.GeoPilot.GeoPilotPosition = bm.GetDrillCollar(1).bitDistance;
            bm.GeoPilot.IsEDL = true;

            double res = bm.GeoPilot.GetDefaultFocalToHousing();

            Assert.AreEqual(res, 1.1226666666666667);
        }

        [TestMethod]
        public void Validate_Gp7600Edl_ReturnsTrue()
        {
            string bhaName = "bp400_gp7600edl";
            ComplexModel bm = LoadDrillstring(bhaName);

            if (bm == null)
                Assert.Fail("{0} is missing!".FormatWith(bhaName));

            bm.GeoPilot.GeoPilotPosition = bm.GetDrillCollar(1).bitDistance;
            bm.GeoPilot.IsEDL = true;

            string errMsg;
            bool res = bm.GeoPilot.ValidateEDLConfig(out errMsg);

            Assert.AreEqual(true, res, "Test for valid EDL");
        }

        [TestMethod]
        public void GetEDLPosition_Gp7600Edl()
        {
            var bm = LoadDrillstring("bp400_gp7600edl");

            bm.ToolType = BHAToolType.GeoPilot;
            bm.GeoPilot.GeoPilotPosition = bm.GetDrillCollar(1).bitDistance;
            bm.GeoPilot.IsEDL = true;
            bm.GeoPilot.UseDefaultFocalToHousing = true;

            string errMsg = "";
            bm.GeoPilot.ValidateEDLConfig(out errMsg);
            var b = bm.GeoPilot.ConvertToEDL();

            Assert.IsTrue(b);
            var res = bm.GeoPilot.EdlPadPosition;

            Assert.AreEqual(res, 2.758);
        }

        [TestMethod]
        public void EDLValidateForceCalc()
        {
            var bm = LoadDrillstring("bp400_gp7600edl");

            bm.ToolType = BHAToolType.GeoPilot;
            bm.GeoPilot.GeoPilotPosition = bm.GetDrillCollar(1).bitDistance;
            bm.GeoPilot.IsEDL = true;
            bm.GeoPilot.UseDefaultFocalToHousing = true;

            string errMsg = "";
            bm.GeoPilot.ValidateEDLConfig(out errMsg);
            var b = bm.GeoPilot.ConvertToEDL();

            Assert.IsTrue(b);
            //var stb = bm.GeoPilot.ValidateEDLForceCalc(out errMsg);
            bm.CalcForce();
            Assert.IsTrue(bm.GeoPilot.ValidateEDLForceCalc(out errMsg));

            bm.DoglegSeverity = -5;

            bm.CalcForce();
            Assert.IsFalse(bm.GeoPilot.ValidateEDLForceCalc(out errMsg));

        }
    }
}
