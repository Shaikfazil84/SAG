using Newtonsoft.Json;
using Sperry.MxS.Core.Common.Models;
using Sperry.MxS.Core.Common.Models.ASA;
using Sperry.MxS.Core.Common.Models.DynamicQC;
using Sperry.MxS.Core.Common.Models.RulesEngine;
using Sperry.MxS.Core.Common.Models.Surveys;
using Sperry.MxS.Core.Common.Models.Workbench.AziError;
using System.Collections;
using System.Reflection;

namespace Sperry.MxS.Core.Common.MappingTest
{
    public class MappingTests
    {
        List<string> resourceNames = new List<string>();
        Assembly assembly;
        string tempPath;

        [SetUp]
        public void Setup()
        {
            assembly = Assembly.GetExecutingAssembly();
            resourceNames = assembly.GetManifestResourceNames().ToList();
            tempPath = Path.GetTempPath() + "\\MxSMappingTest";
            if (Directory.Exists(tempPath))
                Directory.Delete(tempPath, true);
            Directory.CreateDirectory(tempPath);
        }

        public T GetInputObject<T>(string resourceName)
        {
            if (resourceName != null)
            {
                using (Stream stream = assembly.GetManifestResourceStream(resourceName))
                {
                    using (StreamReader reader = new StreamReader(stream))
                    {
                        string result = reader.ReadToEnd();
                        return JsonConvert.DeserializeObject<T>(result);
                    }
                }
            }
            return default(T);
        }

        private T GetBaseLine<T>(string resourceName)
        {
            var assembly = Assembly.GetExecutingAssembly();
            if (!string.IsNullOrEmpty(resourceName))
            {
                using (Stream stream = assembly.GetManifestResourceStream(resourceName))
                {
                    using (StreamReader reader = new StreamReader(stream))
                    {
                        string result = reader.ReadToEnd();
                        return JsonConvert.DeserializeObject<T>(result);
                    }
                }
            }
            return default(T);
        }

        #region CorrectedSurveyToSurvey

        [Test]
        public void MapCorrectedSurveyToSurvey_AllData_Test()
        {
            string resourceName = resourceNames.FirstOrDefault(name => name.Contains(".CorrectedSurvey_AllData"));
            CorrectedSurvey correctedSurvey = GetInputObject<CorrectedSurvey>(resourceName);

            Survey survey = correctedSurvey.MapCorrectedSurveyToSurvey();

            Survey baseline = GetBaseLine<Survey>(resourceName.Replace(".Resources.Inputs.CorrectedSurvey", ".Resources.Outputs.CorrectedSurveyToSurvey").Replace(".json", "_baseline.json"));

            bool flag = ObjectComparer.AreEqual(survey, baseline);
            if (!flag)
            {
                File.WriteAllText($@"{tempPath}\{MethodBase.GetCurrentMethod().Name}.json", JsonConvert.SerializeObject(survey, Formatting.Indented));
                Assert.Fail();
            }
            Assert.Pass();
        }

        [Test]
        public void MapCorrectedSurveyToSurvey_List_Test()
        {
            string resourceName = resourceNames.FirstOrDefault(name => name.Contains(".CorrectedSurvey_List"));
            List<CorrectedSurvey> correctedSurvey = GetInputObject<List<CorrectedSurvey>>(resourceName);

            List<Survey> surveys = correctedSurvey.Select(survey => survey.MapCorrectedSurveyToSurvey()).ToList();

            List<Survey> baseline = GetBaseLine<List<Survey>>(resourceName.Replace(".Resources.Inputs.CorrectedSurvey", ".Resources.Outputs.CorrectedSurveyToSurvey").Replace(".json", "_baseline.json"));

            bool flag = ObjectComparer.AreEqual(surveys, baseline);
            if (!flag)
            {
                File.WriteAllText($@"{tempPath}\{MethodBase.GetCurrentMethod().Name}.json", JsonConvert.SerializeObject(surveys, Formatting.Indented));
                Assert.Fail();
            }
            Assert.Pass();
        }

