using Sperry.MxS.DataProvider.Common.Interfaces;
using Sperry.MxS.Core.Common.Interfaces.Repositories;
using Sperry.MxS.Core.Common.Interfaces;
using Sperry.MxS.Core.Common.Models.ASA;
using Sperry.MxS.Core.Common.Models.Results;
using Sperry.MxS.Core.Common.Enums;
using Sperry.MxS.Core.Common.Models;
using Sperry.MxS.DataProvider.Common.Interfaces.ASA;
using Microsoft.Extensions.Logging;

namespace Sperry.MxS.DataProvider.Services
{
    public class MxSASAService : IMxSASAService
    {
        private readonly IMxSASARepository _ASARepository;
        private readonly IMxSWellService _wellService;
        private readonly IMxSAsaRuleEngineProvider _asaRuleEngineProvider;
        private readonly IMxSClientRealtimeservice _clientRealtimeservice;
        private readonly ILogger _logger;

        public MxSASAService(IMxSASARepository ASARepository, IMxSClientRealtimeservice clientRealtimeservice, IMxSWellService wellService, IMxSAsaRuleEngineProvider asaRuleEngineProvider, ILoggerFactory loggerFactory)
        {
            _ASARepository = ASARepository;
            _clientRealtimeservice = clientRealtimeservice;
            _wellService = wellService;
            _asaRuleEngineProvider = asaRuleEngineProvider;
            _logger = loggerFactory.CreateLogger<MxSASAService>();
        }

