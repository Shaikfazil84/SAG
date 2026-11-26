import { Injectable } from '@angular/core';
import { AudioSettings, AudioAlertsSettings, AudioAlertEnum } from '../models/audio-settings.model';
import { IAudioAlertService } from '../interfaces/audio-alert-service.interface';
import { AudioFileService } from './audio-file.service';

@Injectable({
  providedIn: 'root'
})
export class AudioAlertService implements IAudioAlertService {
  
  private readonly AUDIO_PATH = 'Audio';
  private readonly STORAGE_KEY = 'AudioSettings';
  
  private speechSynthesis: SpeechSynthesis | null = null;
  private wavLockObject = false;
  private currentAudio: HTMLAudioElement | null = null;
  // Stores a pending WAV path when autoplay is blocked (browser policy in background tabs).
  // Replayed as soon as the tab regains visibility.
  private pendingBlockedWavFile: string | null = null;
  private visibilityHandler: (() => void) | null = null;

  constructor(private audioFileService: AudioFileService) {
    // Check if speech synthesis is available
    if ('speechSynthesis' in window) {
      this.speechSynthesis = window.speechSynthesis;
    }
    
    // Preload audio files for better performance
    this.audioFileService.preloadAudioFiles();
    this.setupVisibilityHandler();
  }

  /**
   * Browsers block audio autoplay in background/unfocused tabs (Chrome autoplay policy).
   * When play() rejects with NotAllowedError we store the path and replay it the moment
   * the user returns to the tab.
   */
  private setupVisibilityHandler(): void {
    this.visibilityHandler = () => {
      if (document.visibilityState === 'visible' && this.pendingBlockedWavFile) {
        const path = this.pendingBlockedWavFile;
        this.pendingBlockedWavFile = null;
        // Small delay so the browser registers the user interaction on the tab
        setTimeout(() => this.playWavFile(path), 300);
      }
    };
    document.addEventListener('visibilitychange', this.visibilityHandler);
  }

  /**
   * Persist audio settings to localStorage
   */
  persistAudioSettings(audioSettings: AudioSettings): boolean {
    try {
      const data = JSON.stringify(audioSettings);
      localStorage.setItem(this.STORAGE_KEY, data);
      return true;
    } catch (error) {
      console.error('Error persisting audio settings:', error);
      return false;
    }
  }

  /**
   * Get audio settings from localStorage or load defaults
   */
  getAudioSettings(): AudioSettings {
    try {
      const data = localStorage.getItem(this.STORAGE_KEY);
      if (data) {
        const settings: AudioSettings = JSON.parse(data);
        
        // Update wav files for each setting
        for (const alertSetting of settings.audibleAlertSettings) {
          alertSetting.wavFiles = this.getWavFiles(alertSetting.audioAlertType.toString());
          
          if (alertSetting.wavFiles && alertSetting.wavFiles.length > 0) {
            if (!alertSetting.selectedWavFile || !alertSetting.wavFiles.includes(alertSetting.selectedWavFile)) {
              alertSetting.selectedWavFile = alertSetting.wavFiles[0];
              alertSetting.selectedWavFileIndex = 0;
            }
          } else {
            alertSetting.selectedWavFile = '';
            alertSetting.selectedWavFileIndex = -1;
          }
        }
        
        return settings;
      }
    } catch (error) {
      console.error('Error loading audio settings:', error);
    }
    
    return this.loadDefaultAudioSettings();
  }

  /**
   * Speak text using browser's speech synthesis.
   * The browser's SpeechSynthesis API queues utterances natively — multiple calls will play
   * sequentially without any manual locking or timers.
   */
  speakText(text: string): void {
    if (!this.speechSynthesis) {
      return;
    }

    try {
      const utterance = new SpeechSynthesisUtterance(text);
      this.speechSynthesis.speak(utterance);
    } catch (error) {
      console.error('Error speaking text:', error);
    }
  }

  /**
   * Play WAV file using HTML5 Audio API
   */
  playWavFile(wavFilePath: string): void {
    if (this.wavLockObject) {
      return;
    }

    try {
      this.wavLockObject = true;

      // Stop any currently playing audio
      if (this.currentAudio) {
        this.currentAudio.pause();
        this.currentAudio = null;
      }

      const audio = new Audio(wavFilePath);
      this.currentAudio = audio;

      audio.onended = () => {
        this.wavLockObject = false;
        this.currentAudio = null;
      };
      audio.onerror = () => {
        this.wavLockObject = false;
        this.currentAudio = null;
      };

      audio.play().catch(error => {
        this.wavLockObject = false;
        this.currentAudio = null;
        // NotAllowedError = browser autoplay policy blocked it (common in background tabs).
        // Store it so we can replay as soon as the tab becomes visible again.
        // Do NOT treat NotSupportedError the same way — that means the codec/format is
        // unsupported and replaying would fail again regardless of tab focus.
        if (error?.name === 'NotAllowedError') {
          console.warn('Audio autoplay blocked (tab not focused) — will replay on tab focus:', wavFilePath);
          this.pendingBlockedWavFile = wavFilePath;
        } else {
          console.error('Error playing audio file:', error);
        }
      });
    } catch (error) {
      console.error('Error creating audio player:', error);
      this.wavLockObject = false;
      this.currentAudio = null;
    }
  }

  /**
   * Get available WAV files for a specific alert type.
   * Delegates to AudioFileService which maintains the registry of available files.
   */
  private getWavFiles(alertEventType: string): string[] {
    let wavFiles: string[] = [];

    try {
      this.audioFileService.getWavFilesForAlertType(alertEventType).subscribe(files => {
        wavFiles = files;
      });
    } catch (error) {
      console.error('Error getting wav files:', error);
    }

    return wavFiles;
  }

