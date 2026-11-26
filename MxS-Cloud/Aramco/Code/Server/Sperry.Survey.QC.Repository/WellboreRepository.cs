using MapsterMapper;
using Microsoft.EntityFrameworkCore;
using Serilog;
using Sperry.Survey.QC.Common.Enums;
using Sperry.Survey.QC.Common.Helper;
using Sperry.Survey.QC.Common.Interfaces;
using Sperry.Survey.QC.Common.Models;
using Sperry.Survey.QC.Common.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Reflection.Metadata;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace Sperry.Survey.QC.Repository
{
    public class WellboreRepository : IWellboreRepository
    {
        private readonly DatabaseConnectionInfo _connectionInfo;
        private readonly int RETRY_COUNT = 3;
        public WellboreRepository(DatabaseConnectionInfo databaseConnectionInfo)
        {
            _connectionInfo = databaseConnectionInfo;
        }

        #region InterfaceImplementation
        public bool SaveWellboreInfo(WellboreInfo wellboreInfo)
        {
            return RetryOperation(() =>
            {
                using (var surveyQCDbContext = new SurveyQCDbContext(_connectionInfo))
                {
                    bool exists = surveyQCDbContext.WellboreInfo.Any(w => w.WellboreId == wellboreInfo.WellboreId.Value);
                    WellboreInfoTable wellboreStateTable = WellboreInfoMapper.ToTableEntity(wellboreInfo);
                    if (!exists)
                    {
                        surveyQCDbContext.WellboreInfo.Add(wellboreStateTable);
                    }
                    else
                    {
                        var existingEntity = surveyQCDbContext.WellboreInfo.FirstOrDefault(w => w.WellboreId == wellboreInfo.WellboreId.Value);
                        var hasChanges = surveyQCDbContext.Entry(existingEntity).CurrentValues.Properties.Any(p => !object.Equals(
                                         surveyQCDbContext.Entry(existingEntity).CurrentValues[p],
                                         surveyQCDbContext.Entry(existingEntity).OriginalValues[p]
                                         ));
                        if (!hasChanges)
                        {
                            return false;
                        }
                        surveyQCDbContext.WellboreInfo.Update(wellboreStateTable);
                    }
                    return surveyQCDbContext.SaveChanges() > 0;
                }
            });
        }

        public bool SaveWellBoreSurveys(WellboreSurvey wellBoreSurvey, string wellBoreId)
        {
            return RetryOperation(() =>
            {
                using (var surveyQCDbContext = new SurveyQCDbContext(_connectionInfo))
                {
                    if (!surveyQCDbContext.WellboreInfo.Any(w => w.WellboreId == wellBoreId))
                    {
                        Log.Error($"Wellbore with ID {wellBoreId} does not exist.");
                        return false;
                    }
                    var surveyEntity = WellboreSurveyMapper.ToTableEntity(wellBoreSurvey);
                    surveyEntity.WellboreId = wellBoreId;
                    if (surveyQCDbContext.WellboreSurvey.Any(s => s.Id == wellBoreSurvey.Id))
                    {
                        surveyQCDbContext.WellboreSurvey.Update(surveyEntity);
                    }
                    else
                    {
                        surveyQCDbContext.WellboreSurvey.Add(surveyEntity);
                    }
                    return surveyQCDbContext.SaveChanges() > 0;
                }
            });
        }

        public WellboreInfo? GetWellboreInfo(string wellBoreId)
        {
            return RetryOperation(() =>
            {
                using (var surveyQCDbContext = new SurveyQCDbContext(_connectionInfo))
                {
                    var wellboreEntity = surveyQCDbContext.WellboreInfo.FirstOrDefault(w => w.WellboreId == wellBoreId);
                    if (wellboreEntity == null)
                    {
                        Log.Warning("No WellboreInfo found for WellboreId: {WellboreId}", wellBoreId);
                        return null;
                    }
                    return WellboreInfoMapper.ToDomainModel(wellboreEntity);
                }
            });
        }

        public List<WellboreSurvey> GetWellboreSurveys(string wellBoreId)
        {
            return RetryOperation(() =>
            {
                using (var surveyQCDbContext = new SurveyQCDbContext(_connectionInfo))
                {
                    var surveyEntities = surveyQCDbContext.WellboreSurvey.Where(s => s.WellboreId == wellBoreId).ToList();
                    if (surveyEntities == null || !surveyEntities.Any())
                    {
                        Log.Warning("No WellboreSurveys found for WellboreId: {WellboreId}", wellBoreId);
                        return new List<WellboreSurvey>();
                    }
                    return surveyEntities.Select(s => WellboreSurveyMapper.ToDomainModel(s)).ToList();
                }
            }) ?? new List<WellboreSurvey>();
        }

        public bool InitializeDefaultConfigurations()
        {
            return RetryOperation(() =>
            {
                using (var context = new SurveyQCDbContext(_connectionInfo))
                {
                    context.Database.EnsureCreated();
                    
                    bool anyAdded = false;
                    
                    if (!context.ProcessConfiguration.Any())
                    {
                        context.ProcessConfiguration.Add(new ProcessConfiguration());
                        anyAdded = true;
                    }
                    
                    if (!context.FACLimits.Any())
                    {
                        context.FACLimits.Add(new FACLimits());
                        anyAdded = true;
                    }
                    
                    if (anyAdded)
                    {
                        return context.SaveChanges() > 0;
                    }
                }
                return false;
            });
        }

        public bool UpdateProcessConfiguration(ProcessConfiguration processConfig)
        {
            return RetryOperation(() =>
            {
                using (var context = new SurveyQCDbContext(_connectionInfo))
                {
                    var existingConfig = context.ProcessConfiguration.Any(p => p.Id == processConfig.Id);
                    if (existingConfig == false)
                    {
                        Log.Warning("Process configuration with ID {ProcessConfigurationId} not found.", processConfig.Id);
                        return false;
                    }
                    context.ProcessConfiguration.Update(processConfig);
                    return context.SaveChanges() > 0;
                }
            });
        }

        public ProcessConfiguration GetProcessConfiguration()
        {
            return RetryOperation(() =>
            {
                using (var context = new SurveyQCDbContext(_connectionInfo))
                {
                    var data = context.ProcessConfiguration.FirstOrDefault();
                    return data;
                }
            }) ?? new ProcessConfiguration();
        }

        public FACLimits GetFACLimits()
        {
            return RetryOperation(() =>
            {
                using (var context = new SurveyQCDbContext(_connectionInfo))
                {
                    var data = context.FACLimits.FirstOrDefault();
                    return data;
                }
            }) ?? new FACLimits();
        }

        public bool UpdateFACLimits(FACLimits facLimits)
        {
            return RetryOperation(() =>
            {
                using (var context = new SurveyQCDbContext(_connectionInfo))
                {
                    var existingConfig = context.FACLimits.Any(f => f.Id == facLimits.Id);
                    if (existingConfig == false)
                    {
                        Log.Warning("FAC limits with ID {FACLimitsId} not found.", facLimits.Id);
                        return false;
                    }
                    context.FACLimits.Update(facLimits);
                    return context.SaveChanges() > 0;
                }
            });
        }

        public List<WellboreState> GetWellboreStates()
        {
            return RetryOperation(() =>
            {
                using (var context = new SurveyQCDbContext(_connectionInfo))
                {
                    return context.WellboreInfo
                                             .Include(well => well.ServiceCompanyInfos)
                                             .Select(WellboreInfoMapper.ToDomainModel)
                                             .Select(BuildWellboreState)
                                             .ToList();
                }
            }) ?? new List<WellboreState>();
        }

        #endregion InterfaceImplementation

        #region SupportMethods

        private WellboreState BuildWellboreState(WellboreInfo wellboreInfo)
        {
            try
            {
                var wellboreState = new WellboreState
                {
                    WellboreInfoId = wellboreInfo.Id,
                    WellboreInfo = wellboreInfo
                };
                var surveys = GetWellboreSurveys(wellboreInfo.WellboreId.Value).ToList();
                if (surveys.Any())
                {
                    wellboreState.LastSurveyReceivedTime = surveys.Max(s => s.DTimStn.Value);
                }
                else
                {
                    wellboreState.LastSurveyReceivedTime = null;
                }
                wellboreState.TotalSurveys = surveys.Count();
                foreach (var survey in surveys)
                {
                    string logNameKey = survey.LogName.Value;
                    if (!wellboreState.ProcessSummary.TryGetValue(logNameKey, out var summary))
                    {
                        summary = new SurveyStatusSummary();
                        wellboreState.ProcessSummary[logNameKey] = summary;
                    }
                    switch (survey.SurveyStatus)
                    {
                        case SurveyStatusEnum.AutoRejected:
                            summary.TotalAutoRejectedSurveys++;
                            break;
                        case SurveyStatusEnum.AutoApproved:
                            summary.TotalAutoApprovedSurveys++;
                            break;
                        case SurveyStatusEnum.UserApproved:
                            summary.TotalUserApprovedSurveys++;
                            break;
                        case SurveyStatusEnum.UserRejected:
                            summary.TotalUserRejectedSurveys++;
                            break;
                        case SurveyStatusEnum.Unknown:
                            summary.TotalUnknownSurveys++;
                            break;
                    }
                }
                return wellboreState;
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Error building WellboreState for WellboreInfo with Id {WellboreInfoId}", wellboreInfo.Id);
                return null;
            }
        }

        private T? RetryOperation<T>(Func<T> operation)
        {
            Exception? exception = null;
            for (int i = 0; i < RETRY_COUNT; i++)
            {  
                try
                {
                    return operation();
                }
                catch (Exception ex)
                {
                    exception = ex;
                    Log.Error(ex, ex.Message);
                }
            }
            Log.Error("Operation failed after {RetryCount} attempts", RETRY_COUNT);
            if (exception != null)
            {
                throw exception;
            }
            return default;
        }

        #endregion SupportMethods
    }
}
