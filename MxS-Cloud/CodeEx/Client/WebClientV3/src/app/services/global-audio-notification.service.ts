import { Injectable, inject, Injector } from '@angular/core';
import { AudioAlertService } from './audio-alert.service';
import { SignalRService } from './signalr.service';
import { AudioAlertEnum } from '../models/audio-settings.model';
import { MxSSaveCallerEnum } from '../enums/MxSSaveCallerEnum';
import { MxSSurveyStatus } from '../enums/MxSSurveyStatus';
import { MxSASAStatusEnum } from '../enums/MxSASAStatusEnum';
import { MxSUnitSystemEnum } from '../enums/MxSUnitSystemEnum';
import { Subscription } from 'rxjs';

@Injectable({
  providedIn: 'root'
})
export class GlobalAudioNotificationService {

  private subscriptions: Subscription[] = [];
  private isInitialized = false;
  // Per-well flag: prevents concurrent processing for the SAME well while allowing different wells simultaneously
  private audioInProgressForWell: Set<string> = new Set();
  private readonly FEET_TO_METRIC = 0.3048;
  private pendingAudioAlerts: Map<string, number> = new Map(); // Map<wellId, saveCallerEnum>
  // Tracks the last survey that triggered an audio alert per well (wellId -> "depth|dateTime")
  // Prevents duplicate alerts when the agent sends the same survey multiple times (e.g. via sendall)
  private lastAlertedSurveyKey: Map<string, string> = new Map();
  // Tracks ALL survey keys that have been alerted (prevents repeat alerts across multiple surveys)
  // Capped at 500 entries to prevent unbounded growth over long sessions
  private alertedSurveyKeys: Set<string> = new Set();
  // Tracks ALL surveys currently in WaitObs state per well (wellId -> array of tracked surveys).
  // Multiple surveys can be in WaitObs simultaneously (e.g. depth 100 still waiting while depth 200 arrives).
  // When any tracked survey transitions from WaitObs to Processed/Error, an alert is played even if
  // the server's second OnSimpleReceive uses a saveCallerEnum that is normally filtered (e.g. ClientRefresh).
  private waitObsTracking: Map<string, Array<{ surveyId: string, depth: number, dateTimeMs: number }>> = new Map();

  constructor(
    private audioAlertService: AudioAlertService,
    private signalRService: SignalRService,
    private injector: Injector
  ) {
    this.initializeGlobalNotifications();
  }

  private initializeGlobalNotifications(): void {
    if (this.isInitialized) {
      return;
    }
    
    // Step 1: When new survey arrives, store it in pending alerts
    const audioAlertSub = this.signalRService.SimpleReceivedWithAudioContext.subscribe(async (data: { wellId: string, saveCallerEnum?: number }) => {
      if (!data) {
        return;
      }

      // WPF logic: Skip audio for Client (1) and ClientRefresh (5)
      if (data.saveCallerEnum === 1 || data.saveCallerEnum === 5) {
        return;
      }

      // Store pending alert - will be processed when well data is updated
      this.pendingAudioAlerts.set(data.wellId, data.saveCallerEnum);
    });

    // Step 2: When well data is fully updated, play audio for pending alerts
    const wellDataUpdatedSub = this.signalRService.wellDataUpdatedForAudio.subscribe(async (wellId: string) => {
      if (this.pendingAudioAlerts.has(wellId)) {
        const saveCallerEnum = this.pendingAudioAlerts.get(wellId);
        this.pendingAudioAlerts.delete(wellId);
        await this.playAudioForWell(wellId);
      } else {
        // No pending alert (e.g. saveCallerEnum was Client/ClientRefresh and was filtered).
        // Check if a previously-tracked WaitObs survey has now transitioned to a final state.
        await this.checkWaitObsTransition(wellId);
      }
    });

    this.subscriptions.push(audioAlertSub, wellDataUpdatedSub);
    this.isInitialized = true;
  }