        public ResultObject<List<ASAGlobalRule>> GetASAGlobalRules()
        {
            ResultObject<List<ASAGlobalRule>> result = new ResultObject<List<ASAGlobalRule>>();
            List<ASAGlobalRule> globalRules = _ASARepository.GetAllASAGlobalRules().ToList();
            if (globalRules.Count != null)
            {
                foreach (var globalRule in globalRules)
                {
                    globalRule.IsValidRule = true;
                }
                result.Data = globalRules;
            }
            else
            {
                string message = "Globalrules are not found";
                result.AddMessage(message);
            }
            return result;
        }
        public ResultObject<List<MaxSurveyRule>> GetASAGlobalMandatoryRules()
        {
            ResultObject<List<MaxSurveyRule>> result = new ResultObject<List<MaxSurveyRule>>();
            List<MaxSurveyRule> maxSurveyRules = new List<MaxSurveyRule>();
            Dictionary<Guid, Guid> preconditionMapIds = new Dictionary<Guid, Guid>();
            List<MaxSurveyPreConditionRule> preconditions = new List<MaxSurveyPreConditionRule>();

            List<ASAGlobalPreConditionRule> globalPreConditionRules = _ASARepository.GetAllASAGlobalPreConditionRules();

            foreach (ASAGlobalPreConditionRule preconditionRule in globalPreConditionRules)
            {
                MaxSurveyPreConditionRule maxSurveyPreConditionRule = new MaxSurveyPreConditionRule(preconditionRule);
                preconditionMapIds.Add(preconditionRule.Id, maxSurveyPreConditionRule.Id);
                maxSurveyPreConditionRule.IsValidRule = true;
                maxSurveyPreConditionRule.IsMandatory = true;
                preconditions.Add(maxSurveyPreConditionRule);
            }

            List<ASAGlobalRule> globalRules = _ASARepository.GetAllASAGlobalRules();

            foreach (ASAGlobalRule globalRule in globalRules)
            {
                if (globalRule.IsMandatory)
                {
                    MaxSurveyRule rule = new MaxSurveyRule(globalRule);
                    rule.IsValidRule = true;
                    if (globalRule.PreConditionRuleId.HasValue && preconditionMapIds.ContainsKey(globalRule.PreConditionRuleId.Value))
                    {
                        rule.PreConditionRule = preconditions.FirstOrDefault(g => g.Id == preconditionMapIds[globalRule.PreConditionRuleId.Value]);
                        rule.PreConditionMapId = rule.PreConditionRule.PreConditionMapId;
                    }
                    else
                    {
                        rule.PreConditionRule = null;
                    }
                    maxSurveyRules.Add(rule);
                }
            }
            result.Data = maxSurveyRules;
            return result;
        }
        public ResultObject<ASAGlobalRule> GetASAGlobalRule(Guid id)
        {
            ResultObject<ASAGlobalRule> result = new ResultObject<ASAGlobalRule>();

            ASAGlobalRule rule = _ASARepository.GetASAGlobalRule(id);
            if (rule != null)
            {
                result.Data = rule;
            }
            else
            {
                string message = $"Id: {id} Not Exist";
                result.AddMessage(message);
            }
            return result;
        }
        public ResultObject<List<ASAGlobalPreConditionRule>> GetASAPreConditonRules()
        {
            ResultObject<List<ASAGlobalPreConditionRule>> result = new ResultObject<List<ASAGlobalPreConditionRule>>();
            List<ASAGlobalPreConditionRule> globalRules = _ASARepository.GetAllASAGlobalPreConditionRules().ToList();
            foreach (ASAGlobalPreConditionRule globalRule in globalRules)
            {
                globalRule.IsValidRule = true;
            }
            result.Data = globalRules;

            return result;
        }
        public ResultObject<ASAGlobalPreConditionRule> GetASAPreConditonRule(Guid id)
        {
            ResultObject<ASAGlobalPreConditionRule> result = new ResultObject<ASAGlobalPreConditionRule>();
            ASAGlobalPreConditionRule rule = _ASARepository.GetASAGlobalPreConditionRule(id);
            if (rule != null)
            {
                result.Data = rule;
            }
            else
            {
                string message = $"Id: {id} Not Exist";
                result.AddError(message);
            }

            return result;
        }
        public ResultObject<Guid> AddASAGlobalRule(ASAGlobalRule globalRule)
        {
            ResultObject<Guid> result = new ResultObject<Guid>();
            bool flag = false;
            string error = string.Empty;
            if (globalRule.PreConditionRuleId == Guid.Empty)
            {
                globalRule.PreConditionRuleId = null;

            }

            if (globalRule.Id == Guid.Empty)
            {
                globalRule.Id = Guid.NewGuid();
                flag = _ASARepository.AddASAGlobalRule(globalRule);
            }
            else
            {
                //This is to get around the common SetState method as we need to update even though its a new template.
                //globalRule.SetState(State.Unchanged);
                //globalRule.SetState(MxSState.Modified);
                flag = _ASARepository.AddASAGlobalRule(globalRule, true);
            }

            if (flag)
            {
                result.Data = globalRule.Id;
                result.AddMessage("ASAGlobalRule Added Successfully");
            }
            else
            {
                var errorMsg = $"Error on adding a global rule {globalRule.RuleName}";
                result.AddError(errorMsg + Environment.NewLine + error);
                return result;

            }
            _clientRealtimeservice.BroadcastAdminUpdate(globalRule.Id, MxSUpdateType.GlobalRules, MxSUpdateActionType.Save);

            return result;
        }
        public ResultObject<Guid> AddASAGlobalPreConditionRule(ASAGlobalPreConditionRule globalPreConditonRule)
        {
            bool flag = false;
            string error = string.Empty;
            ResultObject<Guid> result = new ResultObject<Guid>();

            if (globalPreConditonRule.Id == Guid.Empty)
            {
                globalPreConditonRule.Id = Guid.NewGuid();
                flag = _ASARepository.AddASAGlobalPreConditionRule(globalPreConditonRule);

            }
            else
            {
                flag = _ASARepository.AddASAGlobalPreConditionRule(globalPreConditonRule, true);
            }
            if (flag)
            {
                result.Data = globalPreConditonRule.Id;
                result.AddMessage("globalPreConditonRule Added Successfully");
            }
            else
            {
                var errorMsg = $"Error on adding a global rule {globalPreConditonRule.RuleName}";
                result.AddError(errorMsg + Environment.NewLine + error);
                return result;

            }
            _clientRealtimeservice.BroadcastAdminUpdate(globalPreConditonRule.Id, MxSUpdateType.GlobalPreConditionRules, MxSUpdateActionType.Save);

            return result;
        }
        public ResultObject DeleteASAGlobalRule(Guid id)
        {
            ResultObject result = new ResultObject();
            ASAGlobalRule globalRule = _ASARepository.GetASAGlobalRule(id);
            if (globalRule != null)
            {
                _ASARepository.DeleteASAGlobalRule(globalRule);
                result.AddMessage($"ASAGlobalRule {id} Successfully Deleted");
                _clientRealtimeservice.BroadcastAdminUpdate(globalRule.Id, MxSUpdateType.GlobalRules, MxSUpdateActionType.Delete);
            }
            else
            {
                string message = $"GlobalRule is not found  {id}";
                result.AddError(message);
            }

            return result;
        }
        public ResultObject DeleteASAGlobalPreConditionRule(Guid id)
        {
            ResultObject result = new ResultObject();
            ASAGlobalRule globalRulesCount = _ASARepository.GetASAGlobalRuleByPreConditionId(id);
            if (globalRulesCount != null)
            {
                result.Success = false;
                result.AddMessage("PreCondition Rule is in use and cannot be deleted. ");
                return result;
            }

            ASAGlobalPreConditionRule globalPreConditionRule = _ASARepository.GetASAGlobalPreConditionRule(id);
            if (globalPreConditionRule != null)
            {
                _ASARepository.DeleteASAGlobalPreConditionRule(globalPreConditionRule);
                result.AddMessage($"ASAGlobalPreConditionRule {id} Successfully Deleted");
                _clientRealtimeservice.BroadcastAdminUpdate(globalPreConditionRule.Id, MxSUpdateType.GlobalPreConditionRules, MxSUpdateActionType.Delete);
            }
            else
            {
                string message = $"GlobalPreConditionRule is not found  {id}";
                result.AddError(message);
            }
            return result;
        }
        public ResultObject<List<ASAGlobalRule>> GetAsaGlobalRulesWithId()
        {
            ResultObject<List<ASAGlobalRule>> result = new ResultObject<List<ASAGlobalRule>>();
            List<ASAGlobalRule> globalRules = _ASARepository.GetAllASAGlobalRules().ToList();
            foreach (var globalRule in globalRules)
            {
                //TODO: Swaroop - Need to resolve this
                //globalRule.ResetState();
                globalRule.IsValidRule = true;
            }
            result.Data = globalRules;
            return result;
        }