        [Test]
        public void MapCorrectedSurveyToSurvey_Default_Test()
        {
            string resourceName = resourceNames.FirstOrDefault(name => name.Contains(".CorrectedSurvey_Default"));
            CorrectedSurvey correctedSurvey = GetInputObject<CorrectedSurvey>(resourceName);

            Survey survey = correctedSurvey.MapCorrectedSurveyToSurvey();

            Survey baseline = GetBaseLine<Survey>(resourceName.Replace(".Resources.Inputs.CorrectedSurvey", ".Resources.Outputs.CorrectedSurveyToSurvey").Replace(".json", "_baseline.json"));

            bool flag = ObjectComparer.AreEqual<Survey>(survey, baseline);
            if (!flag)
            {
                File.WriteAllText($@"{tempPath}\{MethodBase.GetCurrentMethod().Name}.json", JsonConvert.SerializeObject(survey, Formatting.Indented));
                Assert.Fail();
            }
            Assert.Pass();
        }

        #endregion

        #region CorrectedSurveyToPlanSurvey 2 Failed

        [Test]
        public void MapCorrectedSurveyToPlanSurvey_AllData_Test()
        {
            string resourceName = resourceNames.FirstOrDefault(name => name.Contains(".CorrectedSurvey_AllData"));
            CorrectedSurvey input = GetInputObject<CorrectedSurvey>(resourceName);

            PlanSurvey response = input.MapCorrectedSurveyToPlanSurvey();

            PlanSurvey baseline = GetBaseLine<PlanSurvey>(resourceName.Replace(".Resources.Inputs.CorrectedSurvey", ".Resources.Outputs.CorrectedSurveyToPlanSurvey").Replace(".json", "_baseline.json"));

            bool flag = ObjectComparer.AreEqual(response, baseline);
            if (!flag)
            {
                File.WriteAllText($@"{tempPath}\{MethodBase.GetCurrentMethod().Name}.json", JsonConvert.SerializeObject(response, Formatting.Indented));
                Assert.Fail();
            }
            Assert.Pass();
        }

        [Test]
        public void MapCorrectedSurveyToPlanSurvey_Default_Test()
        {
            string resourceName = resourceNames.FirstOrDefault(name => name.Contains(".CorrectedSurvey_Default"));
            CorrectedSurvey input = GetInputObject<CorrectedSurvey>(resourceName);

            PlanSurvey response = input.MapCorrectedSurveyToPlanSurvey();

            PlanSurvey baseline = GetBaseLine<PlanSurvey>(resourceName.Replace(".Resources.Inputs.CorrectedSurvey", ".Resources.Outputs.CorrectedSurveyToPlanSurvey").Replace(".json", "_baseline.json"));

            bool flag = ObjectComparer.AreEqual(response, baseline);
            if (!flag)
            {
                File.WriteAllText($@"{tempPath}\{MethodBase.GetCurrentMethod().Name}.json", JsonConvert.SerializeObject(response, Formatting.Indented));
                Assert.Fail();
            }
            Assert.Pass();
        }

        [Test]
        public void MapCorrectedSurveyToPlanSurvey_List_Test()
        {
            string resourceName = resourceNames.FirstOrDefault(name => name.Contains(".CorrectedSurvey_List"));
            List<CorrectedSurvey> input = GetInputObject<List<CorrectedSurvey>>(resourceName);

            List<PlanSurvey> response = input.Select(survey => survey.MapCorrectedSurveyToPlanSurvey()).ToList();

            List<PlanSurvey> baseline = GetBaseLine<List<PlanSurvey>>(resourceName.Replace(".Resources.Inputs.CorrectedSurvey", ".Resources.Outputs.CorrectedSurveyToPlanSurvey").Replace(".json", "_baseline.json"));

            bool flag = ObjectComparer.AreEqual(response, baseline);
            if (!flag)
            {
                File.WriteAllText($@"{tempPath}\{MethodBase.GetCurrentMethod().Name}.json", JsonConvert.SerializeObject(response, Formatting.Indented));
                Assert.Fail();
            }
            Assert.Pass();
        }

        #endregion

        #region CorrectedSurveyToAziErrorInput

        [Test]
        public void MapCorrectedSurveyToAziErrorInput_Default_Test()
        {
            string resourceName = resourceNames.FirstOrDefault(name => name.Contains(".CorrectedSurvey_Default"));
            CorrectedSurvey input = GetInputObject<CorrectedSurvey>(resourceName);

            AziErrorInput response = input.MapCorrectedSurveyToAziErrorInput();

            AziErrorInput baseline = GetBaseLine<AziErrorInput>(resourceName.Replace(".Resources.Inputs.CorrectedSurvey", ".Resources.Outputs.CorrectedSurveyToAziErrorInput").Replace(".json", "_baseline.json"));

            bool flag = ObjectComparer.AreEqual(response, baseline);
            if (!flag)
            {
                File.WriteAllText($@"{tempPath}\{MethodBase.GetCurrentMethod().Name}.json", JsonConvert.SerializeObject(response, Formatting.Indented));
                Assert.Fail();
            }
            Assert.Pass();
        }

