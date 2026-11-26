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
    public class EzpilotTests : TestBase
    {
        [TestMethod]
        public void CalcForce_Ezp()
        {
            bool failed = false;

            List<string> filter = new List<string>();
            filter.Add("ezpilot");

            foreach (KeyValuePair<string, ComplexModel> pair in LoadDrillstrings(filter))
            {
                string bhaName = pair.Key;
                string testName = FormatTestName("force_ezp", bhaName);
                ComplexModel bm = pair.Value;

                try
                {
                    bm.ToolType = BHAToolType.EZPilot;
                    bm.EZPilot.EZPilotType = EZPilotModel.Type.EZP850Mk3;
                    bm.EZPilot.UpperCamSize = 2.5;
                    bm.EZPilot.LowerCamSize = 2.5;
                    bm.EZPilot.HousPadGauge = 8.5;
                    bm.EZPilot.HousPadDist = 36.474;

                    bm.CalcForce();

                    Result res = new Result(bm);

                    // SaveResults(res, testName);

                    Result exp = results[testName];

                    Assert.AreEqual(exp, res);
                }
                catch (Exception e)
                {
                    TestContext.WriteLine("CalculateForceEzp with {0}, {1}", bhaName, e.Message);
                    failed = true;
                }
            }

            if (failed)
                throw new AssertFailedException();
        }

        //[TestMethod]
        //public void CalcEq_Ezp()
        //{
        //    bool failed = false;

        //    List<string> filter = new List<string>();
        //    filter.Add("ezpilot_eqrate");

        //    foreach (KeyValuePair<string, ComplexModel> pair in LoadDrillstrings(filter))
        //    {
        //        string bhaName = pair.Key;
        //        string testName = FormatTestName("eqrate_ezp", bhaName);
        //        ComplexModel bm = pair.Value;

        //        try
        //        {
        //            bm.ToolType = BHAToolType.EZPilot;
        //            bm.EZPilot.EZPilotType = EZPilotModel.Type.EZP850Mk3;
        //            bm.EZPilot.UpperCamSize = 3.75;
        //            bm.EZPilot.LowerCamSize = 3.75;
        //            bm.EZPilot.HousPadGauge = 8.5;
        //            bm.EZPilot.HousPadDist = 19.62;

        //            bm.CalcEqRate();

        //            Result res = new Result(bm);

        //            // SaveResults(res, testName);

        //            Result exp = results[testName];

        //            Assert.AreEqual(exp, res);
        //        }
        //        catch (Exception e)
        //        {
        //            TestContext.WriteLine("CalculateEqRateEzp with {0}, {1}", bhaName, e.Message);
        //            failed = true;
        //        }
        //    }

        //    if (failed)
        //        throw new AssertFailedException();
        //}

        [TestMethod]
        public void CalcForce_Ezp_HousingContact()
        {
            string bhaName = "bp400_ezpilot";
            string testName = FormatTestName("force_ezp_2", bhaName);
            ComplexModel bm = LoadDrillstring(bhaName);

            bm.ToolType = BHAToolType.EZPilot;
            bm.EZPilot.EZPilotType = EZPilotModel.Type.EZP850Mk3;
            bm.EZPilot.UpperCamSize = 2.5;
            bm.EZPilot.LowerCamSize = 2.5;
            bm.EZPilot.HousPadGauge = 8.5;
            bm.EZPilot.HousPadDist = 36.474;

            bm.CalcForce();

            Result res = new Result(bm);
                
            // SaveResults(res, testName);

            Result exp = results[testName];

            Assert.AreEqual(exp, res);
        }

        private RSTModelType GetRstModelType(ComplexModel bm)
        {
            RSTModelType type = RSTModelType.RST_NONE;

            if (bm.NumStab > 3)
            {
                Stabilizer stb1 = bm.GetStablizer(1);
                Stabilizer stb2 = bm.GetStablizer(2);
                Stabilizer stb3 = bm.GetStablizer(3);

                if (bm.HoleSize > 1.0)	//12.25" RST Tool
                {
                    if (!stb1.IsPad())
                    {
                        if (stb2.IsPad() && stb3.IsPad())
                            type = RSTModelType.RST_1225_POINT;
                    }
                    else
                    {
                        if (stb1.IsPad() && stb2.IsPad())
                            type = RSTModelType.RST_1225_PUSH;
                    }
                }
                else
                {
                    if (!stb1.IsPad())
                    {
                        if (stb2.IsPad() && stb3.IsPad())
                            type = RSTModelType.RST_850_MK3LE_POINT;
                    }
                    else
                    {
                        if (stb1.IsPad() && stb2.IsPad())
                            type = RSTModelType.RST_850_MK3LE_PUSH;
                    }
                }
            }

            return type;
        }
    }
}
