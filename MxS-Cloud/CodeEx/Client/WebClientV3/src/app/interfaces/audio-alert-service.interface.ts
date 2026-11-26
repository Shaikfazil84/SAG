import { AudioSettings } from '../models/audio-settings.model';

export interface IAudioAlertService {
  persistAudioSettings(audioSettings: AudioSettings): boolean;
  getAudioSettings(): AudioSettings;
  speakText(text: string): void;
  playWavFile(wavFilePath: string): void;
}