        [Test]
        public void MapCorrectedSurveyToAziErrorInput_AllData_Test()
        {
            string resourceName = resourceNames.FirstOrDefault(name => name.Contains(".CorrectedSurvey_AllData"));
            CorrectedSurvey input = GetInputObject<CorrectedSurvey>(resourceName);

            AziErrorInput response = input.MapCorrectedSurveyToAziErrorInput();

            AziErrorInput baseline = GetBaseLine<AziErrorInput>(resourceName.Replace(".Resources.Inputs.CorrectedSurvey", ".Resources.Outputs.CorrectedSurveyToAziErrorInput").Replace(".json", "_baseline.json"));

            bool flag = ObjectComparer.AreEqual(response, baseline);
            if (!flag)
            {
                File.WriteAllText($@"{tempPath}\{MethodBase.GetCurrentMethod().Name}.json", JsonConvert.SerializeObject(response, Formatting.Indented));
                Assert.Fail();
            }
            Assert.Pass();
        }

        [Test]
        public void MapCorrectedSurveyToAziErrorInput_List_Test()
        {
            string resourceName = resourceNames.FirstOrDefault(name => name.Contains(".CorrectedSurvey_List"));
            List<CorrectedSurvey> input = GetInputObject<List<CorrectedSurvey>>(resourceName);

            List<AziErrorInput> response = input.Select(i => i.MapCorrectedSurveyToAziErrorInput()).ToList();

            List<AziErrorInput> baseline = GetBaseLine<List<AziErrorInput>>(resourceName.Replace(".Resources.Inputs.CorrectedSurvey", ".Resources.Outputs.CorrectedSurveyToAziErrorInput").Replace(".json", "_baseline.json"));

            bool flag = ObjectComparer.AreEqual(response, baseline);
            if (!flag)
            {
                File.WriteAllText($@"{tempPath}\{MethodBase.GetCurrentMethod().Name}.json", JsonConvert.SerializeObject(response, Formatting.Indented));
                Assert.Fail();
            }
            Assert.Pass();
        }

        #endregion

        #region CorrectedSurveyToDynamicQCSurveyInput

        [Test]
        public void MapCorrectedSurveyToDynamicQCSurveyInput_Default_Test()
        {
            string resourceName = resourceNames.FirstOrDefault(name => name.Contains(".CorrectedSurvey_Default"));
            CorrectedSurvey input = GetInputObject<CorrectedSurvey>(resourceName);

            DynamicQCSurveyInput response = input.MapCorrectedSurveyToDQCSurveyInput();

            DynamicQCSurveyInput baseline = GetBaseLine<DynamicQCSurveyInput>(resourceName.Replace(".Resources.Inputs.CorrectedSurvey", ".Resources.Outputs.CorrectedSurveyToDQCSurveyInput").Replace(".json", "_baseline.json"));

            bool flag = ObjectComparer.AreEqual(response, baseline);
            if (!flag)
            {
                File.WriteAllText($@"{tempPath}\{MethodBase.GetCurrentMethod().Name}.json", JsonConvert.SerializeObject(response, Formatting.Indented));
                Assert.Fail();
            }
            Assert.Pass();
        }

        [Test]
        public void MapCorrectedSurveyToDynamicQCSurveyInput_AllData_Test()
        {
            string resourceName = resourceNames.FirstOrDefault(name => name.Contains(".CorrectedSurvey_AllData"));
            CorrectedSurvey input = GetInputObject<CorrectedSurvey>(resourceName);

            DynamicQCSurveyInput response = input.MapCorrectedSurveyToDQCSurveyInput();

            DynamicQCSurveyInput baseline = GetBaseLine<DynamicQCSurveyInput>(resourceName.Replace(".Resources.Inputs.CorrectedSurvey", ".Resources.Outputs.CorrectedSurveyToDQCSurveyInput").Replace(".json", "_baseline.json"));

            bool flag = ObjectComparer.AreEqual(response, baseline);
            if (!flag)
            {
                File.WriteAllText($@"{tempPath}\{MethodBase.GetCurrentMethod().Name}.json", JsonConvert.SerializeObject(response, Formatting.Indented));
                Assert.Fail();
            }
            Assert.Pass();
        }

