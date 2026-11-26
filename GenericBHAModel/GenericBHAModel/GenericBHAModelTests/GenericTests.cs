using System;
using System.Collections;
using System.Text;
using System.Collections.Generic;
using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.IO;

namespace GenericBHAModel.Tests
{
    [TestClass]
    public class GenericTests : TestBase
    {
        [TestMethod]
        public void CalcForce_Default()
        {
            bool failed = false;

            foreach (KeyValuePair<string, ComplexModel> pair in LoadDrillstrings())
            {
                string bhaName = pair.Key;
                string testName = FormatTestName("force", bhaName);
                ComplexModel bm = pair.Value;

                try
                {
                    bm.CalcForce();

                    Result res = new Result(bm);

                    //SaveResults(res, testName);

                    Result exp = results[testName];

                    Assert.AreEqual(exp, res);
                }
                catch (Exception e)
                {
                    TestContext.WriteLine("CalculateForce with {0}, {1}", bhaName, e.Message);
                    failed = true;
                }
            }

            if (failed)
                throw new AssertFailedException();
        }

        [TestMethod]
        public void CalcForce_Misc()
        {
            bool failed = false;

            foreach (KeyValuePair<string, ComplexModel> pair in LoadDrillstrings())
            {
                string bhaName = pair.Key;
                string testName = FormatTestName("force2", bhaName);
                ComplexModel bm = pair.Value;

                try
                {
                    bm.DoglegSeverity = 5;
                    bm.FormationIndex = 5;
                    bm.Toolface = 180;

                    bm.CalcForce();

                    Result res = new Result(bm);

                    //SaveResults(res, testName);

                    Result exp = results[testName];

                    Assert.AreEqual(exp, res);
                }
                catch (Exception e)
                {
                    TestContext.WriteLine("CalculateForce with {0}, {1}", bhaName, e.Message);
                    failed = true;
                }
            }

            if (failed)
                throw new AssertFailedException();
        }