  private playNotification(alertType: AudioAlertEnum, spokenMessage: string): void {
    try {
      if (!this.audioAlertService.isGloballyEnabled()) {
        return;
      }
      const audioSettings = this.audioAlertService.getAudioSettings();
      const alertSetting = audioSettings.audibleAlertSettings.find(
        setting => setting.audioAlertType === alertType
      );

      if (!alertSetting || !alertSetting.isActive) {
        return;
      }

      if (audioSettings.textToSpeechEnabled) {
        this.audioAlertService.speakText(spokenMessage);
      }
      if (audioSettings.wavFilesEnabled && alertSetting.selectedWavFile) {
        const wavFilePath = this.audioAlertService.getWavFilePath(
          alertType,
          alertSetting.selectedWavFile
        );
        this.audioAlertService.playWavFile(wavFilePath);
      }

      // if (alertSetting.isRepeat && alertSetting.repeatFrequency > 0) {
      //   this.scheduleRepeatNotification(alertType, spokenMessage, alertSetting.repeatFrequency, alertSetting.totalTimePeriod);
      // }

    } catch (error) {
      console.error('Error playing notification:', error);
    }
  }

  // private scheduleRepeatNotification(
  //   alertType: AudioAlertEnum,
  //   spokenMessage: string,
  //   repeatFrequency: number,
  //   totalTimePeriod: number
  // ): void {
  //   if (totalTimePeriod <= 0) {
  //     return;
  //   }

  //   const totalRepeats = Math.floor(totalTimePeriod * 60 / repeatFrequency); // Convert minutes to seconds
  //   let currentRepeat = 0;

  //   const repeatInterval = setInterval(() => {
  //     currentRepeat++;

  //     if (currentRepeat >= totalRepeats) {
  //       clearInterval(repeatInterval);
  //       return;
  //     }

  //     // Check if the alert is still active before repeating
  //     const currentSettings = this.audioAlertService.getAudioSettings();
  //     const currentAlertSetting = currentSettings.audibleAlertSettings.find(
  //       setting => setting.audioAlertType === alertType
  //     );

  //     if (currentAlertSetting && currentAlertSetting.isActive && currentAlertSetting.isRepeat) {
  //       this.playNotification(alertType, spokenMessage);
  //     } else {
  //       clearInterval(repeatInterval);
  //     }
  //   }, repeatFrequency * 1000); // Convert to milliseconds
  // }