        [Test]
        public void MapCorrectedSurveyToDynamicQCSurveyInput_List_Test()
        {
            string resourceName = resourceNames.FirstOrDefault(name => name.Contains(".CorrectedSurvey_List"));
            List<CorrectedSurvey> input = GetInputObject<List<CorrectedSurvey>>(resourceName);

            List<DynamicQCSurveyInput> response = input.Select(i => i.MapCorrectedSurveyToDQCSurveyInput()).ToList();

            List<DynamicQCSurveyInput> baseline = GetBaseLine<List<DynamicQCSurveyInput>>(resourceName.Replace(".Resources.Inputs.CorrectedSurvey", ".Resources.Outputs.CorrectedSurveyToDQCSurveyInput").Replace(".json", "_baseline.json"));

            bool flag = ObjectComparer.AreEqual(response, baseline);
            if (!flag)
            {
                File.WriteAllText($@"{tempPath}\{MethodBase.GetCurrentMethod().Name}.json", JsonConvert.SerializeObject(response, Formatting.Indented));
                Assert.Fail();
            }
            Assert.Pass();
        }

        #endregion

        #region RuleSetResponseToMxSRuleSetResponse

        [Test]
        public void MapRuleSetResponseToMxSRuleSetResponse_WithAllData_Test()
        {
            string resourceName = resourceNames.FirstOrDefault(name => name.Contains(".RuleSetResponse_WithAllData"));
            RuleSetResponse rule = GetInputObject<RuleSetResponse>(resourceName);

            MaxSurveyRuleSetResponse response = rule.MapRuleSetToMxSRuleSetResponse();

            MaxSurveyRuleSetResponse baseline = GetBaseLine<MaxSurveyRuleSetResponse>(resourceName.Replace(".Resources.Inputs.RuleSetResponse", ".Resources.Outputs.RuleSetResponseToMxSRuleSetResponse").Replace(".json", "_baseline.json"));

            bool flag = ObjectComparer.AreEqual(response, baseline);
            if (!flag)
            {
                File.WriteAllText($@"{tempPath}\{MethodBase.GetCurrentMethod().Name}.json", JsonConvert.SerializeObject(response, Formatting.Indented));
                Assert.Fail();
            }
            Assert.Pass();
        }

        [Test]
        public void MapRuleSetResponseToMxSRuleSetResponse_Default_Test()
        {
            string resourceName = resourceNames.FirstOrDefault(name => name.Contains(".RuleSetResponse_Default"));
            RuleSetResponse rule = GetInputObject<RuleSetResponse>(resourceName);

            MaxSurveyRuleSetResponse response = rule.MapRuleSetToMxSRuleSetResponse();

            MaxSurveyRuleSetResponse baseline = GetBaseLine<MaxSurveyRuleSetResponse>(resourceName.Replace(".Resources.Inputs.RuleSetResponse", ".Resources.Outputs.RuleSetResponseToMxSRuleSetResponse").Replace(".json", "_baseline.json"));

            bool flag = ObjectComparer.AreEqual(response, baseline);
            if (!flag)
            {
                File.WriteAllText($@"{tempPath}\{MethodBase.GetCurrentMethod().Name}.json", JsonConvert.SerializeObject(response, Formatting.Indented));
                Assert.Fail();
            }
            Assert.Pass();
        }
        #endregion

        #region PlanSurveyToCorrectedSurvey

        [Test]
        public void MapPlanSurveyToCorrectedSurvey_AllData_Test()
        {
            string resourceName = resourceNames.FirstOrDefault(name => name.Contains(".PlanSurvey_AllData"));
            PlanSurvey input = GetInputObject<PlanSurvey>(resourceName);

            CorrectedSurvey response = input.MapPlanSurveyToCorrectedSurvey();

            CorrectedSurvey baseline = GetBaseLine<CorrectedSurvey>(resourceName.Replace(".Resources.Inputs.PlanSurvey", ".Resources.Outputs.PlanSurveyToCorrectedSurvey").Replace(".json", "_baseline.json"));

            bool flag = ObjectComparer.AreEqual(response, baseline);
            if (!flag)
            {
                File.WriteAllText($@"{tempPath}\{MethodBase.GetCurrentMethod().Name}.json", JsonConvert.SerializeObject(response, Formatting.Indented));
                Assert.Fail();
            }
            Assert.Pass();
        }