        public ResultObject<bool> ResetASASession(ASAReset resetData)
        {
            ResultObject<bool> result = new ResultObject<bool>();
            result.Data = false;

            try
            {
                _logger.LogCritical($"ResetASA is called User : {resetData?.Well?.LastEditedBy ?? "Unknown"} - " +
                                    $"Time : {DateTime.UtcNow} - Well Id : {resetData?.WellId} - " +
                                    $"Well Name : {resetData?.Well?.Name ?? "N/A"} - InSite WellId : {resetData?.Well?.InsiteWellId ?? "N/A"}");

                // Retrieve well info
                Well well = null;
                if (resetData.Well != null)
                {
                    well = resetData.Well;
                }
                else if (resetData.NewClient && resetData.WellId != Guid.Empty)
                {
                    well = _wellService.GetWellInfo(resetData.WellId).Data;
                }

                if (well == null)
                {
                    result.AddError("Well not found. Unable to reset ASA session.");
                    _logger.LogCritical($"ResetASA failed : Well not found for WellId : {resetData?.WellId}");
                    return result;
                }

                // Get ASA rule engine
                var asaEngine = _asaRuleEngineProvider.GetRuleEngine(well);
                if (asaEngine == null)
                {
                    result.AddError("ASA Rule Engine could not be initialized for the given well.");
                    _logger.LogCritical($"ResetASA failed : ASA Engine is null for WellId : {well.Id}");
                    return result;
                }

                // Update well properties
                well.ASAMode = resetData.ASAMode;
                well.ASAStatusEnum = MxSASAStatusEnum.NA;

                // Reset the ASA session count
                result.Data = _asaRuleEngineProvider.ResetASASessionCount(well.Id, resetData.ASASessionCount);
                if (result.Data)
                {
                    var sessionManager = asaEngine.SessionManager;
                    well.ASASessionCount = resetData.ASASessionCount;
                    well.ASAPendingSessionCount = sessionManager.ASAPendingSessionCount;

                    // Mark as modified for saving
                    well.State = MxSState.Modified;
                }

                _logger.LogCritical($"ResetASA completed - User : {well?.LastEditedBy ?? "Unknown"} - " +
                                    $"Time : {DateTime.UtcNow} - Well Id : {well?.Id} - " +
                                    $"Well Name : {well?.Name ?? "N/A"} - InSite WellId : {well?.InsiteWellId ?? "N/A"} - " +
                                    $"ASAMode : {resetData?.ASAMode} - ASASessionCount : {resetData?.ASASessionCount}");

                // Save the updated well
                _wellService.SaveWell(well, isOnlyWellUpdate: true, isBroadcast: true);
            }
            catch (Exception ex)
            {
                result.AddException(ex);
                _logger.LogCritical(0, ex, "Error on ResetASASession");
            }

            return result;
        }

    }
}
