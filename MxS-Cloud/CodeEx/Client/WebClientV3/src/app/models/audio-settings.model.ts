export enum AudioAlertEnum {
  New = 'New',
  WaitObs = 'WaitObs',
  Error = 'Error',
  ASAFailed = 'ASAFailed',
  ASASuspended = 'ASASuspended'
}

export interface AudioAlertsSettings {
  isActive: boolean;
  alertEventType: string;
  audioAlertType: AudioAlertEnum;
  wavFiles: string[];
  wavFilePath: string;
  selectedWavFile: string;
  selectedWavFileIndex: number;
  repeatFrequency: number;
  isRepeat: boolean;
  totalTimePeriod: number;
}

export interface AudioSettings {
  textToSpeechEnabled: boolean;
  wavFilesEnabled: boolean;
  audibleAlertSettings: AudioAlertsSettings[];
  globallyEnabled?: boolean; // Master switch for all audible alerts
}