        [Test]
        public void MapPlanSurveyToCorrectedSurvey_Default_Test()
        {
            string resourceName = resourceNames.FirstOrDefault(name => name.Contains(".PlanSurvey_Default"));
            PlanSurvey input = GetInputObject<PlanSurvey>(resourceName);

            CorrectedSurvey response = input.MapPlanSurveyToCorrectedSurvey();

            CorrectedSurvey baseline = GetBaseLine<CorrectedSurvey>(resourceName.Replace(".Resources.Inputs.PlanSurvey", ".Resources.Outputs.PlanSurveyToCorrectedSurvey").Replace(".json", "_baseline.json"));

            bool flag = ObjectComparer.AreEqual(response, baseline);
            if (!flag)
            {
                File.WriteAllText($@"{tempPath}\{MethodBase.GetCurrentMethod().Name}.json", JsonConvert.SerializeObject(response, Formatting.Indented));
                Assert.Fail();
            }
            Assert.Pass();
        }

        [Test]
        public void MapPlanSurveyToCorrectedSurvey_List_Test()
        {
            string resourceName = resourceNames.FirstOrDefault(name => name.Contains(".PlanSurvey_List"));
            List<PlanSurvey> input = GetInputObject<List<PlanSurvey>>(resourceName);

            List<CorrectedSurvey> response = input.Select(survey => survey.MapPlanSurveyToCorrectedSurvey()).ToList();

            List<CorrectedSurvey> baseline = GetBaseLine<List<CorrectedSurvey>>(resourceName.Replace(".Resources.Inputs.PlanSurvey", ".Resources.Outputs.PlanSurveyToCorrectedSurvey").Replace(".json", "_baseline.json"));

            bool flag = ObjectComparer.AreEqual(response, baseline);
            if (!flag)
            {
                File.WriteAllText($@"{tempPath}\{MethodBase.GetCurrentMethod().Name}.json", JsonConvert.SerializeObject(response, Formatting.Indented));
                Assert.Fail();
            }
            Assert.Pass();
        }

        #endregion

        #region PlanSurveyToSurvey

        [Test]
        public void MapPlanSurveyToSurvey_Default_Test()
        {
            string resourceName = resourceNames.FirstOrDefault(name => name.Contains(".PlanSurvey_Default"));
            PlanSurvey input = GetInputObject<PlanSurvey>(resourceName);

            Survey response = input.MapPlanSurveyToSurvey();

            Survey baseline = GetBaseLine<Survey>(resourceName.Replace(".Resources.Inputs.PlanSurvey", ".Resources.Outputs.PlanSurveyToSurvey").Replace(".json", "_baseline.json"));

            bool flag = ObjectComparer.AreEqual(response, baseline);
            if (!flag)
            {
                File.WriteAllText($@"{tempPath}\{MethodBase.GetCurrentMethod().Name}.json", JsonConvert.SerializeObject(response, Formatting.Indented));
                Assert.Fail();
            }
            Assert.Pass();
        }

        [Test]
        public void MapPlanSurveyToSurvey_AllData_Test()
        {
            string resourceName = resourceNames.FirstOrDefault(name => name.Contains(".PlanSurvey_AllData"));
            PlanSurvey input = GetInputObject<PlanSurvey>(resourceName);

            Survey response = input.MapPlanSurveyToSurvey();

            Survey baseline = GetBaseLine<Survey>(resourceName.Replace(".Resources.Inputs.PlanSurvey", ".Resources.Outputs.PlanSurveyToSurvey").Replace(".json", "_baseline.json"));

            bool flag = ObjectComparer.AreEqual(response, baseline);
            if (!flag)
            {
                File.WriteAllText($@"{tempPath}\{MethodBase.GetCurrentMethod().Name}.json", JsonConvert.SerializeObject(response, Formatting.Indented));
                Assert.Fail();
            }
            Assert.Pass();
        }

        [Test]
        public void MapPlanSurveyToSurvey_List_Test()
        {
            string resourceName = resourceNames.FirstOrDefault(name => name.Contains(".PlanSurvey_List"));
            List<PlanSurvey> input = GetInputObject<List<PlanSurvey>>(resourceName);

            List<Survey> response = input.Select(i => i.MapPlanSurveyToSurvey()).ToList();

            List<Survey> baseline = GetBaseLine<List<Survey>>(resourceName.Replace(".Resources.Inputs.PlanSurvey", ".Resources.Outputs.PlanSurveyToSurvey").Replace(".json", "_baseline.json"));

            bool flag = ObjectComparer.AreEqual(response, baseline);
            if (!flag)
            {
                File.WriteAllText($@"{tempPath}\{MethodBase.GetCurrentMethod().Name}.json", JsonConvert.SerializeObject(response, Formatting.Indented));
                Assert.Fail();
            }
            Assert.Pass();
        }
        #endregion

