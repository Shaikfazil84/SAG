import { CommonModule } from '@angular/common';
import { Component, OnInit } from '@angular/core';
import { FormsModule, ReactiveFormsModule, UntypedFormBuilder, UntypedFormGroup, Validators } from '@angular/forms';
import { NzButtonModule } from 'ng-zorro-antd/button';
import { NzFormModule } from 'ng-zorro-antd/form';
import { NzInputModule } from 'ng-zorro-antd/input';
import { NzSelectModule } from 'ng-zorro-antd/select';
import { NzTableModule } from 'ng-zorro-antd/table';
import { NzPopconfirmModule } from 'ng-zorro-antd/popconfirm';
import { NzIconModule } from 'ng-zorro-antd/icon';
import { NzTabsModule } from 'ng-zorro-antd/tabs';
import { NzToolTipModule } from 'ng-zorro-antd/tooltip';
import { NzNotificationService } from 'ng-zorro-antd/notification';
import { CommunicationService } from 'src/app/services/communication.service';
import { InternalUserCommonService } from 'src/app/services/internal-user-common.service';
import { environment } from 'src/environments/environment';

declare function loadingServiceShow(zindex, id, flag, msg);
declare function loadingServiceHide(id);

@Component({
  selector: 'app-webhook-integrations',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule, FormsModule, NzButtonModule, NzFormModule, NzInputModule,
    NzSelectModule, NzTableModule, NzPopconfirmModule, NzIconModule, NzTabsModule, NzToolTipModule],
  templateUrl: './webhook-integrations.component.html',
  styleUrl: './webhook-integrations.component.less'
})
export class WebhookIntegrationsComponent implements OnInit {

  public providers: any[] = [];
  public selectedProviderId: string | null = null;
  public providerForm: UntypedFormGroup;

  public wellMappings: any[] = [];
  public providerWells: any[] = [];
  public isLoadingProviderWells: boolean = false;

  public newMappingExternalWellId: string | null = null;
  public newMappingInternalWellId: string | null = null;
  public newMappingDepthUnit: string = 'ft';

  public reconcileSinceLocal: string = this.getDefaultReconcileSince();
  public reconcileMappingId: string | null = null;
  public isReconciling: boolean = false;

  public activityEvents: any[] = [];
  public activityFilter: 'All' | 'Failed' | 'Skipped' = 'All';
  public isLoadingActivity: boolean = false;

  public showApiKey: boolean = false;
  public showSigningSecret: boolean = false;

  constructor(
    private _communicationService: CommunicationService,
    public _internalUserCommonService: InternalUserCommonService,
    private _notification: NzNotificationService,
    private fb: UntypedFormBuilder
  ) {
    this.providerForm = this.initProviderForm();
  }

  ngOnInit(): void {
    this.loadProviders();
  }

  private initProviderForm(): UntypedFormGroup {
    return this.fb.group({
      Id: [null],
      Name: ['', Validators.required],
      Code: ['', Validators.required],
      BaseApiUrl: ['', Validators.required],
      ApiKey: ['', Validators.required],
      SigningSecret: ['', Validators.required],
      CorrectionEndpointPattern: [''],
      IsActive: [true]
    });
  }

  public get internalWells(): any[] {
    return this._internalUserCommonService.internalWellListArr || [];
  }

  public get selectedProvider(): any {
    return this.providers.find(p => p.Id === this.selectedProviderId);
  }

  // The stored value never reaches the browser, so a stored secret is represented by a masked placeholder
  // while the control itself stays empty (empty = keep current on save).
  public get apiKeyPlaceholder(): string {
    return this.selectedProvider?.HasApiKey ? '\u2022'.repeat(16) : 'thub_live_...';
  }

  public get signingSecretPlaceholder(): string {
    return this.selectedProvider?.HasSigningSecret ? '\u2022'.repeat(16) : 'whsec_...';
  }

  public get receiveWebhookUrl(): string {
    const code = this.providerForm.get('Code')?.value;
    if (!code) return '';
    return environment.baseUrl.replace('/api/v3', '/api/webhook') + '/' + code;
  }

  public copyWebhookUrl(): void {
    const url = this.receiveWebhookUrl;
    if (!url) return;
    navigator.clipboard.writeText(url).then(
      () => this._notification.success('Copied', 'Webhook URL copied to clipboard'),
      () => this._notification.error('Error', 'Could not copy the webhook URL')
    );
  }

  public loadProviders(): void {
    loadingServiceShow(1, 'webhookAdminLoader', true, 'Loading providers');
    this._communicationService.getAllWebhookProviders().subscribe({
      next: (res: any) => {
        loadingServiceHide('webhookAdminLoader');
        this.providers = res?.Data || [];
      },
      error: () => {
        loadingServiceHide('webhookAdminLoader');
        this._notification.error('Error', 'Failed to load providers');
      }
    });
  }

  public onSelectProvider(providerId: string): void {
    this.selectedProviderId = providerId;
    const provider = this.providers.find(p => p.Id === providerId);
    if (provider) {
      this.providerForm.patchValue(provider);
    }
    this.setSecretsRequired(false);
    this.hideSecrets();
    this.providerWells = [];
    this.reconcileMappingId = null;
    this.loadWellMappings();
    this.loadActivity();
  }