  private async playAudioForWell(wellId: string): Promise<void> {
    // Pre-condition checks BEFORE acquiring the per-well flag — no cleanup needed on early return
    if (!this.audioAlertService.isGloballyEnabled()) {
      return;
    }

    if (this.audioInProgressForWell.has(wellId)) {
      return;
    }

    // Acquire per-well flag synchronously — in JS single-threaded model this is atomic.
    // Any concurrent calls for the SAME well that arrive while we are awaiting below will exit.
    // Different wells can process in parallel.
    this.audioInProgressForWell.add(wellId);

    try {
      // Using dynamic import to prevent circular dependency with InternalUserCommonService
      const { InternalUserCommonService } = await import('./internal-user-common.service');
      const internalUserCommonService = this.injector.get(InternalUserCommonService);

      const well = internalUserCommonService.internalWellListArr.find((w: any) => w.Id === wellId);
      if (!well) {
        console.warn(`Well ${wellId} not found in internal well list`);
        return;
      }

      // Get fresh survey data using getAllRawSurveys
      const allRawSurveys = this.getAllRawSurveys(well);
      if (!allRawSurveys || allRawSurveys.length === 0) {
        return;
      }

      const sortedSurveys = [...allRawSurveys].sort((a, b) => {
        const aDate = new Date(a.DateTime).getTime();
        const bDate = new Date(b.DateTime).getTime();
        if (bDate !== aDate) {
          return bDate - aDate; // Most recent first
        }
        return b.Depth - a.Depth; // If same time, deeper first
      });

      // Find the most recent survey that hasn't been alerted yet
      let lastRawSurvey: any = null;
      for (const survey of sortedSurveys) {
        if (!survey.CorrectedSurvey || this.isShortSurvey(survey)) {
          continue;
        }
        const dtMs = survey.DateTime ? new Date(survey.DateTime).getTime() : 0;
        const key = `${survey.Id}|${survey.Depth}|${dtMs}|${survey.CorrectedSurvey.SurveyStatus}`;
        if (!this.alertedSurveyKeys.has(key) && this.lastAlertedSurveyKey.get(wellId) !== key) {
          lastRawSurvey = survey;
          break;
        }
      }

      if (!lastRawSurvey) {
        return;
      }

      const lastCorrectedSurvey = lastRawSurvey.CorrectedSurvey;

      // Deduplicate: skip if we already played an alert for this exact survey state.
      // Key includes survey Id + depth + datetime + corrected survey status so that:
      //   - Duplicate sendall calls (same survey Id, same status) → blocked
      //   - WaitObs escalations (same Id, DIFFERENT status e.g. 5min→10min→20min) → allowed
      //   - Deleted + re-sent survey (NEW Id, same depth/time) → allowed (new UUID from server)
      // Normalize DateTime to a timestamp number to avoid string format differences;
      // fallback to 0 if DateTime is undefined/null to prevent NaN breaking the key.
      const dateTimeMs = lastRawSurvey.DateTime ? new Date(lastRawSurvey.DateTime).getTime() : 0;
      const surveyKey = `${lastRawSurvey.Id}|${lastRawSurvey.Depth}|${dateTimeMs}|${lastCorrectedSurvey.SurveyStatus}`;
      this.lastAlertedSurveyKey.set(wellId, surveyKey);
      this.addToAlertedKeys(surveyKey);

      let alertEnum = AudioAlertEnum.New;
      let depthToReadOut = '';

      // Use the actual survey depth (not well.LastSurveyDepth which is DateTime-based and may differ)
      const surveyDepth = lastRawSurvey.Depth;

      if (well.UnitSystem === MxSUnitSystemEnum.Metric) {
        depthToReadOut = `${(surveyDepth * this.FEET_TO_METRIC).toFixed(3)} meters`;
      } else {
        depthToReadOut = `${surveyDepth.toFixed(2)} feet`;
      }

      let speechText = '';

      if (lastCorrectedSurvey.SurveyStatus === MxSSurveyStatus.Error) {
        speechText = `Processing status error for well ${well.Name} at ${depthToReadOut}`;
        alertEnum = AudioAlertEnum.Error;
      } else if (lastCorrectedSurvey.SurveyStatus === MxSSurveyStatus.WaitObsOver20Minutes) {
        speechText = `Well ${well.Name} waiting for observatory data over 20 minutes at ${depthToReadOut}`;
        alertEnum = AudioAlertEnum.WaitObs;
      } else if (lastCorrectedSurvey.SurveyStatus === MxSSurveyStatus.WaitObsOver10Minutes) {
        speechText = `Well ${well.Name} waiting for observatory data over 10 minutes at ${depthToReadOut}`;
        alertEnum = AudioAlertEnum.WaitObs;
      } else if (lastCorrectedSurvey.SurveyStatus === MxSSurveyStatus.WaitObsOver5Minutes) {
        speechText = `Well ${well.Name} waiting for observatory data over 5 minutes at ${depthToReadOut}`;
        alertEnum = AudioAlertEnum.WaitObs;
      } else if (well.ASAStatusEnum === MxSASAStatusEnum.SuspendedASAFailed) {
        speechText = `ASA failed for well ${well.Name} at ${depthToReadOut}`;
        alertEnum = AudioAlertEnum.ASAFailed;
      } else if (well.ASAStatusEnum === MxSASAStatusEnum.SuspendedSessionExpired) {
        speechText = `ASA suspended for well ${well.Name} at ${depthToReadOut}`;
        alertEnum = AudioAlertEnum.ASASuspended;
      } else {
        speechText = `New survey arriving for well ${well.Name} at ${depthToReadOut}`;
        alertEnum = AudioAlertEnum.New;
      }

      // Track surveys in WaitObs state so we can detect when they transition to a final state.
      // This handles the IFR2 scenario where BGS observatory data arrives 2-4 minutes later.
      if (this.isWaitObsStatus(lastCorrectedSurvey.SurveyStatus)) {
        const trackedList = this.waitObsTracking.get(wellId) || [];
        // Only add if not already tracked (avoid duplicates from WaitObs escalations)
        if (!trackedList.some(t => t.surveyId === lastRawSurvey.Id)) {
          trackedList.push({ surveyId: lastRawSurvey.Id, depth: lastRawSurvey.Depth, dateTimeMs });
          this.waitObsTracking.set(wellId, trackedList);
        }
      } else {
        // This specific survey resolved via normal flow (saveCallerEnum not filtered).
        // Remove it from WaitObs tracking if it was previously tracked.
        const trackedList = this.waitObsTracking.get(wellId);
        if (trackedList) {
          const remaining = trackedList.filter(t => t.surveyId !== lastRawSurvey.Id);
          if (remaining.length > 0) {
            this.waitObsTracking.set(wellId, remaining);
          } else {
            this.waitObsTracking.delete(wellId);
          }
        }
      }

      this.playNotification(alertEnum, speechText);

    } catch (error) {
      console.error('Error in playAudioForWell:', error);
    } finally {
      this.audioInProgressForWell.delete(wellId);
    }
  }