        #region PlanSurveyToAziErrorInput

        [Test]
        public void MapPlanSurveyToAziErrorInput_Default_Test()
        {
            string resourceName = resourceNames.FirstOrDefault(name => name.Contains(".PlanSurvey_Default"));
            PlanSurvey input = GetInputObject<PlanSurvey>(resourceName);

            AziErrorInput response = input.MapPlanSurveyToAziErrorInput();

            AziErrorInput baseline = GetBaseLine<AziErrorInput>(resourceName.Replace(".Resources.Inputs.PlanSurvey", ".Resources.Outputs.PlanSurveyToAziErrorInput").Replace(".json", "_baseline.json"));

            bool flag = ObjectComparer.AreEqual(response, baseline);
            if (!flag)
            {
                File.WriteAllText($@"{tempPath}\{MethodBase.GetCurrentMethod().Name}.json", JsonConvert.SerializeObject(response, Formatting.Indented));
                Assert.Fail();
            }
            Assert.Pass();
        }

        [Test]
        public void MapPlanSurveyToAziErrorInput_AllData_Test()
        {
            string resourceName = resourceNames.FirstOrDefault(name => name.Contains(".PlanSurvey_AllData"));
            PlanSurvey input = GetInputObject<PlanSurvey>(resourceName);

            AziErrorInput response = input.MapPlanSurveyToAziErrorInput();

            AziErrorInput baseline = GetBaseLine<AziErrorInput>(resourceName.Replace(".Resources.Inputs.PlanSurvey", ".Resources.Outputs.PlanSurveyToAziErrorInput").Replace(".json", "_baseline.json"));

            bool flag = ObjectComparer.AreEqual(response, baseline);
            if (!flag)
            {
                File.WriteAllText($@"{tempPath}\{MethodBase.GetCurrentMethod().Name}.json", JsonConvert.SerializeObject(response, Formatting.Indented));
                Assert.Fail();
            }
            Assert.Pass();
        }

        [Test]
        public void MapPlanSurveyToAziErrorInput_List_Test()
        {
            string resourceName = resourceNames.FirstOrDefault(name => name.Contains(".PlanSurvey_List"));
            List<PlanSurvey> input = GetInputObject<List<PlanSurvey>>(resourceName);

            List<AziErrorInput> response = input.Select(i => i.MapPlanSurveyToAziErrorInput()).ToList();

            List<AziErrorInput> baseline = GetBaseLine<List<AziErrorInput>>(resourceName.Replace(".Resources.Inputs.PlanSurvey", ".Resources.Outputs.PlanSurveyToAziErrorInput").Replace(".json", "_baseline.json"));

            bool flag = ObjectComparer.AreEqual(response, baseline);
            if (!flag)
            {
                File.WriteAllText($@"{tempPath}\{MethodBase.GetCurrentMethod().Name}.json", JsonConvert.SerializeObject(response, Formatting.Indented));
                Assert.Fail();
            }
            Assert.Pass();
        }

        #endregion

        #region MaxSurveyRuleToRule

        [Test]
        public void MapMxSRuleToRule_Default_Test()
        {
            string resourceName = resourceNames.FirstOrDefault(name => name.Contains(".MaxSurveyRule_Default"));
            MaxSurveyRule input = GetInputObject<MaxSurveyRule>(resourceName);

            Rule response = input.MapMxSRuleToRule();

            Rule baseline = GetBaseLine<Rule>(resourceName.Replace(".Resources.Inputs.MaxSurveyRule", ".Resources.Outputs.MxSRuleToRule").Replace(".json", "_baseline.json"));

            bool flag = ObjectComparer.AreEqual(response, baseline);
            if (!flag)
            {
                File.WriteAllText($@"{tempPath}\{MethodBase.GetCurrentMethod().Name}.json", JsonConvert.SerializeObject(response, Formatting.Indented));
                Assert.Fail();
            }
            Assert.Pass();
        }

