using Microsoft.AspNetCore.SignalR;
using Serilog;
using Sperry.Survey.QC.Common.Enums;
using Sperry.Survey.QC.Common.Interfaces;
using Sperry.Survey.QC.Common.Models;
using Sperry.Survey.QC.Common.Models.Mails;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sperry.Survey.QC.Services
{
    public class SurveyQCStateManager : ISurveyQCStateManager, IDisposable
    {
        private ConcurrentDictionary<string, WellboreState> _wellboreStates = new ConcurrentDictionary<string, WellboreState>();
        private ConcurrentDictionary<string, List<WellboreSurvey>> _wellboreSurveys = new ConcurrentDictionary<string, List<WellboreSurvey>>();
        private IHubContext<RealtimeServiceHub> _hubContext;
        private FACLimits _facLimits = new FACLimits();
        private ProcessConfiguration _processConfiguration = new ProcessConfiguration();
        private EmailConfiguration _emailConfiguration = new EmailConfiguration();
        private SurveyStatusSummary _systemSummaryInformation = new SurveyStatusSummary();
        private IWellboreRepository _wellboreRepository;

        public SurveyQCStateManager(IHubContext<RealtimeServiceHub> hubContext, IWellboreRepository wellboreRepository)
        {
            _hubContext = hubContext;
            _wellboreRepository = wellboreRepository;
            _wellboreRepository.InitializeDefaultConfigurations();
        }
        public bool ClearWellboreStates()
        {
            _wellboreStates?.Clear();
            _wellboreSurveys?.Clear();
            return true;
        }

        public List<WellboreState> GetWellboreStates()
        {
            return _wellboreStates?.Values.ToList();
        }

        public bool AddWellboreState(WellboreInfo wellboreInfo)
        {
            if (wellboreInfo != null && !string.IsNullOrEmpty(wellboreInfo.WellboreId.Value))
            {
                if (!_wellboreStates.ContainsKey(wellboreInfo.WellboreId.Value))
                {
                    try
                    {
                        if (_wellboreSurveys.ContainsKey(wellboreInfo.WellboreId.Value))
                        {
                            List<WellboreSurvey> wellboreSurveys = new List<WellboreSurvey>();
                            _wellboreSurveys.TryRemove(wellboreInfo.WellboreId.Value, out wellboreSurveys);

                        }
                        _wellboreSurveys.TryAdd(wellboreInfo.WellboreId.Value, new List<WellboreSurvey>());
                        bool isSaved = _wellboreRepository.SaveWellboreInfo(wellboreInfo);
                        if (!isSaved)
                        {
                            Log.Error($"Failed to save wellbore info for WellboreId {wellboreInfo.WellboreId}.");
                        }
                        return _wellboreStates.TryAdd(wellboreInfo.WellboreId.Value, new WellboreState()
                        {
                            WellboreInfo = wellboreInfo
                        });
                    }
                    catch (Exception ex)
                    {
                        Log.Error(ex, $"Error adding wellbore info: {ex.Message}");
                    }
                }
            }
            return false;
        }

        public WellboreState? GetWellboreState(string wellboreId)
        {
            if (!string.IsNullOrEmpty(wellboreId) && _wellboreStates.ContainsKey(wellboreId))
            {
                return _wellboreStates[wellboreId];
            }
            return null;
        }

        public List<WellboreSurvey> GetWellboreSurveys(string wellboreId)
        {
            if (!string.IsNullOrEmpty(wellboreId) && _wellboreSurveys.ContainsKey(wellboreId))
            {
                return _wellboreSurveys[wellboreId];
            }
            return null;
        }

        public bool IsWellboreSurveyExist(string wellboreId, WellboreSurvey wellboreSurvey)
        {
            if (!string.IsNullOrEmpty(wellboreId) && _wellboreSurveys.ContainsKey(wellboreId))
            {
                return _wellboreSurveys[wellboreId].FirstOrDefault(s => Math.Abs((double)(s.MeasuredDepth.Value - wellboreSurvey.MeasuredDepth.Value)) < 0.001) != null;
            }
            return false;
        }

        public SurveyStatusSummary GetSurveyStatusSummary()
        {
            return _systemSummaryInformation;
        }

        public bool AddWellboreSurvey(string wellboreId, WellboreSurvey wellboreSurvey)
        {
            if (!string.IsNullOrEmpty(wellboreId) && _wellboreSurveys.ContainsKey(wellboreId) && !string.IsNullOrEmpty(wellboreSurvey.LogName.Value))
            {
                if (!IsWellboreSurveyExist(wellboreId, wellboreSurvey))
                {
                    try
                    {
                        _wellboreSurveys[wellboreId].Add(wellboreSurvey);
                        bool isSaved = _wellboreRepository.SaveWellBoreSurveys(wellboreSurvey, wellboreId);
                        if (!isSaved)
                        {
                            Log.Error($"Failed to save wellbore survey for WellboreId {wellboreId}.");
                        }
                        _wellboreStates[wellboreId].TotalSurveys++;
                        _systemSummaryInformation.TotalSurveys++;
                        _wellboreStates[wellboreId].LastSurveyReceivedTime = wellboreSurvey.DTimStn.Value;
                        if (!_wellboreStates[wellboreId].ProcessSummary.ContainsKey(wellboreSurvey.LogName.Value))
                        {
                            _wellboreStates[wellboreId].ProcessSummary.Add(wellboreSurvey.LogName.Value, new SurveyStatusSummary());
                        }
                        _wellboreStates[wellboreId].ProcessSummary[wellboreSurvey.LogName.Value].TotalSurveys++;
                        switch (wellboreSurvey.SurveyStatus)
                        {
                            case SurveyStatusEnum.AutoRejected:
                                _wellboreStates[wellboreId].ProcessSummary[wellboreSurvey.LogName.Value].TotalAutoRejectedSurveys++;
                                _systemSummaryInformation.TotalAutoRejectedSurveys++;
                                break;
                            case SurveyStatusEnum.AutoApproved:
                                _wellboreStates[wellboreId].ProcessSummary[wellboreSurvey.LogName.Value].TotalAutoApprovedSurveys++;
                                _systemSummaryInformation.TotalAutoApprovedSurveys++;
                                break;
                            case SurveyStatusEnum.UserApproved:
                                _wellboreStates[wellboreId].ProcessSummary[wellboreSurvey.LogName.Value].TotalUserApprovedSurveys++;
                                _systemSummaryInformation.TotalUserApprovedSurveys++;
                                break;
                            case SurveyStatusEnum.UserRejected:
                                _wellboreStates[wellboreId].ProcessSummary[wellboreSurvey.LogName.Value].TotalUserRejectedSurveys++;
                                _systemSummaryInformation.TotalUserRejectedSurveys++;
                                break;
                            case SurveyStatusEnum.Unknown:
                                _wellboreStates[wellboreId].ProcessSummary[wellboreSurvey.LogName.Value].TotalUnknownSurveys++;
                                _systemSummaryInformation.TotalUnknownSurveys++;
                                break;
                        }
                        return true;
                    }
                    catch (Exception ex)
                    {
                        Log.Error($"Error adding wellbore survey for WellboreId {wellboreId}: {ex.Message}");
                    }
                }
            }
            return false;
        }

        public bool RemoveWellboreState(string wellboreId)
        {
            if (!string.IsNullOrEmpty(wellboreId))
            {
                //ToDo: Update _systemSummaryInformation
                WellboreState wellboreState;
                List<WellboreSurvey> wellboreSurveys = new List<WellboreSurvey>();
                _wellboreSurveys.Remove(wellboreId, out wellboreSurveys);
                return _wellboreStates.Remove(wellboreId, out wellboreState);
            }
            return false;
        }

        public bool UpdateWellboreSurveyStatus(List<WellboreSurveyStatusUpdate> wellboreSurveyStatusUpdates)
        {
            bool canSave = false;
            try
            {
                foreach (WellboreSurveyStatusUpdate wellboreSurveyStatusUpdate in wellboreSurveyStatusUpdates)
                {
                    if (_wellboreSurveys.ContainsKey(wellboreSurveyStatusUpdate.WellboreId) && _wellboreStates.ContainsKey(wellboreSurveyStatusUpdate.WellboreId))
                    {
                        WellboreSurvey wellboreSurvey = _wellboreSurveys[wellboreSurveyStatusUpdate.WellboreId].FirstOrDefault(s => s.Id == wellboreSurveyStatusUpdate.WellboreSurveyId);
                        if (wellboreSurveyStatusUpdate.SurveyStatus == SurveyStatusEnum.AutoApproved &&
                                wellboreSurvey.SurveyStatus != SurveyStatusEnum.AutoApproved)
                        {
                            return false;
                        }
                        if (wellboreSurveyStatusUpdate.toolCode != wellboreSurvey.OverrideToolCode)
                        {
                            wellboreSurvey.OverrideToolCode = wellboreSurveyStatusUpdate.toolCode;
                            canSave = true;
                        }
                        if (wellboreSurvey != null)
                        {
                            if (wellboreSurveyStatusUpdate.SurveyStatus != wellboreSurvey.SurveyStatus)
                            {
                                switch (wellboreSurvey.SurveyStatus)
                                {
                                    case SurveyStatusEnum.AutoRejected:
                                        _wellboreStates[wellboreSurveyStatusUpdate.WellboreId].ProcessSummary[wellboreSurvey.LogName.Value].TotalAutoRejectedSurveys--;
                                        _systemSummaryInformation.TotalAutoRejectedSurveys--;
                                        break;
                                    case SurveyStatusEnum.AutoApproved:
                                        _wellboreStates[wellboreSurveyStatusUpdate.WellboreId].ProcessSummary[wellboreSurvey.LogName.Value].TotalAutoApprovedSurveys--;
                                        _systemSummaryInformation.TotalAutoApprovedSurveys--;
                                        break;
                                    case SurveyStatusEnum.UserApproved:
                                        _wellboreStates[wellboreSurveyStatusUpdate.WellboreId].ProcessSummary[wellboreSurvey.LogName.Value].TotalUserApprovedSurveys--;
                                        _systemSummaryInformation.TotalUserApprovedSurveys--;
                                        break;
                                    case SurveyStatusEnum.UserRejected:
                                        _wellboreStates[wellboreSurveyStatusUpdate.WellboreId].ProcessSummary[wellboreSurvey.LogName.Value].TotalUserRejectedSurveys--;
                                        _systemSummaryInformation.TotalUserRejectedSurveys--;
                                        break;
                                    case SurveyStatusEnum.Unknown:
                                        _wellboreStates[wellboreSurveyStatusUpdate.WellboreId].ProcessSummary[wellboreSurvey.LogName.Value].TotalUnknownSurveys--;
                                        _systemSummaryInformation.TotalUnknownSurveys--;
                                        break;
                                }
                                wellboreSurvey.SurveyStatus = wellboreSurveyStatusUpdate.SurveyStatus;
                                wellboreSurvey.Comment = wellboreSurveyStatusUpdate.Comment;
                                canSave = true;
                                switch (wellboreSurvey.SurveyStatus)
                                {
                                    case SurveyStatusEnum.AutoRejected:
                                        _wellboreStates[wellboreSurveyStatusUpdate.WellboreId].ProcessSummary[wellboreSurvey.LogName.Value].TotalAutoRejectedSurveys++;
                                        _systemSummaryInformation.TotalAutoRejectedSurveys++;
                                        break;
                                    case SurveyStatusEnum.AutoApproved:
                                        _wellboreStates[wellboreSurveyStatusUpdate.WellboreId].ProcessSummary[wellboreSurvey.LogName.Value].TotalAutoApprovedSurveys++;
                                        _systemSummaryInformation.TotalAutoApprovedSurveys++;
                                        break;
                                    case SurveyStatusEnum.UserApproved:
                                        _wellboreStates[wellboreSurveyStatusUpdate.WellboreId].ProcessSummary[wellboreSurvey.LogName.Value].TotalUserApprovedSurveys++;
                                        _systemSummaryInformation.TotalUserApprovedSurveys++;
                                        break;
                                    case SurveyStatusEnum.UserRejected:
                                        _wellboreStates[wellboreSurveyStatusUpdate.WellboreId].ProcessSummary[wellboreSurvey.LogName.Value].TotalUserRejectedSurveys++;
                                        _systemSummaryInformation.TotalUserRejectedSurveys++;
                                        break;
                                    case SurveyStatusEnum.Unknown:
                                        _wellboreStates[wellboreSurveyStatusUpdate.WellboreId].ProcessSummary[wellboreSurvey.LogName.Value].TotalUnknownSurveys++;
                                        _systemSummaryInformation.TotalUnknownSurveys++;
                                        break;
                                }
                                if (wellboreSurveyStatusUpdate != null)
                                {
                                    //_hubContext.Clients.Group(wellboreSurveyStatusUpdate.WellboreId).SendAsync("OnWellStateChange", wellboreSurveyStatusUpdate.WellboreId, wellboreSurveyStatusUpdate).Wait();
                                    _hubContext.Clients.All.SendAsync("OnWellboreProcessState", wellboreSurveyStatusUpdate.WellboreId);
                                    _hubContext.Clients.All.SendAsync("SystemSummaryInformation", wellboreSurveyStatusUpdate.WellboreId, _systemSummaryInformation).Wait();
                                }
                            }
                        }
                        if (canSave)
                        {
                            UpdateWellboreSurvey(wellboreSurvey, wellboreSurveyStatusUpdate.WellboreId);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                return false;
            }
            return true;
        }

        public FACLimits GetFACLimits()
        {
            return _wellboreRepository.GetFACLimits();
        }

        public bool UpdateFACLimits(FACLimits facLimits)
        {
            if (facLimits != null)
            {
                _wellboreRepository.UpdateFACLimits(facLimits);
                _facLimits = facLimits;
                return true;
            }
            return false;
        }

        public ProcessConfiguration GetProcessConfiguration()
        {
            return _wellboreRepository.GetProcessConfiguration();
        }

        public bool UpdateProcessConfiguration(ProcessConfiguration processConfiguration)
        {
            if (processConfiguration != null)
            {
                _wellboreRepository.UpdateProcessConfiguration(processConfiguration);
                _processConfiguration = processConfiguration;
                return true;
            }
            return false;
        }

        public EmailConfiguration GetEmailConfiguration()
        {
            return _emailConfiguration;
        }

        public bool UpdateEmailConfiguration(EmailConfiguration emailConfiguration)
        {
            if (emailConfiguration != null)
            {
                _emailConfiguration = emailConfiguration;
                return true;
            }
            return false;
        }


        public void Dispose()
        {
            ClearWellboreStates();
        }

        private bool UpdateWellboreSurvey(WellboreSurvey wellboreSurvey, string WellboreId)
        {
            bool result = _wellboreRepository.SaveWellBoreSurveys(wellboreSurvey, WellboreId);
            if (!result)
            {
                Log.Error($" Error While Updating the Wellbore Survey");
                return false;
            }
            return true;
        }
    }
}