  public onAddNewProvider(): void {
    this.selectedProviderId = null;
    this.providerForm.reset({ IsActive: true });
    this.setSecretsRequired(true);
    this.hideSecrets();
    this.wellMappings = [];
    this.providerWells = [];
    this.activityEvents = [];
  }

  private hideSecrets(): void {
    this.showApiKey = false;
    this.showSigningSecret = false;
  }

  // The server never returns the stored secrets, so on an existing provider a blank field means "keep current".
  private setSecretsRequired(required: boolean): void {
    ['ApiKey', 'SigningSecret'].forEach(name => {
      const control = this.providerForm.get(name);
      if (!control) return;
      control.setValidators(required ? [Validators.required] : []);
      control.updateValueAndValidity();
    });
  }

  public saveProvider(): void {
    if (this.providerForm.invalid) {
      Object.values(this.providerForm.controls).forEach(c => c.markAsDirty());
      const missing = Object.keys(this.providerForm.controls).filter(k => this.providerForm.get(k)?.invalid);
      this._notification.warning('Missing info', `Fill in: ${missing.join(', ')}`);
      return;
    }
    const payload = { ...this.providerForm.value };
    // Server binds Id to a non-nullable Guid; omit it for a new provider so the model generates one.
    if (!payload.Id) delete payload.Id;
    loadingServiceShow(1, 'webhookAdminLoader', true, 'Saving provider');
    this._communicationService.saveWebhookProvider(payload).subscribe({
      next: (res: any) => {
        loadingServiceHide('webhookAdminLoader');
        this._notification.success('Success', 'Provider saved');
        this.selectedProviderId = res?.Data?.Id;
        this.loadProviders();
      },
      error: () => {
        loadingServiceHide('webhookAdminLoader');
        this._notification.error('Error', 'Failed to save provider');
      }
    });
  }

  public deleteProvider(id: string): void {
    this._communicationService.deleteWebhookProvider(id).subscribe({
      next: () => {
        this._notification.success('Success', 'Provider deleted');
        this.onAddNewProvider();
        this.loadProviders();
      },
      error: () => this._notification.error('Error', 'Failed to delete provider')
    });
  }

  public loadWellMappings(): void {
    if (!this.selectedProviderId) return;
    this._communicationService.getWebhookWellMappings(this.selectedProviderId).subscribe({
      next: (res: any) => this.wellMappings = res?.Data || [],
      error: () => this._notification.error('Error', 'Failed to load well mappings')
    });
  }

  public loadProviderWells(): void {
    if (!this.selectedProviderId) return;
    this.isLoadingProviderWells = true;
    this._communicationService.getProviderWells(this.selectedProviderId).subscribe({
      next: (res: any) => {
        this.isLoadingProviderWells = false;
        this.providerWells = res?.Data || [];
        if (!this.providerWells.length) {
          this._notification.info('No wells', 'The provider returned no wells');
        }
      },
      error: () => {
        this.isLoadingProviderWells = false;
        this._notification.error('Error', 'Failed to load wells from provider. Check the Base API URL / API Key.');
      }
    });
  }

  public addWellMapping(): void {
    if (!this.selectedProviderId || !this.newMappingExternalWellId || !this.newMappingInternalWellId) {
      this._notification.warning('Missing info', 'Select both a provider well and a MaxSurvey well');
      return;
    }
    const payload = {
      ProviderId: this.selectedProviderId,
      ExternalWellId: this.newMappingExternalWellId,
      InternalWellId: this.newMappingInternalWellId,
      DepthUnit: this.newMappingDepthUnit,
      IsActive: true
    };
    this._communicationService.saveWebhookWellMapping(payload).subscribe({
      next: () => {
        this._notification.success('Success', 'Well mapping saved');
        this.newMappingExternalWellId = null;
        this.newMappingInternalWellId = null;
        this.loadWellMappings();
      },
      error: () => this._notification.error('Error', 'Failed to save well mapping')
    });
  }

  public deleteWellMapping(id: string): void {
    this._communicationService.deleteWebhookWellMapping(id).subscribe({
      next: () => {
        this._notification.success('Success', 'Mapping removed');
        this.loadWellMappings();
      },
      error: () => this._notification.error('Error', 'Failed to remove mapping')
    });
  }

  private getDefaultReconcileSince(): string {
    const d = new Date(Date.now() - 24 * 60 * 60 * 1000);
    d.setSeconds(0, 0);
    return d.toISOString().slice(0, 16); // yyyy-MM-ddTHH:mm for datetime-local input
  }

