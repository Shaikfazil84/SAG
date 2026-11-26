using System;
using System.Collections.Generic;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Sag_Correction_MaxBHA;
using GenericBHAModel;
using Halliburton.INSITE.ClassAdi;

namespace SagCorrectionTest
{
    [TestClass]
    public class SagCorrectionCalcTest
    {
        private static SurveyCorrectionCalc _calc;
        private static ComplexModel _model;
        private static AdiDB _db;


        [ClassInitialize]
        public static void SagCorrectionCalcTestInitialize(TestContext context)
        {
            
            _db = new AdiDB();
            _db.Initialize();
            _model = new ComplexModel();
            _calc = new SurveyCorrectionCalc(_db, _model, 0);
            SvyCorrArg arg = new SvyCorrArg()
            {
                well = "SagTestWell",
                run = 100,
                descInput = "Original",
                descOutput = "TestSag"
            };
            _calc.arg = arg;
            _calc.surveyList = new List<SurveyCorrectionData>();
        }

        [TestMethod]
        public void TestConnection()
        {
            Assert.IsTrue(_db.IsConnected());
        }

        [TestMethod]
        public void SaveSurveyTest()
        {
            CreateSurvey();

            SurveyCorrectionData data = new SurveyCorrectionData()
            {
                Depth = 1000,
                RawInclination = 0,
                DeltaInclination = 1,
                CorrectedInclination = 1,
                Azimuth = 100,
                DLS = 1
            };

            _calc.surveyList.Add(data);
            string msg;
            bool b = _calc.SaveSurvey(out msg);
            Assert.IsTrue(b, msg);

            double gx, gy, gz;

            ReadSurvey(data.Depth, out gx, out gy, out gz);
            Assert.AreEqual(gx, 100, 0.001, msg);
            Assert.AreEqual(gy, 100, 0.001, msg);
            Assert.AreEqual(gz, 100, 0.001, msg);
        }

        private void CreateSurvey()
        {
            AdiDataSet ds = new AdiDataSet(_db, Constants.SurveyRecord.Survey, "Original",
                    AdiRecord.OpenMode.Write | AdiRecord.OpenMode.Create | AdiRecord.OpenMode.Shared | AdiRecord.OpenMode.DepthIndex,
                    true, false);
            List<string> vars = new List<string>()
            {
                "Depth",
                "Gx",
                "Gy",
                "Gz"
            };
            ds.SetVariables(vars);
            ds.Well = _calc.arg.well;
            ds.Run = _calc.arg.run.ToString();
            if (ds.Open())
            {
                ds.SetValue(0, 0, 1000);
                ds.SetValue(1, 0, 100);
                ds.SetValue(2, 0, 100);
                ds.SetValue(3, 0, 100);
                ds.Write();

                ds.Dispose();
            }

        }

        private void ReadSurvey(double depth, out double gx, out double gy, out double gz)
        {
            gx = gy = gz = 0;
    
            AdiDataSet ds = new AdiDataSet(_db, Constants.SurveyRecord.Survey, _calc.arg.descOutput,
               AdiRecord.OpenMode.Read | AdiRecord.OpenMode.Shared | AdiRecord.OpenMode.DepthIndex, true, false);

            List<string> vars = new List<string>()
            {
                "Gx",
                "Gy",
                "Gz"
            };
            ds.SetVariables(vars);
            ds.Well = _calc.arg.well;
            ds.Run = _calc.arg.run.ToString();
            if (ds.Open())
            {
                if (ds.ReadAtDepth(depth))
                {
                    ds.GetValue(0, 0, ref gx);
                    ds.GetValue(1, 0, ref gy);
                    ds.GetValue(2, 0, ref gz);
                }
                ds.Dispose();
            }

        }

        [ClassCleanup]
        public static void SagCorrectionCalcTestCleanUp()
        {
            if (_db.IsConnected())
            {
                DeleteTestData();
                _db.Dispose();
            }
        }

        private static void DeleteTestData()
        {
            using (AdiBasePrimaryKey testWellSearch = new AdiBasePrimaryKey())
            {
                testWellSearch.Well = "SagTestWell";
                List<AdiBasePrimaryKey> testDatasets = _db.QueryPKMatches(testWellSearch);
                if (testDatasets != null)
                {
                    foreach (AdiBasePrimaryKey testDataset in testDatasets)
                    {
                        _db.DeleteDataSet(testDataset);
                    }
                }
            }
        }
    }
}
