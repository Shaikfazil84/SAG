import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable, of } from 'rxjs';
import { catchError } from 'rxjs/operators';

@Injectable({
  providedIn: 'root'
})
export class AudioFileService {
  
  private readonly AUDIO_BASE_PATH = 'Audio';

  // Registry of available WAV files per alert type folder.
  // When new .wav files are added to public/Audio/<alertType>/, list them here.
  private readonly wavFileRegistry: Record<string, string[]> = {
    'New': ['New.wav', 'Boom.wav', 'boxing_bell.wav', 'cash_register_x.wav'],
    'WaitObs': ['WaitObs.wav'],
    'Error': ['Error.wav'],
    'ASAFailed': ['ASAFailed.wav'],
    'ASASuspended': ['ASASuspended.wav']
  };

  constructor(private http: HttpClient) { }

  /**
   * Get available WAV files for a specific alert type
   */
  getWavFilesForAlertType(alertType: string): Observable<string[]> {
    const files = this.wavFileRegistry[alertType] || [`${alertType}.wav`];
    return of(files);
  }

  /**
   * Get the full URL path for a WAV file
   */
  getWavFileUrl(alertType: string, fileName: string): string {
    return `${this.AUDIO_BASE_PATH}/${alertType}/${fileName}`;
  }

  /**
   * Check if a WAV file exists
   */
  checkWavFileExists(alertType: string, fileName: string): Observable<boolean> {
    const url = this.getWavFileUrl(alertType, fileName);
    return this.http.head(url).pipe(
      catchError(() => of(false)),
      // If no error, file exists
      // If error (like 404), file doesn't exist
    ) as Observable<boolean>;
  }

  /**
   * Preload all audio files to ensure they can be played
   */
  preloadAudioFiles(): void {
    for (const [alertType, files] of Object.entries(this.wavFileRegistry)) {
      for (const fileName of files) {
        const url = this.getWavFileUrl(alertType, fileName);

        const audio = new Audio();
        audio.preload = 'auto';
        audio.src = url;

        audio.addEventListener('canplaythrough', () => {
          console.log(`Audio file preloaded: ${url}`);
        });

        audio.addEventListener('error', (e) => {
          console.warn(`Failed to preload audio file: ${url}`, e);
        });
      }
    }
  }
}