        [TestMethod]
        public void CalcForce_EstTopComp()
        {
            bool failed = false;

            foreach (KeyValuePair<string, ComplexModel> pair in LoadDrillstrings())
            {
                string bhaName = pair.Key;
                string testName = FormatTestName("force_est_true", bhaName);
                ComplexModel bm = pair.Value;

                try
                {
                    bm.IsEstimatingTopComponent = true;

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

        //[TestMethod]
        //public void CalcForce_NotEstTopComp()
        //{
        //    bool failed = false;

        //    foreach (KeyValuePair<string, ComplexModel> pair in LoadDrillstrings())
        //    {
        //        string bhaName = pair.Key;
        //        string testName = FormatTestName("force_est_false", bhaName);
        //        ComplexModel bm = pair.Value;

        //        try
        //        {
        //            bm.IsEstimatingTopComponent = false;
        //            bm.SetTopComponent(0);

        //            bm.CalcForce();

        //            Result res = new Result(bm);

        //             SaveResults(res, testName);

        //            //Result exp = results[testName];

        //            //Assert.AreEqual(exp, res);
        //        }
        //        catch (Exception e)
        //        {
        //            TestContext.WriteLine("CalcForce_EstTopComp_True with {0}, {1}", bhaName, e.Message);
        //            failed = true;
        //        }
        //    }

        //    if (failed)
        //        throw new AssertFailedException();
        //}

        [TestMethod]
        public void CalcEq_Default()
        {
            bool failed = false;


            foreach (KeyValuePair<string, ComplexModel> pair in LoadDrillstrings())
            {
                string bhaName = pair.Key;
                string testName = FormatTestName("eqrate", bhaName);
                ComplexModel bm = pair.Value;

                try
                {
                    bm.CalcEqRate();

                    Result res = new Result(bm);

                     //SaveResults(res, testName);

                    Result exp = results[testName];

                    Assert.AreEqual(exp, res);
                }
                catch (Exception e)
                {
                    TestContext.WriteLine("CalculateForce with {0}, {1}", bhaName, e.Message);
                    failed = true;
                }
            }

            if (failed)
                throw new AssertFailedException();
        }

        [TestMethod]
        public void CalcForm_Default()
        {
            bool failed = false;

            List<string> filter = new List<string>();
            filter.Add("drillstring");
            filter.Add("gp9600edl");
            filter.Add("motor");
            filter.Add("rotary");

            foreach (KeyValuePair<string, ComplexModel> pair in LoadDrillstrings(filter))
            {
                string bhaName = pair.Key;
                string testName = FormatTestName("formindex", bhaName);
                ComplexModel bm = pair.Value;

                try
                {
                    bm.CalcFormIndex();

                    Result res = new Result(bm);

                    //SaveResults(res, testName);

                    Result exp = results[testName];

                    Assert.AreEqual(exp, res);
                }
                catch (Exception e)
                {
                    TestContext.WriteLine("CalculateForce with {0}, {1}", bhaName, e.Message);
                    failed = true;
                }
            }

            if (failed)
                throw new AssertFailedException();
        }

        [TestMethod]
        public void EstTop_BpMotor()
        {
            string bhaName = "bp400_motor";
            ComplexModel bm = LoadDrillstring(bhaName);

            if (bm == null)
                Assert.Fail("{0} is missing!".FormatWith(bhaName));

            bm.EstimateTopComponent();

            Assert.AreEqual(12, bm.BHAComponents.Count, "EstimateTopComponent 12");

            bm.RemoveStabilizer(bm.NumStab - 1);
            bm.SaveBHAConfig();
            bm.EstimateTopComponent();

            Assert.AreEqual(11, bm.BHAComponents.Count, "EstimateTopComponent 11");

            bm.RemoveStabilizer(bm.NumStab - 1);
            bm.SaveBHAConfig();
            bm.EstimateTopComponent();

            Assert.AreEqual(10, bm.BHAComponents.Count, "EstimateTopComponent 10");

            bm.Inclination = 90;
            bm.EstimateTopComponent();

            Assert.AreEqual(8, bm.BHAComponents.Count, "EstimateTopComponent 8");

            bm.RemoveStabilizer(bm.NumStab - 1);
            bm.SaveBHAConfig();
            bm.EstimateTopComponent();

            Assert.AreEqual(7, bm.BHAComponents.Count, "EstimateTopComponent 7");

            bm.GetDrillCollar(bm.NumDC - 1).bitDistance = 46;
            bm.EstimateTopComponent();

            Assert.AreEqual(7, bm.BHAComponents.Count, "EstimateTopComponent 7a");

            bm.RemoveBend(0);
            bm.SaveBHAConfig();
            bm.EstimateTopComponent();

            Assert.AreEqual(5, bm.BHAComponents.Count, "EstimateTopComponent 6");
        }

        [TestMethod]
        public void SimplyUpper_BpDrillstring()
        {
            string bhaName = "bp400_drillstring";
            ComplexModel bm = LoadDrillstring(bhaName);

            if (bm == null)
                Assert.Fail("{0} is missing!".FormatWith(bhaName));

            bm.RemoveStabilizer(bm.NumStab - 1);
            bm.SaveBHAConfig();
            bm.SimplifyUpperCollars();

            DrillCollar dc = bm.GetDrillCollar(bm.NumDC - 1);

            Assert.AreEqual(21, bm.BHAComponents.Count, "Wrong number of BHA items");
            Assert.AreEqual(71.319, dc.bitDistance, "Simp Collar wrong position");
            Assert.AreEqual(0.55069753711201086, dc.OD, "Simp Collar wrong OD");
            Assert.AreEqual(0.260318890196212, dc.ID, "Simp Collar wrong ID");
            Assert.AreEqual(0.28913724537632635, dc.Density, "Simp Collar wrong density");            
        }

        [TestMethod]
        public void ValidateBHA_BpDrillstring()
        {
            string bhaName = "bp400_drillstring";
            ComplexModel bm = LoadDrillstring(bhaName);

            if (bm == null)
                Assert.Fail("{0} is missing!".FormatWith(bhaName));

            List<string> errors, warnings;
            bm.ValidateBHAComponents(out errors, out warnings);
        }
    }
}