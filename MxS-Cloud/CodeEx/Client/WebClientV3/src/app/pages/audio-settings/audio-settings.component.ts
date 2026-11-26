import { CommonModule } from '@angular/common';
import { Component, OnInit, ViewChild } from '@angular/core';
import { FormsModule, NgModel, ReactiveFormsModule } from '@angular/forms';
import { NzTableComponent } from 'ng-zorro-antd/table';
import { NgZorroAntdModule } from 'src/app/shared-module/ng-zorro-antd.module';
import { AudioAlertService } from 'src/app/services/audio-alert.service';
import { AudioSettings, AudioAlertsSettings, AudioAlertEnum } from 'src/app/models/audio-settings.model';

@Component({
  selector: 'app-audio-settings',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule, NgZorroAntdModule, FormsModule],
  templateUrl: './audio-settings.component.html',
  styleUrl: './audio-settings.component.less'
})

export class AudioSettingsComponent implements OnInit {

  @ViewChild('virtualTable', { static: false }) nzTableComponent?: NzTableComponent<any>;
  
  public audioSettings: AudioSettings;
  public audioList: AudioAlertsSettings[] = [];
  public selectedRow: any;
  public textToSpeech: boolean = true;
  public soundfile: boolean = true;

  constructor(
    private audioAlertService: AudioAlertService
  ) {
    this.audioSettings = this.audioAlertService.getAudioSettings();
  }

  ngOnInit(): void {
    this.loadAudioSettings();
  }

  private loadAudioSettings(): void {
    this.audioSettings = this.audioAlertService.getAudioSettings();
    this.audioList = this.audioSettings.audibleAlertSettings;
    this.textToSpeech = this.audioSettings.textToSpeechEnabled;
    this.soundfile = this.audioSettings.wavFilesEnabled;
  }

  public onTextToSpeechChange(): void {
    this.audioAlertService.updateGlobalSettings(this.textToSpeech, this.soundfile);
  }

  public onSoundFileChange(): void {
    this.audioAlertService.updateGlobalSettings(this.textToSpeech, this.soundfile);
  }

  public onActiveChange(audioSetting: AudioAlertsSettings): void {
    this.audioAlertService.updateAudioAlertSetting(audioSetting.audioAlertType, {
      isActive: audioSetting.isActive
    });
  }

  public onSelectedFileChange(audioSetting: AudioAlertsSettings): void {
    const selectedIndex = audioSetting.wavFiles.findIndex(file => file === audioSetting.selectedWavFile);
    this.audioAlertService.updateAudioAlertSetting(audioSetting.audioAlertType, {
      selectedWavFile: audioSetting.selectedWavFile,
      selectedWavFileIndex: selectedIndex
    });
  }

}
