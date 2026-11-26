using Org.BouncyCastle.Asn1.Ocsp;
using Sperry.MxS.Core.Common.Helpers;
using Sperry.MxS.Core.Common.Models.Surveys;
using Sperry.MxS.Core.Common.Models;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Sperry.MxS.Processor.ASA.Interfaces;
using Sperry.MxS.Core.Common.Enums;
using Sperry.MxS.Processor.Common.Interfaces;
using DocumentFormat.OpenXml.Office2010.Excel;

namespace Sperry.MxS.Processor.Services
{
    public class MxSASAHelperService : IMxSASAHelperService
    {
        private readonly IASAEngine _asaEngine;
        public MxSASAHelperService(IASAEngine aSAEngine)
        {
            _asaEngine = aSAEngine;
        }

        public List<CorrectedSurvey> SimulateRules(SimulateSurveysPayload simulateData)
        {
            Well clientWell = GZipCompression.DecompressAndDeserialize<Well>(simulateData.CompressedWell);
            Solution _selectedSolution = clientWell.AllSolutions.Find(solution => solution.Id == simulateData.SelectedSolutionId);
            List<CorrectedSurvey> SimulatedSurveys = new List<CorrectedSurvey>();

            if (_selectedSolution != null && _asaEngine != null)
            {
                string errorMessage = "";
                if (!_selectedSolution.ContainsInvalidRules(ref errorMessage))
                {
                    List<CorrectedSurvey> correctedSurveys;

                    if (simulateData.SimulateFromSurvey)
                    {
                        // If SimulateFromSurvey is true, get surveys from the well and filter by IDs
                        correctedSurveys = clientWell.AllCorrectedSurveys.OrderBy(s => s.Depth).ToList();

                        // Filter only if ids provided
                        if (simulateData.CorrectedSurveyIds != null && simulateData.CorrectedSurveyIds.Count > 0)
                        {
                            var idSet = new HashSet<Guid>(simulateData.CorrectedSurveyIds);
                            correctedSurveys = correctedSurveys.Where(s => idSet.Contains(s.Id)).OrderBy(s => s.Depth).ToList();
                            
                            // Handle ShortSurveys separately
                            var selectedShortSurveys = clientWell.AllShortSurveys.Where(s => idSet.Contains(s.Id)).ToList();
                            foreach (var shortSurvey in selectedShortSurveys)
                            {
                                // Create CorrectedSurvey wrapper from ShortSurvey
                                correctedSurveys.Add(new CorrectedSurvey(shortSurvey));
                            }
                            
                            // Re-sort after adding short surveys
                            correctedSurveys = correctedSurveys.OrderBy(s => s.Depth).ToList();
                        }

                        // Check if we have surveys to simulate
                        if (correctedSurveys != null && correctedSurveys.Count > 0)
                        {
                            // Clone the surveys for processing
                            List<CorrectedSurvey> clonedSurveys = DataModelHelper.DeepClone(correctedSurveys).ToList().OrderBy(s => s.Depth).ToList();

                            // Setup rules engine for all solutions in the cloned well
                            foreach (Solution solution in clonedSurveys[0].Run.Well.AllSolutions)
                            {
                                _asaEngine.SetupRulesEngine(solution, true);
                            }

                            foreach (CorrectedSurvey survey in clonedSurveys)
                            {
                                Well well = survey.Run.Well;
                                well.ASAMode = MxSASAModeEnum.Simulation;
                                CorrectedSurvey currentSurvey = survey;
                                var rulesetResponse = _asaEngine.RunRulesEngine(survey.Run?.GetPreviousSurvey(survey, true), ref currentSurvey, ref well);
                                if (rulesetResponse != null)
                                {
                                    currentSurvey.AddMaxSurveyRuleSetResponse(rulesetResponse);
                                }
                            }

                            SimulatedSurveys = new List<CorrectedSurvey>(clonedSurveys);
                            SimulatedSurveys = RemoveReferenceLoop(SimulatedSurveys);

                            // Remove rules engines for all solutions in the cloned well
                            foreach (Solution solution in clientWell.AllSolutions)
                            {
                                _asaEngine.RemoveRulesEngine(solution.Id);
                            }
                        }
                    }
                    else
                    {
                        // If SimulateFromSurvey is false, get surveys from the selected solution
                        if (_selectedSolution.GetCorrectedSurveys().Count > 0)
                        {
                            Solution clonedSolution = DataModelHelper.DeepClone(_selectedSolution);
                            clonedSolution.Id = Guid.NewGuid();
                            clonedSolution.Run.Well.ASAMode = MxSASAModeEnum.Simulation;
                            _asaEngine.SetupRulesEngine(clonedSolution, true);
                            correctedSurveys = clonedSolution.GetCorrectedSurveys().OrderBy(s => s.Depth).ToList();

                            // Clone the surveys for processing
                            List<CorrectedSurvey> clonedSurveys = DataModelHelper.DeepClone(correctedSurveys).ToList().OrderBy(s => s.Depth).ToList();

                            // Setup rules engine for all solutions in the cloned well
                            foreach (Solution solution in clonedSurveys[0].Run.Well.AllSolutions)
                            {
                                _asaEngine.SetupRulesEngine(solution, true);
                            }

                            foreach (CorrectedSurvey survey in clonedSurveys)
                            {
                                Well well = survey.Run.Well;
                                well.ASAMode = MxSASAModeEnum.Simulation;
                                CorrectedSurvey currentSurvey = survey;
                                var rulesetResponse = _asaEngine.RunRulesEngine(survey.Run?.GetPreviousSurvey(survey, true), ref currentSurvey, ref well);
                                if (rulesetResponse != null)
                                {
                                    currentSurvey.AddMaxSurveyRuleSetResponse(rulesetResponse);
                                }
                            }

                            SimulatedSurveys = new List<CorrectedSurvey>(clonedSurveys);
                            SimulatedSurveys = RemoveReferenceLoop(SimulatedSurveys);

                            // Remove rules engines for all solutions in the cloned well
                            foreach (Solution solution in clientWell.AllSolutions)
                            {
                                _asaEngine.RemoveRulesEngine(solution.Id);
                            }
                        }
                    }
                }
            }
            return SimulatedSurveys;
        }
        private List<CorrectedSurvey> RemoveReferenceLoop(List<CorrectedSurvey> processedSurveys)
        {
            foreach (CorrectedSurvey correctedSurvey in processedSurveys)
            {
                correctedSurvey.RawSurvey = null;
                correctedSurvey.Values.ForEach(a => a.CorrectedSurvey = null);
                correctedSurvey.MaxSurveyRuleSetResponse.ForEach(a => a.CorrectedSurvey = null);
                correctedSurvey.UncertaintyValues.ForEach(a => a.CorrectedSurvey = null);
            }
            return processedSurveys;
        }
    }
}
