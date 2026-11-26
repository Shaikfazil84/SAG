import { CommonModule } from '@angular/common';
import { Component, OnDestroy } from '@angular/core';
import { ReactiveFormsModule, UntypedFormGroup } from '@angular/forms';
import { NzAlertModule } from 'ng-zorro-antd/alert';
import { NzCardModule } from 'ng-zorro-antd/card';
import { NzIconModule } from 'ng-zorro-antd/icon';
import { NzPageHeaderModule } from 'ng-zorro-antd/page-header';
import { NzTimelineModule } from 'ng-zorro-antd/timeline';
import { TransferItem } from 'ng-zorro-antd/transfer';
import { Subject, takeUntil } from 'rxjs';
import { ServerStatus } from 'src/app/models/Admin/home';
import { AdminJsonService } from 'src/app/services/admin-json.service';
import { InternalUserCommonService } from 'src/app/services/internal-user-common.service';
import { SignalRService } from 'src/app/services/signalr.service';

@Component({
  selector: 'app-home',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule, NzPageHeaderModule, NzAlertModule, NzCardModule, NzTimelineModule, NzIconModule],
  templateUrl: './home.component.html',
  styleUrl: './home.component.less'
})

export class HomeComponent implements OnDestroy {
  private destroy$ = new Subject<void>();

  public list: TransferItem[] = [];
  public preconditionForm: UntypedFormGroup;

  public wellList: any[] = [];

  constructor(
    public _adminJsonService: AdminJsonService,
    public _internalUserCommonService: InternalUserCommonService,
    private _signalRService: SignalRService
  ) { }

  ngOnInit(): void {
    this.wellList = this._internalUserCommonService.internalWellListArr;
    const wells = this._internalUserCommonService.internalWellListArr
    for (let i = 0; i < wells.length; i++) {
      this.list.push({
        key: i.toString(),
        title: wells[i].Name
      });
    }

    // Subscribe to local server connection status
    this._signalRService.isLocalServerConnected$
      .pipe(takeUntil(this.destroy$))
      .subscribe(status => {
        this._adminJsonService.localServerStatus = status;
      });
  }

  ngOnDestroy(): void {
    this.destroy$.next();
    this.destroy$.complete();
  }

  // Calculate overall system health summary
  get systemHealthSummary() {
    if (!this._adminJsonService.serverHealth) {
      return { total: 0, healthy: 0, degraded: 0, down: 0, overallStatus: 'unknown' };
    }

    let total = 0;
    let healthy = 0;
    let degraded = 0;
    let down = 0;

    // WebApp
    total++;
    const webAppStatus = this._adminJsonService.serverHealth.Status;
    if (webAppStatus === 0) healthy++;
    else if (webAppStatus === 2) degraded++;
    else down++;

    // Microservices (HealthStates)
    if (this._adminJsonService.serverHealth.HealthStates) {
      total += this._adminJsonService.serverHealth.HealthStates.length;
      this._adminJsonService.serverHealth.HealthStates.forEach((service: any) => {
        if (service.Status === 0) healthy++;
        else if (service.Status === 2) degraded++;
        else down++;
      });
    }

    // Local Server
    total++;
    if (this._adminJsonService.localServerStatus) healthy++;
    else down++;

    // Overall status: down if any down, degraded if any degraded, otherwise healthy
    let overallStatus = 'healthy';
    if (down > 0) overallStatus = 'down';
    else if (degraded > 0) overallStatus = 'degraded';

    return { total, healthy, degraded, down, overallStatus };
  }

  // Get icon for service based on name
  getServiceIcon(serviceName: string): string {
    const iconMap: { [key: string]: string } = {
      'WebApp': 'cluster',          // Main server/broker distributing jobs
      'Processor': 'experiment',    // Surveys processing
      'Data Provider': 'database',  // Database provider
      'Archive': 'save',            // Historical data archival
      'CoordSys': 'compass',        // Magnetic/coordinate data
      'ObservatoryService': 'cloud-download', // Pull IFR2 data from BGS
      'Reporting': 'file-text',     // Report generation
      'Local Server': 'api'         // Local SignalR connection
    };
    return iconMap[serviceName] || 'setting';
  }

  // Get status label
  getStatusLabel(status: number): string {
    if (status === 0) return 'Healthy';
    if (status === 2) return 'Degraded';
    return 'Down';
  }

}
