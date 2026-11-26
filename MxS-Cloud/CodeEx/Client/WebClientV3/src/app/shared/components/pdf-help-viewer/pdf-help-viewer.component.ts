import { Component, Input, Output, EventEmitter, OnInit, OnChanges, SimpleChanges } from '@angular/core';
import { CommonModule } from '@angular/common';
import { DomSanitizer, SafeResourceUrl } from '@angular/platform-browser';
import { NzModalModule } from 'ng-zorro-antd/modal';
import { DraggableModalDirective } from '../../../directives/draggable-modal.directive';

@Component({
  selector: 'app-pdf-help-viewer',
  standalone: true,
  imports: [CommonModule, NzModalModule, DraggableModalDirective],
  templateUrl: './pdf-help-viewer.component.html',
  styleUrls: ['./pdf-help-viewer.component.less']
})
export class PdfHelpViewerComponent implements OnInit, OnChanges {
  @Input() visible: boolean = false;
  @Input() pdfUrl: string = '';
  @Input() pdfSection: string | null = null;
  @Input() modalTitle: string = 'Help Guide';
  @Input() modalWidth: number = 1200;
  @Output() visibleChange = new EventEmitter<boolean>();
  
  public safePdfUrl: SafeResourceUrl;

  constructor(private sanitizer: DomSanitizer) {
  }

  ngOnInit() {
    this.updatePdfUrl();
  }

  ngOnChanges(changes: SimpleChanges) {
    if (changes['visible']) {
      if (changes['visible'].currentValue && this.pdfUrl) {
        this.openPdfInNewWindow();
      }
    }
    if (this.pdfUrl && (changes['pdfUrl'] || changes['pdfSection'])) {
      this.updatePdfUrl();
    }
  }

  openPdfInNewWindow() {
    let urlWithParams = `${this.pdfUrl}`;
    if (this.pdfSection !== null && this.pdfSection.trim() !== '') {
      urlWithParams += `#nameddest=${encodeURIComponent(this.pdfSection)}&navpanes=1&toolbar=0&statusbar=0&messages=0&scrollbar=1&view=FitH`;
    } else {
      urlWithParams += `#navpanes=1&toolbar=0&statusbar=0&messages=0&scrollbar=1&view=FitH`;
    }
    const width = 1200;
    const height = 800;
    const left = (screen.width - width) / 2;
    const top = (screen.height - height) / 2;
    const features = `width=${width},height=${height},left=${left},top=${top},scrollbars=yes,resizable=yes`;
    window.open(urlWithParams, 'PDFHelpViewer', features);
    this.closeModal();
  }

  private updatePdfUrl() {
    let urlWithParams = `${this.pdfUrl}`;
    if (this.pdfSection !== null && this.pdfSection.trim() !== '') {
      urlWithParams += `#nameddest=${encodeURIComponent(this.pdfSection)}&navpanes=1&toolbar=0&statusbar=0&messages=0&scrollbar=1&view=FitH`;
    } else {
      urlWithParams += `#navpanes=1&toolbar=0&statusbar=0&messages=0&scrollbar=1&view=FitH`;
    }
    this.safePdfUrl = this.sanitizer.bypassSecurityTrustResourceUrl(urlWithParams);
  }

  closeModal() {
    this.visible = false;
    this.visibleChange.emit(false);
  }
}
