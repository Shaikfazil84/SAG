import { Component, Input, Output, EventEmitter, OnInit, OnChanges, SimpleChanges, inject, ChangeDetectorRef } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { HttpClient } from '@angular/common/http';
import { NzModalModule } from 'ng-zorro-antd/modal';
import { NzSelectModule } from 'ng-zorro-antd/select';
import { NzButtonModule } from 'ng-zorro-antd/button';
import { NzTableModule } from 'ng-zorro-antd/table';
import { NzGridModule } from 'ng-zorro-antd/grid';
import { NzNotificationService } from 'ng-zorro-antd/notification';
import { QueryInsiteConfigComponent } from 'src/app/components/query-insite-config/query-insite-config.component';
import { CommunicationService } from 'src/app/services/communication.service';
import { InternalUserCommonService } from 'src/app/services/internal-user-common.service';
import { DraggableModalDirective } from 'src/app/directives/draggable-modal.directive';

export interface DirectionalRun {
  id: string;
  run: string;
  type: string;
  serial: string;
  primaryOrSecondary: string;
  toBit: string;
  toolfaceOffset: string;
  rawData?: any;
}

@Component({
  selector: 'app-run-insite-query',
  standalone: true,
  imports: [
    CommonModule,
    FormsModule,
    NzModalModule,
    NzSelectModule,
    NzButtonModule,
    NzTableModule,
    NzGridModule,
    QueryInsiteConfigComponent,
    DraggableModalDirective
  ],
  templateUrl: './run-insite-query.component.html',
  styleUrls: ['./run-insite-query.component.less']
})
export class RunInsiteQueryComponent implements OnInit, OnChanges {
  private _http = inject(HttpClient);
  private _communicationService = inject(CommunicationService);
  private _cdr = inject(ChangeDetectorRef);
  private _notification = inject(NzNotificationService);
  private _internalUserCommonService = inject(InternalUserCommonService);
  
  @Input() visible: boolean = false;
  @Output() visibleChange = new EventEmitter<boolean>();
  @Output() okClicked = new EventEmitter<DirectionalRun>();
  @Output() cancelClicked = new EventEmitter<void>();
  @Output() browseClicked = new EventEmitter<void>();

  serverIP: string = '';
  selectedWell: string = '';
  selectedRun: DirectionalRun | null = null;
  browseDatabaseServerVisible: boolean = false;
  
  serverList: Array<{ ipAddress: string }> = [];
  wellList: string[] = [];
  directionalRuns: DirectionalRun[] = [];
  isLoadingWellList: boolean = false;
  isLoadingRuns: boolean = false;
  isServerListLoaded: boolean = false;
  private isBrowsing: boolean = false; // Track browse operation in progress

  ngOnInit(): void {
    // Component initialized
  }

  ngOnChanges(changes: SimpleChanges): void {
    // Load server list when modal becomes visible
    if (changes['visible'] && changes['visible'].currentValue === true) {
      this.loadServerList();
      // Also load wells for the currently selected server
      if (this.serverIP) {
      this.loadWellList(this.serverIP);
    }
  }
  }

  onServerIPChange(serverIP: string): void {
    this.serverIP = serverIP;
    // Reload well list when server IP changes
    if (serverIP) {
      this.loadWellList(serverIP);
    }
  }

  onCancel(): void {
    this.visible = false;
    this.visibleChange.emit(this.visible);
    this.cancelClicked.emit();
    this.selectedRun = null;
  }

  onOk(): void {
    if (this.selectedRun) {
      this.okClicked.emit(this.selectedRun);
      this.visible = false;
      this.visibleChange.emit(this.visible);
      this.selectedRun = null;
    }
  }

  onBrowse(): void {
    // Prevent duplicate browse operation if already in progress
    if (this.isBrowsing) {
      return;
    }
    
    this.isBrowsing = true;
    this._communicationService.browseInsiteServersWithDomain()
      .subscribe({
        next: (response) => {
          this.isBrowsing = false;
          if ((response.Success || response.success) && (response.Data || response.data)) {
            const data = response.Data || response.data;
            // Reset flag to force reload of server list
            this.isServerListLoaded = false;
            this.loadServerList();
            const serverAddress = data.serverAddress;
            
            if (serverAddress) {
              const exists = this.serverList.some(s => s.ipAddress === serverAddress);
              if (!exists) {
                this.serverList.push({ ipAddress: serverAddress });
              }
              this.serverIP = serverAddress;
              this._cdr.detectChanges();
              this.loadWellList(this.serverIP);
            }
          }
        },
        error: (error) => {
          this.isBrowsing = false;
          this._notification.error('Error', 'Failed to browse servers');
        }
      });
  }

 

  onBrowseDatabaseServerOk(config: any): void {
    // Update server IP based on the configuration
    if (config.manualServerMode && config.manualInput) {
      this.serverIP = config.manualInput;
    } else if (config.recentAccessServerMode && config.server) {
      this.serverIP = config.server;
    }
    this.browseDatabaseServerVisible = false;
  }