  // Pulls surveys + continuous measurements directly from the provider's API, bypassing missed/unsent webhooks -
  // ToolHub has no "resend" for continuous measurement rows, so this is the only way to backfill them.
  // Targets a single mapped well when one is selected, otherwise every active mapping under the provider.
  public reconcileProvider(mappingId: string | null = this.reconcileMappingId): void {
    if (!this.selectedProviderId) return;
    if (!this.reconcileSinceLocal) {
      this._notification.warning('Missing info', 'Select a "since" date/time to reconcile from');
      return;
    }
    const sinceUtc = new Date(this.reconcileSinceLocal).toISOString();
    this.isReconciling = true;
    this._communicationService.reconcileWebhookProvider(this.selectedProviderId, sinceUtc, mappingId).subscribe({
      next: (res: any) => {
        this.isReconciling = false;
        const data = res?.Data;
        if (!data) {
          this._notification.info('Reconcile complete', 'No data returned');
          return;
        }
        const msg = `Wells checked: ${data.WellsProcessed}, Surveys: ${data.SurveysReconciled}, ` +
          `Continuous measurements: ${data.MeasurementsReconciled}` +
          (data.Errors?.length ? `, Errors: ${data.Errors.length}` : '');
        if (data.Errors?.length) {
          this._notification.warning('Reconcile finished with errors', msg);
        } else {
          this._notification.success('Reconcile complete', msg);
        }
      },
      error: () => {
        this.isReconciling = false;
        this._notification.error('Error', 'Failed to reconcile provider data');
      }
    });
  }

  public getInternalWellName(internalWellId: string): string {
    return this.internalWells.find(w => w.Id === internalWellId)?.Name || internalWellId;
  }

  public getProviderWellName(externalWellId: string): string {
    return this.providerWells.find(w => w.ExternalId === externalWellId)?.Name || externalWellId;
  }

  public loadActivity(): void {
    if (!this.selectedProviderId) return;
    this.isLoadingActivity = true;
    this._communicationService.getWebhookEventsByProvider(this.selectedProviderId).subscribe({
      next: (res: any) => {
        this.isLoadingActivity = false;
        this.activityEvents = (res?.Data || []).map((e: any) => ({
          ...e,
          ReceivedAt: this.parseUtc(e.ReceivedAt),
          ProcessedAt: this.parseUtc(e.ProcessedAt)
        }));
      },
      error: () => {
        this.isLoadingActivity = false;
        this.activityEvents = [];
        this._notification.error('Error', 'Failed to load webhook activity');
      }
    });
  }

  // Timestamps are UTC but EF returns DateTimeKind.Unspecified, so the JSON carries no trailing 'Z'
  // and the browser would otherwise read them as local time.
  private parseUtc(value: any): Date | null {
    if (!value) return null;
    if (value instanceof Date) return value;
    const hasZone = /(?:Z|[+-]\d{2}:?\d{2})$/.test(value);
    return new Date(hasZone ? value : `${value}Z`);
  }

  // Filtering is client-side so the health summary above the table always reflects all recent events.
  public get filteredActivityEvents(): any[] {
    if (this.activityFilter === 'All') return this.activityEvents;
    return this.activityEvents.filter(e => this.getStatusLabel(e.Status) === this.activityFilter);
  }

  // Status arrives as the numeric WebhookEventStatus enum value, but tolerate a string in case
  // the API is ever switched to string enum serialization.
  public getStatusLabel(status: any): string {
    const labels = ['Received', 'Processed', 'CorrectionPushed', 'Failed', 'Skipped'];
    return typeof status === 'number' ? (labels[status] || String(status)) : String(status ?? '');
  }

  public get lastEventAgo(): string {
    const latest = this.activityEvents[0]?.ReceivedAt;
    if (!latest) return 'No events yet';
    const minutes = Math.floor((Date.now() - new Date(latest).getTime()) / 60000);
    if (minutes < 1) return 'Just now';
    if (minutes < 60) return `${minutes} min ago`;
    const hours = Math.floor(minutes / 60);
    if (hours < 24) return `${hours} hr ago`;
    return `${Math.floor(hours / 24)} day(s) ago`;
  }

  private get eventsLast24h(): any[] {
    const cutoff = Date.now() - 24 * 60 * 60 * 1000;
    return this.activityEvents.filter(e => new Date(e.ReceivedAt).getTime() >= cutoff);
  }

  public get summary24h(): { received: number; failed: number; skipped: number } {
    const recent = this.eventsLast24h;
    return {
      received: recent.length,
      failed: recent.filter(e => this.getStatusLabel(e.Status) === 'Failed').length,
      skipped: recent.filter(e => this.getStatusLabel(e.Status) === 'Skipped').length
    };
  }

  // Red means the provider looks silent despite having active mappings, so the integration itself is suspect.
  public get healthStatus(): 'green' | 'yellow' | 'red' | 'unknown' {
    if (!this.selectedProviderId) return 'unknown';
    const hasActiveMappings = this.wellMappings.some(m => m.IsActive);
    if (!this.eventsLast24h.length) return hasActiveMappings ? 'red' : 'unknown';
    const s = this.summary24h;
    return (s.failed || s.skipped) ? 'yellow' : 'green';
  }

  public get healthText(): string {
    switch (this.healthStatus) {
      case 'green': return 'Healthy';
      case 'yellow': return 'Issues detected';
      case 'red': return 'No events in last 24h';
      default: return 'No data';
    }
  }
}
