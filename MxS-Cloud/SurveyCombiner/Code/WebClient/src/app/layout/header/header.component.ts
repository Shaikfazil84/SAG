import { Component } from '@angular/core';
import { environment } from '../../../environments/environment';
import { FormGroup, FormBuilder, Validators, FormsModule, ReactiveFormsModule } from '@angular/forms';
import { NzNotificationService } from 'ng-zorro-antd/notification';
import { ThemeService } from '../../services/theme.service';
import { CommonModule } from '@angular/common';
import { NgZorroAntdModule } from '../../shared/shared-module/ng-zorro-antd.module';
import { SignalRService } from '../../services/signalr.service';
import { NavigationEnd, Router } from '@angular/router';
import { finalize } from 'rxjs';


type ThemeType = 'dark' | 'default' | 'blue' | 'green';

@Component({
  selector: 'app-header',
  imports: [CommonModule, FormsModule, ReactiveFormsModule, NgZorroAntdModule],
  templateUrl: './header.component.html',
  styleUrl: './header.component.less'
})


export class HeaderComponent {


  public selectedTheme: ThemeType = 'blue';
  public environment = environment;
  public selectedDashboardView: string = 'Left'
  public selectedDashboardLayout: string = 'Dashboard'
  public isThemeSettingModalVisible:boolean = false;
  public themeOptions = [
    { label: 'Dark Theme', value: 'dark' },
    { label: 'Blue Theme', value: 'blue' },
  ];

  public serverConnectionLight = false;
  

  constructor(
    private themeService:ThemeService,
    private signalRService: SignalRService,
  ) {
    this.checkDefaultSettings()
    this.subscribeToConnectionStatus();
    this.serverConnectionLight = localStorage.getItem('isServerConnected') === 'true';
  }

  public ngOnInit(): void {
   
  }

  
  
  loadTheme() {
    const selectedTheme = this.selectedTheme as ThemeType;
    this.themeService.currentTheme = selectedTheme;
    this.themeService.loadTheme();
    const uiSettings = { theme: selectedTheme };
    localStorage.setItem('uiSettings', JSON.stringify(uiSettings));
  }

  checkDefaultSettings() {
    const storedSettings = localStorage.getItem('uiSettings');
    if(storedSettings) {
      const uiSettings = JSON.parse(storedSettings);
      this.selectedTheme = uiSettings.theme as ThemeType;
      this.selectedDashboardView = uiSettings.dashboardView;
      this.selectedDashboardLayout = uiSettings.dashboardLayout;
    } else {
      this.selectedTheme = this.themeService.currentTheme;
      this.selectedDashboardView = 'Top'; // Set your default dashboard view here
      this.selectedDashboardLayout = 'Dashboard'; // Set your default dashboard Layout here
    }
    this.submitThemeSettings()
  }

  submitThemeSettings(): void {
    this.isThemeSettingModalVisible = false;
    this.loadTheme();
    const uiSettings = {
      theme: this.selectedTheme,
      dashboardView: this.selectedDashboardView,
      dashboardLayout: this.selectedDashboardLayout
    };
    localStorage.setItem('uiSettings', JSON.stringify(uiSettings));
  }

  closeThemeSettingModal(): void {
    this.isThemeSettingModalVisible = false;
  }
  

  private subscribeToConnectionStatus(): void {
    this.signalRService.isServerConnected$.subscribe((data: boolean) => {
      this.serverConnectionLight = data;
    });
  }


}