        [Test]
        public void MapMxSRuleToRule_WithAllData_Test()
        {
            string resourceName = resourceNames.FirstOrDefault(name => name.Contains(".MaxSurveyRule_WithAllData"));
            MaxSurveyRule input = GetInputObject<MaxSurveyRule>(resourceName);

            Rule response = input.MapMxSRuleToRule();

            Rule baseline = GetBaseLine<Rule>(resourceName.Replace(".Resources.Inputs.MaxSurveyRule", ".Resources.Outputs.MxSRuleToRule").Replace(".json", "_baseline.json"));

            bool flag = ObjectComparer.AreEqual(response, baseline);
            if (!flag)
            {
                File.WriteAllText($@"{tempPath}\{MethodBase.GetCurrentMethod().Name}.json", JsonConvert.SerializeObject(response, Formatting.Indented));
                Assert.Fail();
            }
            Assert.Pass();
        }
        #endregion

        #region SolutionToAziErrorParameter

        [Test]
        public void MapSolutionToAziErrorParameter_Default_Test()
        {
            string resourceName = resourceNames.FirstOrDefault(name => name.Contains(".Solution_Default"));
            Solution input = GetInputObject<Solution>(resourceName);

            AziErrorParameters response = input.MapSolutionToAziErrorParameters();

            AziErrorParameters baseline = GetBaseLine<AziErrorParameters>(resourceName.Replace(".Resources.Inputs.Solution", ".Resources.Outputs.SolutionToAziErrorParameter").Replace(".json", "_baseline.json"));

            bool flag = ObjectComparer.AreEqual(response, baseline);
            if (!flag)
            {
                File.WriteAllText($@"{tempPath}\{MethodBase.GetCurrentMethod().Name}.json", JsonConvert.SerializeObject(response, Formatting.Indented));
                Assert.Fail();
            }
            Assert.Pass();
        }

        [Test]
        public void MapSolutionToAziErrorParameter_AllData_Test()
        {
            string resourceName = resourceNames.FirstOrDefault(name => name.Contains(".Solution_AllData"));
            Solution input = GetInputObject<Solution>(resourceName);

            AziErrorParameters response = input.MapSolutionToAziErrorParameters();

            AziErrorParameters baseline = GetBaseLine<AziErrorParameters>(resourceName.Replace(".Resources.Inputs.Solution", ".Resources.Outputs.SolutionToAziErrorParameter").Replace(".json", "_baseline.json"));

            bool flag = ObjectComparer.AreEqual(response, baseline);
            if (!flag)
            {
                File.WriteAllText($@"{tempPath}\{MethodBase.GetCurrentMethod().Name}.json", JsonConvert.SerializeObject(response, Formatting.Indented));
                Assert.Fail();
            }
            Assert.Pass();
        }

        [Test]
        public void MapSolutionToAziErrorParameter_List_Test()
        {
            string resourceName = resourceNames.FirstOrDefault(name => name.Contains(".Solution_List"));
            List<Solution> input = GetInputObject<List<Solution>>(resourceName);

            List<AziErrorParameters> response = input.Select(i => i.MapSolutionToAziErrorParameters()).ToList();

            List<AziErrorParameters> baseline = GetBaseLine<List<AziErrorParameters>>(resourceName.Replace(".Resources.Inputs.Solution", ".Resources.Outputs.SolutionToAziErrorParameter").Replace(".json", "_baseline.json"));

            bool flag = ObjectComparer.AreEqual(response, baseline);
            if (!flag)
            {
                File.WriteAllText($@"{tempPath}\{MethodBase.GetCurrentMethod().Name}.json", JsonConvert.SerializeObject(response, Formatting.Indented));
                Assert.Fail();
            }
            Assert.Pass();
        }

        #endregion

        #region SolutionToDynamicQCInputParameters

        [Test]
        public void MapSolutionToDynamicQCInputParameters_Default_Test()
        {
            string resourceName = resourceNames.FirstOrDefault(name => name.Contains(".Solution_Default"));
            Solution input = GetInputObject<Solution>(resourceName);

            DynamicQCInputParameters response = input.MapSolutionToDQCInputParameters();

            DynamicQCInputParameters baseline = GetBaseLine<DynamicQCInputParameters>(resourceName.Replace(".Resources.Inputs.Solution", ".Resources.Outputs.SolutionToDQCInputParameters").Replace(".json", "_baseline.json"));

            bool flag = ObjectComparer.AreEqual(response, baseline);
            if (!flag)
            {
                File.WriteAllText($@"{tempPath}\{MethodBase.GetCurrentMethod().Name}.json", JsonConvert.SerializeObject(response, Formatting.Indented));
                Assert.Fail();
            }
            Assert.Pass();
        }

