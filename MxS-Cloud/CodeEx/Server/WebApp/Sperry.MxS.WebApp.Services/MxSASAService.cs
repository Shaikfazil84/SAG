using Sperry.MxS.Core.Common.Constants.Routes.DataProvider;
using Sperry.MxS.Core.Common.Enums;
using Sperry.MxS.Core.Common.Helpers;
using Sperry.MxS.Core.Common.Interfaces.IServiceManager;
using Sperry.MxS.Core.Common.Models.ASA;
using Sperry.MxS.Core.Common.Models.Results;
using Sperry.MxS.Core.Common.Models;
using Sperry.MxS.Core.Common.Requests;
using Sperry.MxS.WebApp.Common.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Sperry.MxS.Core.Common.Models.Surveys;
using Sperry.MxS.Core.Common.Constants;

namespace Sperry.MxS.WebApp.Services
{
    public class MxSASAService : IMxSASAService
    {
        private readonly IMxSDataProviderCommunicator _dataProviderCommunicator;
        private readonly IMxSProcessorCommunicator _processorCommunicator;

        public MxSASAService(IMxSDataProviderCommunicator mxSDataProviderServiceBase, IMxSProcessorCommunicator mxSProcessorCommunicator)
        {
            _dataProviderCommunicator = mxSDataProviderServiceBase;
            _processorCommunicator = mxSProcessorCommunicator;
        }

        public ResultObject<Guid> AddASAGlobalPreConditionRule(string accessToken, ASAGlobalPreConditionRule globalPreConditonRule)
        {
            return _dataProviderCommunicator.PostToServer<Guid>($"{DataProviderRouteConstants.AddASAGlobalPreConditionRule}", globalPreConditonRule, accessToken);
        }

        public ResultObject<Guid> AddASAGlobalRule(string accessToken, ASAGlobalRule globalRule)
        {
            return _dataProviderCommunicator.PostToServer<Guid>($"{DataProviderRouteConstants.AddASAGlobalRule}", globalRule, accessToken);
        }

        public ResultObject DeleteASAGlobalPreConditionRule(string accessToken, Guid id)
        {
            return _dataProviderCommunicator.PostToServer<bool>($"{DataProviderRouteConstants.DeleteASAGlobalPreConditionRule}", id, accessToken);
        }

        public ResultObject DeleteASAGlobalRule(string accessToken, Guid id)
        {
            return _dataProviderCommunicator.PostToServer<bool>($"{DataProviderRouteConstants.DeleteASAGlobalRule}", id, accessToken);
        }

        public ResultObject<List<MaxSurveyRule>> GetASAGlobalMandatoryRules(string accessToken)
        {
            return _dataProviderCommunicator.GetServerResponse<List<MaxSurveyRule>>($"{DataProviderRouteConstants.GetASAGlobalMandatoryRules}", accessToken);
        }

        public ResultObject<List<ASAGlobalRule>> GetASAGlobalRules(string accessToken)
        {
            return _dataProviderCommunicator.GetServerResponse<List<ASAGlobalRule>>($"{DataProviderRouteConstants.GetASAGlobalRules}", accessToken);
        }

        public ResultObject<ASAGlobalRule> GetASAGlobalRule(string accessToken, Guid id)
        {
            return _dataProviderCommunicator.PostToServer<ASAGlobalRule>($"{DataProviderRouteConstants.GetASAGlobalRule}", id, accessToken);
        }

        public ResultObject<ASAGlobalPreConditionRule> GetASAPreConditonRule(string accessToken, Guid id)
        {
            return _dataProviderCommunicator.PostToServer<ASAGlobalPreConditionRule>($"{DataProviderRouteConstants.GetASAPreConditonRule}", id, accessToken);
        }

        public ResultObject<List<ASAGlobalPreConditionRule>> GetASAPreConditonRules(string accessToken)
        {
            return _dataProviderCommunicator.GetServerResponse<List<ASAGlobalPreConditionRule>>($"{DataProviderRouteConstants.GetASAPreConditonRules}", accessToken);
        }

        public ResultObject<bool> ResetASASession(string accessToken, ASAReset resetData)
        {
            return _dataProviderCommunicator.PostToServer<bool>($"{DataProviderRouteConstants.ResetASASession}", resetData, accessToken);
        }

        public ResultObject<List<ASAGlobalRule>> GetASAGlobalRulesWithId(string accessToken)
        {
            return _dataProviderCommunicator.GetServerResponse<List<ASAGlobalRule>>($"{DataProviderRouteConstants.GetASAGlobalRulesWithId}", accessToken);
        }

        public ResultObject<List<CorrectedSurvey>> GetASASimulatedSurveys(SimulateSurveysPayload solution)
        {
            return _processorCommunicator.PostToServer<List<CorrectedSurvey>>($"{MxSProcessorEndPointConstants.SimulateRules}", solution, "");
        }

        public ResultObject<string> EquationToUnitConverter(EquationUnit equationUnit)
        {
            return _processorCommunicator.PostToServer<string>($"{MxSProcessorEndPointConstants.EquationToUnitConverter}", equationUnit, "");
        }

        public ResultObject<List<RuleConversionResult>> ConvertRulesForUnitSystem(BulkEquationUnit bulkEquationUnit)
        {
            return _processorCommunicator.PostToServer<List<RuleConversionResult>>($"{MxSProcessorEndPointConstants.ConvertRulesForUnitSystem}", bulkEquationUnit, "");
        }
    }
}
