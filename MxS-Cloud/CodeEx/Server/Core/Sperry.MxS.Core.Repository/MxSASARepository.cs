using Microsoft.Extensions.Logging;
using Microsoft.EntityFrameworkCore;
using Sperry.MxS.Core.Common.Interfaces.Repositories;
using Sperry.MxS.Core.Common.Models.Comms;
using Sperry.MxS.Core.Common.Models.ASA;

namespace Sperry.MxS.Core.Repository
{
    public class MxSASARepository : IMxSASARepository
    {
        private readonly ILogger _logger;
        private readonly MxSDatabaseConnectionInfo _mxSDatabaseConnectionInfo;
        private readonly int RETRY_COUNT = 3;
        public MxSASARepository(ILoggerFactory loggerFactory, MxSDatabaseConnectionInfo mxSDatabaseConnectionInfo)
        {
            _logger = loggerFactory.CreateLogger<MxSASARepository>();
            _mxSDatabaseConnectionInfo = mxSDatabaseConnectionInfo;
        }

        public ASAGlobalRule GetASAGlobalRule(Guid id)
        {
            Exception exception = null;
            for (int i = 0; i < RETRY_COUNT; i++)
            {
                try
                {
                    using (MxSDBContext context = new MxSDBContext(_mxSDatabaseConnectionInfo))
                    {
                        return context.ASAGlobalRule.FirstOrDefault(rule => rule.Id.Equals(id));
                    }
                }
                catch (Exception ex)
                {
                    exception = ex;
                    _logger.LogCritical(0, ex, $"Error on Getting {id} ASAGlobalRule");
                }
            }
            if (exception != null)
            {
                throw exception;
            }
            return null;
        }

        public ASAGlobalRule GetASAGlobalRuleByPreConditionId(Guid id)
        {
            Exception exception = null;
            for (int i = 0; i < RETRY_COUNT; i++)
            {
                try
                {
                    using (MxSDBContext context = new MxSDBContext(_mxSDatabaseConnectionInfo))
                    {
                        return context.ASAGlobalRule.Where(rule => rule.PreConditionRuleId.Equals(id)).FirstOrDefault();
                    }
                }
                catch (Exception ex)
                {
                    exception = ex;
                    _logger.LogCritical(0, ex, $"Error on Getting {id} Get ASAGlobalRuleByPreConditionId");
                }
            }
            if (exception != null)
            {
                throw exception;
            }
            return null;
        }

        public ASAGlobalPreConditionRule GetASAGlobalPreConditionRule(Guid id)
        {
            Exception exception = null;
            for (int i = 0; i < RETRY_COUNT; i++)
            {
                try
                {
                    using (MxSDBContext context = new MxSDBContext(_mxSDatabaseConnectionInfo))
                    {
                        return context.ASAGlobalPreConditionRule.Where(rule => rule.Id.Equals(id)).FirstOrDefault();
                    }
                }
                catch (Exception ex)
                {
                    exception = ex;
                    _logger.LogCritical(0, ex, $"Error on Getting {id} ASAGlobalPreConditionRule");
                }
            }
            if (exception != null)
            {
                throw exception;
            }
            return null;
        }

        public List<ASAGlobalRule> GetAllASAGlobalRules()
        {
            Exception exception = null;
            for (int i = 0; i < RETRY_COUNT; i++)
            {
                try
                {
                    using (MxSDBContext context = new MxSDBContext(_mxSDatabaseConnectionInfo))
                    {
                        return context.ASAGlobalRule.ToList();
                    }
                }
                catch (Exception ex)
                {
                    exception = ex;
                    _logger.LogCritical(0, ex, "Error on Getting All ASAGlobalRules");
                }
            }
            if (exception != null)
            {
                throw exception;
            }
            return null;
        }

        public List<ASAGlobalPreConditionRule> GetAllASAGlobalPreConditionRules()
        {
            Exception exception = null;
            for (int i = 0; i < RETRY_COUNT; i++)
            {
                try
                {
                    using (MxSDBContext context = new MxSDBContext(_mxSDatabaseConnectionInfo))
                    {
                        return context.ASAGlobalPreConditionRule.ToList();
                    }
                }
                catch (Exception ex)
                {
                    exception = ex;
                    _logger.LogCritical(0, ex, "Error on Getting ASAGlobalPreConditionRules");
                }
            }
            if (exception != null)
            {
                throw exception;
            }
            return null;
        }