        [Test]
        public void MapSolutionToDynamicQCInputParameters_AllData_Test()
        {
            string resourceName = resourceNames.FirstOrDefault(name => name.Contains(".Solution_AllData"));
            Solution input = GetInputObject<Solution>(resourceName);

            DynamicQCInputParameters response = input.MapSolutionToDQCInputParameters();

            DynamicQCInputParameters baseline = GetBaseLine<DynamicQCInputParameters>(resourceName.Replace(".Resources.Inputs.Solution", ".Resources.Outputs.SolutionToDQCInputParameters").Replace(".json", "_baseline.json"));

            bool flag = ObjectComparer.AreEqual(response, baseline);
            if (!flag)
            {
                File.WriteAllText($@"{tempPath}\{MethodBase.GetCurrentMethod().Name}.json", JsonConvert.SerializeObject(response, Formatting.Indented));
                Assert.Fail();
            }
            Assert.Pass();
        }

        [Test]
        public void MapSolutionToDynamicQCInputParameters_List_Test()
        {
            string resourceName = resourceNames.FirstOrDefault(name => name.Contains(".Solution_List"));
            List<Solution> input = GetInputObject<List<Solution>>(resourceName);

            List<DynamicQCInputParameters> response = input.Select(i => i.MapSolutionToDQCInputParameters()).ToList();

            List<DynamicQCInputParameters> baseline = GetBaseLine<List<DynamicQCInputParameters>>(resourceName.Replace(".Resources.Inputs.Solution", ".Resources.Outputs.SolutionToDQCInputParameters").Replace(".json", "_baseline.json"));

            bool flag = ObjectComparer.AreEqual(response, baseline);
            if (!flag)
            {
                File.WriteAllText($@"{tempPath}\{MethodBase.GetCurrentMethod().Name}.json", JsonConvert.SerializeObject(response, Formatting.Indented));
                Assert.Fail();
            }
            Assert.Pass();
        }
        #endregion

        #region RawSurveyToSurvey

        [Test]
        public void MapRawSurveyToSurvey_Default_Test()
        {
            string resourceName = resourceNames.FirstOrDefault(name => name.Contains(".RawSurvey_Default"));
            RawSurvey input = GetInputObject<RawSurvey>(resourceName);

            Survey response = input.MapRawSurveyToSurvey();

            Survey baseline = GetBaseLine<Survey>(resourceName.Replace(".Resources.Inputs.RawSurvey", ".Resources.Outputs.RawSurveyToSurvey").Replace(".json", "_baseline.json"));

            bool flag = ObjectComparer.AreEqual(response, baseline);
            if (!flag)
            {
                File.WriteAllText($@"{tempPath}\{MethodBase.GetCurrentMethod().Name}.json", JsonConvert.SerializeObject(response, Formatting.Indented));
                Assert.Fail();
            }
            Assert.Pass();
        }

        [Test]
        public void MapRawSurveyToSurvey_AllData_Test()
        {
            string resourceName = resourceNames.FirstOrDefault(name => name.Contains(".RawSurvey_AllData"));
            RawSurvey input = GetInputObject<RawSurvey>(resourceName);

            Survey response = input.MapRawSurveyToSurvey();

            Survey baseline = GetBaseLine<Survey>(resourceName.Replace(".Resources.Inputs.RawSurvey", ".Resources.Outputs.RawSurveyToSurvey").Replace(".json", "_baseline.json"));

            bool flag = ObjectComparer.AreEqual(response, baseline);
            if (!flag)
            {
                File.WriteAllText($@"{tempPath}\{MethodBase.GetCurrentMethod().Name}.json", JsonConvert.SerializeObject(response, Formatting.Indented));
                Assert.Fail();
            }
            Assert.Pass();
        }

        [Test]
        public void MapRawSurveyToSurvey_List_Test()
        {
            string resourceName = resourceNames.FirstOrDefault(name => name.Contains(".RawSurvey_List"));
            List<RawSurvey> input = GetInputObject<List<RawSurvey>>(resourceName);

            List<Survey> response = input.Select(i => i.MapRawSurveyToSurvey()).ToList();

            List<Survey> baseline = GetBaseLine<List<Survey>>(resourceName.Replace(".Resources.Inputs.RawSurvey", ".Resources.Outputs.RawSurveyToSurvey").Replace(".json", "_baseline.json"));

            bool flag = ObjectComparer.AreEqual(response, baseline);
            if (!flag)
            {
                File.WriteAllText($@"{tempPath}\{MethodBase.GetCurrentMethod().Name}.json", JsonConvert.SerializeObject(response, Formatting.Indented));
                Assert.Fail();
            }
            Assert.Pass();
        }
        #endregion
    }

}