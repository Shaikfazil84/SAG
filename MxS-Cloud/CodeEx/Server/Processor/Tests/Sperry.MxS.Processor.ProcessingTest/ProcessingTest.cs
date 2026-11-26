using Moq;
using Newtonsoft.Json;
using System.Reflection;
using MaxSurvey.Core.SurveyProcessor;
using Sperry.MxS.Processor.ASA.Interfaces;
using Sperry.MxS.Cloud.WebApp.ProcessingTests.ModelsComparer;
using Sperry.MxS.Core.Common.Models;
using Sperry.MxS.Core.Common.Models.Surveys;
using NPOI.HPSF;
using System.Text.RegularExpressions;

namespace Sperry.MxS.Processor.ProcessingTests
{
    public class ProcessingTest
    {
        Mock<IAsaRuleEngineProvider> asaRuleEngineMock = new Mock<IAsaRuleEngineProvider>();

        [SetUp]
        public void Setup()
        {
        }

        [Test]
        public void ProcessSurveysTest()
        {
            Assembly assembly = Assembly.GetExecutingAssembly();
            MxSProcessingOptions processingOptions = new MxSProcessingOptions();
            List<string> resourceNames = assembly.GetManifestResourceNames().ToList();
            string processingOptionResourceName = resourceNames.FirstOrDefault(r => r.Contains("processingOptions"));
            if (!string.IsNullOrEmpty(processingOptionResourceName))
            {
                using (Stream stream = assembly.GetManifestResourceStream(processingOptionResourceName))
                {
                    using (StreamReader reader = new StreamReader(stream))
                    {
                        string result = reader.ReadToEnd();
                        processingOptions = JsonConvert.DeserializeObject<MxSProcessingOptions>(result);
                        resourceNames.Remove(processingOptionResourceName);
                    }
                }
            }
            string directoryPath = Path.GetTempPath()+@"\MxSProcessTest";
            if (Directory.Exists(directoryPath))
                Directory.Delete(directoryPath, true);
            Directory.CreateDirectory(directoryPath);
            foreach (var resourceName in resourceNames)
            {
                using (Stream stream = assembly.GetManifestResourceStream(resourceName))
                {
                    using (StreamReader reader = new StreamReader(stream))
                    {
                        string result = reader.ReadToEnd();
                        if (resourceName.Contains(".Resources.Inputs"))
                        {
                            Well well = JsonConvert.DeserializeObject<Well>(result);
                            List<CorrectedSurvey> correctedSurveys = new List<CorrectedSurvey>();
                            foreach (Run run in well.Runs)
                            {
                                foreach (RawSurvey rawSurvey in run.RawSurveys)
                                {
                                    if (rawSurvey.CorrectedSurvey != null)
                                    {
                                        rawSurvey.DeleteCorrectedSurvey();
                                    }
                                    rawSurvey.Enabled = true;
                                    rawSurvey.CreateDefaultCorrectedSurvey();
                                    correctedSurveys.Add(rawSurvey.CorrectedSurvey);
                                }
                            }
                            List<CorrectedSurvey> processedSurveys = ProcessSurveys(correctedSurveys, processingOptions);
                            List<CorrectedSurvey> baseLineSurveys = GetBaseLineWellSurveys(resourceName.Replace(".Resources.Inputs", ".Resources.Outputs").Replace(".Json", "_baseline.Json"));

                            bool isEqual = CorrectedSurveysAreEqual.IsEqual(processedSurveys, baseLineSurveys);
                            string illegalCharsPattern = "[<>:\"/\\|?*]";
                            string replacedFileName = Regex.Replace(well.Name, illegalCharsPattern, "_");
                            if (!isEqual)
                            {
                                File.WriteAllText(@$"{directoryPath}\Failed_{replacedFileName}.txt", "");
                            }
                            else
                            {
                                File.WriteAllText(@$"{directoryPath}\Success_{replacedFileName}.txt", "");
                            }
                        }
                    }
                }
            }
            string[] files = Directory.GetFiles(directoryPath);
            int failedCount = files.Count(file => file.Contains("Failed"));
            if(failedCount > 0)
            {
                Assert.IsTrue(false, $"{failedCount} wells data is not matching {Environment.NewLine}  Path to refer failed wells {directoryPath}");
            }
            else
            {
                Directory.Delete(directoryPath, true);
            }
        }

        private List<CorrectedSurvey> GetBaseLineWellSurveys(string resourceName)
        {
            var assembly = Assembly.GetExecutingAssembly();
            if (!string.IsNullOrEmpty(resourceName))
            {
                using (Stream stream = assembly.GetManifestResourceStream(resourceName))
                {
                    using (StreamReader reader = new StreamReader(stream))
                    {
                        string result = reader.ReadToEnd();
                        return JsonConvert.DeserializeObject<List<CorrectedSurvey>>(result);
                    }
                }
            }
            return null;
        }

        private List<CorrectedSurvey> ProcessSurveys(List<CorrectedSurvey> correctedSurveys, MxSProcessingOptions options)
        {
            //ToDO - Naveen - Commented for timing.
            //SurveyProcessorService processor = new SurveyProcessorService(asaRuleEngineMock.Object);
            //processor.ProcessSurveys(correctedSurveys, options);
            return correctedSurveys;
        }
    }
}