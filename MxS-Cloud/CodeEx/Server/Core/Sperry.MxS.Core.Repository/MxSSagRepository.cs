using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Sperry.MxS.Core.Common.Interfaces.Repositories;
using Sperry.MxS.Core.Common.Models;
using Sperry.MxS.Core.Common.Models.Comms;
using Sperry.MxS.Core.Common.Models.Results;
using Sperry.MxS.Core.Common.Models.Sag;
using System;
using System.Linq;

namespace Sperry.MxS.Core.Repository
{
    public class MxSSagRepository : IMxSSagRepository
    {
        private readonly ILogger _logger;
        private readonly MxSDatabaseConnectionInfo _mxSDatabaseConnectionInfo;
        private readonly int RETRY_COUNT = 3;

        public MxSSagRepository(ILoggerFactory loggerFactory, MxSDatabaseConnectionInfo mxSDatabaseConnectionInfo)
        {
            _logger = loggerFactory.CreateLogger<MxSSagRepository>();
            _mxSDatabaseConnectionInfo = mxSDatabaseConnectionInfo;
        }

        public ResultObject<SagInput> SaveSagInputs(SagInput input)
        {
            var result = new ResultObject<SagInput>();
            Exception exception = null;

            for (int i = 0; i < RETRY_COUNT; i++)
            {
                try
                {
                    using (MxSDBContext context = new MxSDBContext(_mxSDatabaseConnectionInfo))
                    {
                        using (var transaction = context.Database.BeginTransaction())
                        {
                            // Replace any existing input set for this run (single active set per run).
                            var existing = context.SagInput
                                .Where(s => s.RunId == input.RunId)
                                .ToList();
                            if (existing.Count > 0)
                            {
                                context.SagInput.RemoveRange(existing);
                                context.SaveChanges();
                            }

                            context.SagInput.Add(input);
                            context.SaveChanges();

                            transaction.Commit();
                        }
                    }

                    result.Data = input;
                    _logger.LogInformation("Saved Sag inputs {SagInputId} for run {RunId} ({Components} components, {HoleSections} hole sections)",
                        input.Id, input.RunId, input.Components?.Count ?? 0, input.HoleSections?.Count ?? 0);
                    return result;
                }
                catch (Exception ex)
                {
                    exception = ex;
                    _logger.LogWarning(ex, "SaveSagInputs attempt {Attempt} failed for run {RunId}", i + 1, input.RunId);
                }
            }

            var errorMsg = $"Failed to save Sag inputs after {RETRY_COUNT} attempts";
            result.AddMessageWithException(errorMsg, exception);
            _logger.LogError(exception, errorMsg);
            return result;
        }

        public ResultObject<Well> GetWellByInsiteId(string insiteWellId)
        {
            ResultObject<Well> result = new ResultObject<Well>();
            Exception exception = null;

            for (int i = 0; i < RETRY_COUNT; i++)
            {
                try
                {
                    using (MxSDBContext context = new MxSDBContext(_mxSDatabaseConnectionInfo))
                    {
                        Well well = context.Well
                            .FirstOrDefault(w => w.InsiteWellId == insiteWellId);

                        if (well == null)
                        {
                            result.AddError($"Well with InsiteWellId '{insiteWellId}' not found. Ensure the Send service has run and the well exists in MaxSurvey.");
                            return result;
                        }

                        result.Data = well;
                        return result;
                    }
                }
                catch (Exception ex)
                {
                    exception = ex;
                    _logger.LogWarning(ex, "GetWellByInsiteId attempt {Attempt} failed for '{InsiteWellId}'", i + 1, insiteWellId);
                }
            }

            string wellErrorMsg = $"Failed to look up well with InsiteWellId '{insiteWellId}' after {RETRY_COUNT} attempts";
            result.AddMessageWithException(wellErrorMsg, exception);
            _logger.LogError(exception, wellErrorMsg);
            return result;
        }

        public ResultObject<Well> GetWellById(Guid wellId)
        {
            ResultObject<Well> result = new ResultObject<Well>();
            Exception exception = null;

            for (int i = 0; i < RETRY_COUNT; i++)
            {
                try
                {
                    using (MxSDBContext context = new MxSDBContext(_mxSDatabaseConnectionInfo))
                    {
                        Well well = context.Well
                            .FirstOrDefault(w => w.Id == wellId);

                        if (well == null)
                        {
                            result.AddError($"Well with Id '{wellId}' not found.");
                            return result;
                        }

                        result.Data = well;
                        return result;
                    }
                }
                catch (Exception ex)
                {
                    exception = ex;
                    _logger.LogWarning(ex, "GetWellById attempt {Attempt} failed for '{WellId}'", i + 1, wellId);
                }
            }

            string errorMsg = $"Failed to look up well with Id '{wellId}' after {RETRY_COUNT} attempts";
            result.AddMessageWithException(errorMsg, exception);
            _logger.LogError(exception, errorMsg);
            return result;
        }

        public ResultObject<Run> GetRunByWellAndNumber(Guid wellId, string runNumber)
        {
            ResultObject<Run> result = new ResultObject<Run>();
            Exception exception = null;

            for (int i = 0; i < RETRY_COUNT; i++)
            {
                try
                {
                    using (MxSDBContext context = new MxSDBContext(_mxSDatabaseConnectionInfo))
                    {
                        Run run = context.Run
                            .FirstOrDefault(r => r.WellId == wellId && r.RunNumber == runNumber);

                        if (run == null)
                        {
                            result.AddError($"Run number '{runNumber}' not found for the specified well");
                            return result;
                        }

                        result.Data = run;
                        return result;
                    }
                }
                catch (Exception ex)
                {
                    exception = ex;
                    _logger.LogWarning(ex, "GetRunByWellAndNumber attempt {Attempt} failed for WellId {WellId}, RunNumber '{RunNumber}'", i + 1, wellId, runNumber);
                }
            }

            string runErrorMsg = $"Failed to look up run '{runNumber}' after {RETRY_COUNT} attempts";
            result.AddMessageWithException(runErrorMsg, exception);
            _logger.LogError(exception, runErrorMsg);
            return result;
        }

        public ResultObject<Run> GetRunByWellNumberAndSerial(Guid wellId, string runNumber, string serialNumber)
        {
            ResultObject<Run> result = new ResultObject<Run>();
            Exception exception = null;

            for (int i = 0; i < RETRY_COUNT; i++)
            {
                try
                {
                    using (MxSDBContext context = new MxSDBContext(_mxSDatabaseConnectionInfo))
                    {
                        Run run = context.Run
                            .FirstOrDefault(r => r.WellId == wellId && r.RunNumber == runNumber && r.SerialNumber == serialNumber);

                        if (run == null)
                        {
                            result.AddError($"Run number '{runNumber}' with serial number '{serialNumber}' not found for the specified well");
                            return result;
                        }

                        result.Data = run;
                        return result;
                    }
                }
                catch (Exception ex)
                {
                    exception = ex;
                    _logger.LogWarning(ex, "GetRunByWellNumberAndSerial attempt {Attempt} failed for WellId {WellId}, RunNumber '{RunNumber}', SerialNumber '{SerialNumber}'", i + 1, wellId, runNumber, serialNumber);
                }
            }

            string errorMsg = $"Failed to look up run '{runNumber}' with serial '{serialNumber}' after {RETRY_COUNT} attempts";
            result.AddMessageWithException(errorMsg, exception);
            _logger.LogError(exception, errorMsg);
            return result;
        }
    }
}
