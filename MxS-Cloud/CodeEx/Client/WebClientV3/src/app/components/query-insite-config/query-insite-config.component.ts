import { Component, Input, Output, EventEmitter } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { NzModalModule } from 'ng-zorro-antd/modal';
import { NzInputModule } from 'ng-zorro-antd/input';
import { NzRadioModule } from 'ng-zorro-antd/radio';
import { NzSelectModule } from 'ng-zorro-antd/select';
import { NzButtonModule } from 'ng-zorro-antd/button';
import { DraggableModalDirective } from '../../directives/draggable-modal.directive';

@Component({
  selector: 'app-query-insite-config',
  standalone: true,
  imports: [
    CommonModule,
    FormsModule,
    NzModalModule,
    NzInputModule,
    NzRadioModule,
    NzSelectModule,
    NzButtonModule,
    DraggableModalDirective
  ],
  templateUrl: './query-insite-config.component.html',
  styleUrls: ['./query-insite-config.component.less']
})
export class QueryInsiteConfigComponent {
  @Input() visible: boolean = false;
  @Input() secondModeLabel: string = 'Recent Access';
  @Output() visibleChange = new EventEmitter<boolean>();
  @Output() okClicked = new EventEmitter<any>();
  @Output() cancelClicked = new EventEmitter<void>();
  @Output() browseClicked = new EventEmitter<void>();
  @Output() connectClicked = new EventEmitter<any>();
  @Output() logoutClicked = new EventEmitter<void>();
  @Output() aboutClicked = new EventEmitter<void>();
  @Output() helpClicked = new EventEmitter<void>();

  // Form properties
  manulServerMode: boolean = true;
  recentAccessServerMode: boolean = false;
  browseManualInput: string = '';
  browseDomainValue: string = '';
  browseServerValue: string = '';

  // Domain and server options
  domainOptions: string[] = ['VSOFTWARECONSUL'];
  serverOptions: string[] = ['-LOCAL-'];

  onCancel(): void {
    this.visible = false;
    this.visibleChange.emit(this.visible);
    this.cancelClicked.emit();
  }

  onOk(): void {
    const config = {
      manualServerMode: this.manulServerMode,
      recentAccessServerMode: this.recentAccessServerMode,
      manualInput: this.browseManualInput,
      domain: this.browseDomainValue,
      server: this.browseServerValue
    };
    this.okClicked.emit(config);
    this.visible = false;
    this.visibleChange.emit(this.visible);
  }

  onBrowse(): void {
    this.browseClicked.emit();
  }

  onConnect(): void {
    const config = {
      manualServerMode: this.manulServerMode,
      recentAccessServerMode: this.recentAccessServerMode,
      manualInput: this.browseManualInput,
      domain: this.browseDomainValue,
      server: this.browseServerValue
    };
    this.connectClicked.emit(config);
  }

  onLogout(): void {
    this.logoutClicked.emit();
  }

  onAbout(): void {
    this.aboutClicked.emit();
  }

  onHelp(): void {
    this.helpClicked.emit();
  }

  // Public method to open modal from parent
  open(): void {
    this.visible = true;
    this.visibleChange.emit(this.visible);
  }

  // Public method to close modal from parent
  close(): void {
    this.visible = false;
    this.visibleChange.emit(this.visible);
  }

  // Public method to set configuration
  setConfig(config: {
    manualServerMode?: boolean;
    recentAccessServerMode?: boolean;
    manualInput?: string;
    domain?: string;
    server?: string;
  }): void {
    if (config.manualServerMode !== undefined) {
      this.manulServerMode = config.manualServerMode;
    }
    if (config.recentAccessServerMode !== undefined) {
      this.recentAccessServerMode = config.recentAccessServerMode;
    }
    if (config.manualInput !== undefined) {
      this.browseManualInput = config.manualInput;
    }
    if (config.domain !== undefined) {
      this.browseDomainValue = config.domain;
    }
    if (config.server !== undefined) {
      this.browseServerValue = config.server;
    }
  }

  // Public method to get current configuration
  getConfig(): any {
    return {
      manualServerMode: this.manulServerMode,
      recentAccessServerMode: this.recentAccessServerMode,
      manualInput: this.browseManualInput,
      domain: this.browseDomainValue,
      server: this.browseServerValue
    };
  }

  // Public method to reset configuration
  resetConfig(): void {
    this.manulServerMode = true;
    this.recentAccessServerMode = false;
    this.browseManualInput = '';
    this.browseDomainValue = '';
    this.browseServerValue = '';
  }
}
