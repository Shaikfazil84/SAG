import { Component, EventEmitter, OnInit, Output } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { NzButtonModule } from 'ng-zorro-antd/button';
import { NzInputModule } from 'ng-zorro-antd/input';
import { NzSelectModule } from 'ng-zorro-antd/select';
import { NzFormModule } from 'ng-zorro-antd/form';
import { NzCardModule } from 'ng-zorro-antd/card';
import { IfR1SettingsService } from 'src/app/services/ifr1-settings.service';
import { CommunicationService } from 'src/app/services/communication.service';
import { NzModalService } from 'ng-zorro-antd/modal';
import { firstValueFrom } from 'rxjs';

interface BgsWebsiteOption {
  Id: string;
  Websitename: string;
  Websiteurl: string;
  SiteStatus: string;
}

@Component({
  selector: 'app-ifr1-settings',
  standalone: true,
  imports: [CommonModule, FormsModule, NzButtonModule, NzInputModule, NzSelectModule, NzFormModule, NzCardModule],
  templateUrl: './ifr1-settings.component.html',
  styleUrls: ['./ifr1-settings.component.less']
})
export class Ifr1SettingsComponent implements OnInit {
  @Output() closed = new EventEmitter<boolean>();

  websites: BgsWebsiteOption[] = [];
  model = { websiteId: '' };
  loading: boolean = false;
  verifying: boolean = false;
  loadError: string = '';

  constructor(
    private svc: IfR1SettingsService,
    private _modal: NzModalService,
    private _communicationService: CommunicationService
  ) {}

  ngOnInit(): void {
    this.loadWebsites();
  }

  async loadWebsites() {
    this.loading = true;
    this.loadError = '';
    try {
      const response: any = await firstValueFrom(
        this._communicationService.getAdminData('/observatories/websitelist')
      );
      if (response && response.Success === true && Array.isArray(response.Data)) {
        this.websites = response.Data;
        this.selectInitialWebsite();
      } else {
        this.websites = [];
        this.loadError = this.toMessage(response && response._messages) || 'Unable to load the list of BGS websites.';
      }
    } catch (e: any) {
      this.websites = [];
      this.loadError = this.toMessage(e?.error?._messages) || e?.message || 'Unable to load the list of BGS websites.';
    } finally {
      this.loading = false;
    }
  }

  private selectInitialWebsite() {
    const saved = this.svc.get();
    if (saved.websiteId && this.websites.some(w => w.Id === saved.websiteId)) {
      this.model.websiteId = saved.websiteId;
      return;
    }
    const active = this.websites.find(w => w.SiteStatus === 'Active');
    this.model.websiteId = active ? active.Id : (this.websites[0]?.Id || '');
  }

  public websiteLabel(w: BgsWebsiteOption): string {
    const name = (w.Websitename || '').trim();
    return name ? `${name} (${w.Websiteurl})` : w.Websiteurl;
  }

  async verifyConnection(): Promise<string> {
    if (!this.model.websiteId) {
      return 'Please select a BGS website.';
    }

    try {
      const response: any = await firstValueFrom(
        this._communicationService.postAdmin('/observatories/website/testClient', { WebsiteId: this.model.websiteId || null })
      );
      if (response && response.Success === true) {
        return 'OK';
      }
      return this.toMessage(response && response._messages) || 'Connection failed';
    } catch (e: any) {
      return this.toMessage(e?.error?._messages) || e?.message || 'Connection failed';
    }
  }

  private toMessage(messages: any): string {
    if (!messages) return '';
    return Array.isArray(messages) ? messages.join(' ') : String(messages);
  }

  async onOk() {
    this.verifying = true;
    const msg = await this.verifyConnection();
    this.verifying = false;
    if (msg !== 'OK') {
      this._modal.error({
        nzTitle: 'Connection to BGS website failed',
        nzContent: `${msg}\n\nThe sign-in details stored for this website may be invalid. Please contact an administrator.`,
        nzOkText: 'OK'
      });
      return;
    }

    this.saveParameters();
    this.closed.emit(true);
  }

  onCancel() {
    this.closed.emit(false);
  }

  saveParameters() {
    this.svc.save({ websiteId: this.model.websiteId });
  }
}