  private isWaitObsStatus(status: number): boolean {
    return status === MxSSurveyStatus.WaitObs ||
      status === MxSSurveyStatus.WaitObsOver5Minutes ||
      status === MxSSurveyStatus.WaitObsOver10Minutes ||
      status === MxSSurveyStatus.WaitObsOver20Minutes;
  }

  /**
   * Checks if a previously-tracked WaitObs survey has transitioned to a final state (Processed/Error).
   * This handles the IFR2 scenario: survey arrives → WaitObs (BGS data not ready) → 2-4 min later
   * BGS data arrives → server reprocesses → status changes to Processed or Error.
   * The server sends a second OnSimpleReceive but with saveCallerEnum that gets filtered (e.g. ClientRefresh),
   * so the normal pending alert mechanism misses it. This method catches that transition.
   */
  private async checkWaitObsTransition(wellId: string): Promise<void> {
    const trackedList = this.waitObsTracking.get(wellId);
    if (!trackedList || trackedList.length === 0) {
      return;
    }


    if (!this.audioAlertService.isGloballyEnabled()) {
      return;
    }

    if (this.audioInProgressForWell.has(wellId)) {
      return;
    }

    this.audioInProgressForWell.add(wellId);

    try {
      const { InternalUserCommonService } = await import('./internal-user-common.service');
      const internalUserCommonService = this.injector.get(InternalUserCommonService);

      const well = internalUserCommonService.internalWellListArr.find((w: any) => w.Id === wellId);
      if (!well) {
        return;
      }

      const allRawSurveys = this.getAllRawSurveys(well);
      if (!allRawSurveys || allRawSurveys.length === 0) {
        // No surveys at all — all tracked surveys must have been deleted
        this.waitObsTracking.delete(wellId);
        return;
      }

      // Check each tracked survey for transitions
      const stillWaiting: Array<{ surveyId: string, depth: number, dateTimeMs: number }> = [];

      for (const tracked of trackedList) {
        const trackedSurvey = allRawSurveys.find(s => s.Id === tracked.surveyId);
        if (!trackedSurvey || !trackedSurvey.CorrectedSurvey) {
          // Survey not found (possibly deleted) — drop from tracking
          continue;
        }

        const currentStatus = trackedSurvey.CorrectedSurvey.SurveyStatus;

        if (this.isWaitObsStatus(currentStatus)) {
          // Still in WaitObs — keep tracking
          stillWaiting.push(tracked);
          continue;
        }

        // Survey has transitioned out of WaitObs → play the appropriate alert
        const dateTimeMs = trackedSurvey.DateTime ? new Date(trackedSurvey.DateTime).getTime() : 0;
        const surveyKey = `${trackedSurvey.Id}|${trackedSurvey.Depth}|${dateTimeMs}|${currentStatus}`;
        if (this.lastAlertedSurveyKey.get(wellId) === surveyKey || this.alertedSurveyKeys.has(surveyKey)) {
          continue;
        }
        this.lastAlertedSurveyKey.set(wellId, surveyKey);
        this.addToAlertedKeys(surveyKey);

        // Use the tracked survey's own depth for the readout (not well.LastSurveyDepth)
        let depthToReadOut = '';
        const surveyDepth = trackedSurvey.Depth;
        if (well.UnitSystem === MxSUnitSystemEnum.Metric) {
          depthToReadOut = `${(surveyDepth * this.FEET_TO_METRIC).toFixed(3)} meters`;
        } else {
          depthToReadOut = `${surveyDepth.toFixed(2)} feet`;
        }

        let alertEnum = AudioAlertEnum.New;
        let speechText = '';

        if (currentStatus === MxSSurveyStatus.Error) {
          speechText = `Processing status error for well ${well.Name} at ${depthToReadOut}`;
          alertEnum = AudioAlertEnum.Error;
        } else if (well.ASAStatusEnum === MxSASAStatusEnum.SuspendedASAFailed) {
          speechText = `ASA failed for well ${well.Name} at ${depthToReadOut}`;
          alertEnum = AudioAlertEnum.ASAFailed;
        } else if (well.ASAStatusEnum === MxSASAStatusEnum.SuspendedSessionExpired) {
          speechText = `ASA suspended for well ${well.Name} at ${depthToReadOut}`;
          alertEnum = AudioAlertEnum.ASASuspended;
        } else {
          // Processed, BackCorrected, or any other non-WaitObs final state
          speechText = `Survey processed for well ${well.Name} at ${depthToReadOut}`;
          alertEnum = AudioAlertEnum.New;
        }

        this.playNotification(alertEnum, speechText);
      }

      // Update tracking: keep only surveys still in WaitObs
      if (stillWaiting.length > 0) {
        this.waitObsTracking.set(wellId, stillWaiting);
      } else {
        this.waitObsTracking.delete(wellId);
      }

    } catch (error) {
      console.error('Error in checkWaitObsTransition:', error);
    } finally {
      this.audioInProgressForWell.delete(wellId);
    }
  }