  /**
   * Load default audio settings configuration
   */
  private loadDefaultAudioSettings(): AudioSettings {
    const audioSettings: AudioSettings = {
      textToSpeechEnabled: true,
      wavFilesEnabled: false,
      globallyEnabled: true,
      audibleAlertSettings: []
    };

    try {
      audioSettings.audibleAlertSettings = [
        {
          isActive: true,
          alertEventType: 'New Survey',
          audioAlertType: AudioAlertEnum.New,
          wavFiles: this.getWavFiles(AudioAlertEnum.New.toString()),
          wavFilePath: `${this.AUDIO_PATH}/${AudioAlertEnum.New}`,
          selectedWavFile: '',
          selectedWavFileIndex: -1,
          repeatFrequency: 0,
          isRepeat: false,
          totalTimePeriod: 0
        },
        {
          isActive: true,
          alertEventType: 'Waiting for Observatory',
          audioAlertType: AudioAlertEnum.WaitObs,
          wavFiles: this.getWavFiles(AudioAlertEnum.WaitObs.toString()),
          wavFilePath: `${this.AUDIO_PATH}/${AudioAlertEnum.WaitObs}`,
          selectedWavFile: '',
          selectedWavFileIndex: -1,
          repeatFrequency: 30,
          isRepeat: true,
          totalTimePeriod: 2
        },
        {
          isActive: true,
          alertEventType: 'Error',
          audioAlertType: AudioAlertEnum.Error,
          wavFiles: this.getWavFiles(AudioAlertEnum.Error.toString()),
          wavFilePath: `${this.AUDIO_PATH}/${AudioAlertEnum.Error}`,
          selectedWavFile: '',
          selectedWavFileIndex: -1,
          repeatFrequency: 30,
          isRepeat: true,
          totalTimePeriod: 4
        },
        {
          isActive: true,
          alertEventType: 'ASA Failed',
          audioAlertType: AudioAlertEnum.ASAFailed,
          wavFiles: this.getWavFiles(AudioAlertEnum.ASAFailed.toString()),
          wavFilePath: `${this.AUDIO_PATH}/${AudioAlertEnum.ASAFailed}`,
          selectedWavFile: '',
          selectedWavFileIndex: -1,
          repeatFrequency: 30,
          isRepeat: true,
          totalTimePeriod: 6
        },
        {
          isActive: true,
          alertEventType: 'ASA Suspended',
          audioAlertType: AudioAlertEnum.ASASuspended,
          wavFiles: this.getWavFiles(AudioAlertEnum.ASASuspended.toString()),
          wavFilePath: `${this.AUDIO_PATH}/${AudioAlertEnum.ASASuspended}`,
          selectedWavFile: '',
          selectedWavFileIndex: -1,
          repeatFrequency: 30,
          isRepeat: true,
          totalTimePeriod: 8
        }
      ];

      // Set default selected wav files
      for (const audioSetting of audioSettings.audibleAlertSettings) {
        if (audioSetting.wavFiles && audioSetting.wavFiles.length > 0) {
          audioSetting.selectedWavFile = audioSetting.wavFiles[0];
          audioSetting.selectedWavFileIndex = 0;
        }
      }
    } catch (error) {
      console.error('Error loading default audio settings:', error);
    }

    return audioSettings;
  }

  /**
   * Get the full file path for a WAV file
   */
  getWavFilePath(audioAlertType: AudioAlertEnum, fileName: string): string {
    return this.audioFileService.getWavFileUrl(audioAlertType.toString(), fileName);
  }

  /**
   * Update a specific audio alert setting
   */
  updateAudioAlertSetting(audioAlertType: AudioAlertEnum, updatedSetting: Partial<AudioAlertsSettings>): void {
    const currentSettings = this.getAudioSettings();
    const settingIndex = currentSettings.audibleAlertSettings.findIndex(
      setting => setting.audioAlertType === audioAlertType
    );

    if (settingIndex !== -1) {
      currentSettings.audibleAlertSettings[settingIndex] = {
        ...currentSettings.audibleAlertSettings[settingIndex],
        ...updatedSetting
      };
      this.persistAudioSettings(currentSettings);
    }
  }

  /**
   * Update global audio settings (text-to-speech and wav files enabled)
   */
  updateGlobalSettings(textToSpeechEnabled: boolean, wavFilesEnabled: boolean, globallyEnabled?: boolean): void {
    const currentSettings = this.getAudioSettings();
    currentSettings.textToSpeechEnabled = textToSpeechEnabled;
    currentSettings.wavFilesEnabled = wavFilesEnabled;
    if (globallyEnabled !== undefined) {
      currentSettings.globallyEnabled = globallyEnabled;
    }
    this.persistAudioSettings(currentSettings);
  }

  /**
   * Update the master audible alerts enabled state
   */
  updateGloballyEnabled(enabled: boolean): void {
    const currentSettings = this.getAudioSettings();
    currentSettings.globallyEnabled = enabled;
    this.persistAudioSettings(currentSettings);
  }

  /**
   * Check if audible alerts are globally enabled
   */
  isGloballyEnabled(): boolean {
    const settings = this.getAudioSettings();
    return settings.globallyEnabled !== false && (
      settings.textToSpeechEnabled || 
      settings.wavFilesEnabled ||
      settings.audibleAlertSettings.some(alert => alert.isActive)
    );
  }
}