        public bool AddASAGlobalRule(ASAGlobalRule globalRule, bool updateASA = false)
        {
            Exception exception = null;
            for (int i = 0; i < RETRY_COUNT; i++)
            {
                try
                {
                    using (MxSDBContext context = new MxSDBContext(_mxSDatabaseConnectionInfo))
                    {
                        ASAGlobalRule? existingRule = context.ASAGlobalRule.Where(ruleId => ruleId.Id.Equals(globalRule.Id)).FirstOrDefault();
                        if (updateASA)
                        {
                            context.ASAGlobalRule.Update(globalRule);
                        }
                        else if (existingRule == null)
                        {
                            globalRule.PreConditionRuleId = globalRule.ASAGlobalPreConditionRule?.Id;
                            globalRule.ASAGlobalPreConditionRule = null;
                            context.ASAGlobalRule.Add(globalRule);
                        }
                        else
                        {
                            context.ASAGlobalRule.Update(globalRule);
                        }
                        int rowsAffected = context.SaveChanges();
                        return rowsAffected > 0;
                    }
                }
                catch (Exception ex)
                {
                    exception = ex;
                    _logger.LogCritical(0, ex, "Error on Adding ASAGlobalRule");
                }
            }
            if (exception != null)
            {
                throw exception;
            }
            return false;
        }

        public bool AddASAGlobalPreConditionRule(ASAGlobalPreConditionRule globalPreConditionRule, bool updateASA = false)
        {
            Exception exception = null;
            for (int i = 0; i < RETRY_COUNT; i++)
            {
                try
                {
                    using (MxSDBContext context = new MxSDBContext(_mxSDatabaseConnectionInfo))
                    {
                        ASAGlobalPreConditionRule? existingRule = context.ASAGlobalPreConditionRule.FirstOrDefault(ruleId => ruleId.Id.Equals(globalPreConditionRule.Id));
                        if (updateASA)
                        {
                            context.ASAGlobalPreConditionRule.Update(globalPreConditionRule);
                        }
                        else if (existingRule == null)
                        {
                            context.ASAGlobalPreConditionRule.Add(globalPreConditionRule);
                        }
                        else
                        {
                            context.ASAGlobalPreConditionRule.Update(globalPreConditionRule);
                        }
                        int rowsAffected = context.SaveChanges();
                        return rowsAffected > 0;
                    }
                }
                catch (Exception ex)
                {
                    exception = ex;
                    _logger.LogCritical(0, ex, "Error on Adding ASAGlobalPreConditionRule");
                }
            }
            if (exception != null)
            {
                throw exception;
            }
            return false;
        }

        public bool DeleteASAGlobalRule(ASAGlobalRule globalRule)
        {
            Exception exception = null;
            for (int i = 0; i < RETRY_COUNT; i++)
            {
                try
                {
                    using (MxSDBContext context = new MxSDBContext(_mxSDatabaseConnectionInfo))
                    {
                        context.ASAGlobalRule.Remove(globalRule);
                        int rowsAffected = context.SaveChanges();
                        bool result = rowsAffected > 0 ? true : false;
                        return result;
                    }
                }
                catch (Exception ex)
                {
                    exception = ex;
                    _logger.LogCritical(0, ex, "Error on Deleting ASAGlobalRule");
                }
            }
            if (exception != null)
            {
                throw exception;
            }
            return false;
        }

        public bool DeleteASAGlobalPreConditionRule(ASAGlobalPreConditionRule globalPreConditionRule)
        {
            Exception exception = null;
            for (int i = 0; i < RETRY_COUNT; i++)
            {
                try
                {
                    using (MxSDBContext context = new MxSDBContext(_mxSDatabaseConnectionInfo))
                    {
                        context.ASAGlobalPreConditionRule.Remove(globalPreConditionRule);
                        int rowsAffected = context.SaveChanges();
                        return rowsAffected > 0;
                    }
                }
                catch (Exception ex)
                {
                    exception = ex;
                    _logger.LogCritical(0, ex, "Error on Deleting ASAGlobalPreConditionRule");
                }
            }
            if (exception != null)
            {
                throw exception;
            }
            return false;
        }
    }
}