  private addToAlertedKeys(key: string): void {
    if (this.alertedSurveyKeys.size >= 500) {
      // Remove oldest entry (first inserted) to cap memory
      const first = this.alertedSurveyKeys.values().next().value;
      this.alertedSurveyKeys.delete(first);
    }
    this.alertedSurveyKeys.add(key);
  }

  private getAllRawSurveys(well: any): any[] {
    if (!well.Runs || !Array.isArray(well.Runs)) {
      return [];
    }

    const rawSurveyArr: any[] = [];
    for (const run of well.Runs) {
      if (run.RawSurveys && Array.isArray(run.RawSurveys)) {
        rawSurveyArr.push(...run.RawSurveys);
      }
    }
    return rawSurveyArr;
  }
  private isShortSurvey(rawSurvey: any): boolean {
    try {
      const values = [rawSurvey.Bx, rawSurvey.By, rawSurvey.Bz, rawSurvey.Gx, rawSurvey.Gy, rawSurvey.Gz];
      return values.every(val => val === null || val === undefined);
    } catch (error) {
      return true;
    }
  }

  public triggerTestNotification(alertType: AudioAlertEnum, message?: string): void {
    const defaultMessages = {
      [AudioAlertEnum.New]: 'Test notification for new survey',
      [AudioAlertEnum.WaitObs]: 'Test notification for waiting observatory',
      [AudioAlertEnum.Error]: 'Test notification for error alert',
      [AudioAlertEnum.ASAFailed]: 'Test notification for ASA failed',
      [AudioAlertEnum.ASASuspended]: 'Test notification for ASA suspended'
    };

    const spokenMessage = message || defaultMessages[alertType];
    this.playNotification(alertType, spokenMessage);
  }

  public destroy(): void {
    this.subscriptions.forEach(sub => sub.unsubscribe());
    this.subscriptions = [];
    this.isInitialized = false;
    this.audioInProgressForWell.clear();
    this.lastAlertedSurveyKey.clear();
    this.alertedSurveyKeys.clear();
    this.pendingAudioAlerts.clear();
    this.waitObsTracking.clear();
  }
}