  onBrowseDatabaseServerCancel(): void {
    this.browseDatabaseServerVisible = false;
  }

  onWellChange(): void {
    if (this.selectedWell) {
      this.loadDirectionalRuns();
    } else {
      this.directionalRuns = [];
      this.selectedRun = null;
    }
  }

  onSelectRun(run: DirectionalRun): void {
    // Toggle selection: if clicking the same run, deselect it
    if (this.selectedRun?.id === run.id) {
      this.selectedRun = null;
    } else {
      this.selectedRun = run;
    }
  }

  private loadServerList(): void {
    if (this.isServerListLoaded) {
      return;
    }
    
    this._communicationService.getInsiteServerList()
      .subscribe({
        next: (response) => {
          // Handle both uppercase and lowercase response properties
          if ((response.Success || response.success) && (response.Data || response.data)) {
            this.serverList = response.Data || response.data;
            this.isServerListLoaded = true;
            if (this.serverList.length > 0) {
              this.serverIP = this.serverList[0].ipAddress;
              // Load wells for the first server
              this.loadWellList(this.serverIP);
            }
          } else {
            this.serverList = [];
          }
        },
        error: (error) => {
          this.serverList = [];
        }
      });
  }

  private loadWellList(serverIP: string): void {
    this.isLoadingWellList = true;
    this.wellList = [];
    const currentWellName = this._internalUserCommonService.selectedWellDataForInternalUser?.Name;
    
    this._communicationService.queryInsiteWellList(serverIP)
      .subscribe({
        next: (response) => {
          if ((response.Success || response.success) && (response.Data || response.data)) {
            this.wellList = (response.Data || response.data)
              .sort((a, b) => a.localeCompare(b, undefined, { sensitivity: 'base' }));
            if (currentWellName && this.wellList.includes(currentWellName)) {
              this.selectedWell = currentWellName;
            } else if (this.wellList.length > 0) {
              this.selectedWell = this.wellList[0];
            } else {
              this.selectedWell = '';
            }
            if (this.selectedWell) {
              this.loadDirectionalRuns();
            }
          } else {
            this.wellList = [];
            this.selectedWell = '';
          }
          this.isLoadingWellList = false;
        },
        error: (error) => {
          this.wellList = [];
          this.selectedWell = '';
          this.isLoadingWellList = false;
        }
      });
  }

  private loadDirectionalRuns(): void {
    this.isLoadingRuns = true;
    this.directionalRuns = [];
    this.selectedRun = null;
    
    this._communicationService.getInsiteRunsByWellId(this.selectedWell)
      .subscribe({
        next: (response) => {
          // Handle both uppercase and lowercase response properties
          if ((response.Success || response.success) && (response.Data || response.data)) {
            this.directionalRuns = this.mapRunsData(response.Data || response.data);
          } else {
            this.directionalRuns = [];
          }
          this.isLoadingRuns = false;
        },
        error: (error) => {
          this.directionalRuns = [];
          this.isLoadingRuns = false;
        }
      });
  }

  private mapRunsData(data: any[]): DirectionalRun[] {
    return data.map(item => ({
      id: item.Id || '',
      run: item.RunNumber || '',
      type: this.getToolTypeString(item.ToolType),
      serial: item.SerialNumber || '',
      primaryOrSecondary: this.getPrimaryOrSecondaryString(item.PrimaryOrSecondary),
      toBit: this.formatNumber(item.DistanceToBit),
      toolfaceOffset: item.ToolfaceOffset != null ? this.formatNumber(item.ToolfaceOffset) : '',
      rawData: item
    }));
  }

  private getToolTypeString(toolType: number): string {
    const toolTypes = ['DM', 'PCD', 'PCDC', 'PCD P4M', 'PM III', 'N/A', 'BaseStar', 'iCruise'];
    return toolTypes[toolType] || '';
  }

  private getPrimaryOrSecondaryString(value: number): string {
    return value === 0 ? 'Primary' : value === 1 ? 'Secondary' : '';
  }

  private formatNumber(value: any): string {
    if (value === null || value === undefined) return '0.00';
    const num = typeof value === 'string' ? parseFloat(value) : value;
    if (isNaN(num)) return '0.00';
    return num.toFixed(2);
  }

  private resetSelection(): void {
    this.selectedRun = null;
    this.selectedWell = '';
    this.directionalRuns = [];
  }

  open(): void {
    this.visible = true;
    this.visibleChange.emit(this.visible);

    // Load server list if not already loaded
    if (!this.isServerListLoaded) {
      this.loadServerList();
    } else if (this.wellList.length === 0 && this.serverIP) {
      this.loadWellList(this.serverIP);
    }
  }

  close(): void {
    this.visible = false;
    this.visibleChange.emit(this.visible);
    this.resetSelection();
  }

  setServerIP(serverIP: string): void {
    this.serverIP = serverIP;
  }
}
