import { CommonModule } from '@angular/common';
import { AfterViewInit, Component, ElementRef, EventEmitter, Input, OnDestroy, Output } from '@angular/core';
import { NzTableModule } from 'ng-zorro-antd/table';
import { NzButtonModule } from 'ng-zorro-antd/button';
import { NzDescriptionsModule } from 'ng-zorro-antd/descriptions';
import { IfsPreviewData } from 'src/app/models/Ifs/IfsModels';

@Component({
  selector: 'app-ifs-preview',
  standalone: true,
  imports: [CommonModule, NzTableModule, NzButtonModule, NzDescriptionsModule],
  templateUrl: './ifs-preview.component.html',
  styleUrl: './ifs-preview.component.less'
})
export class IfsPreviewComponent implements AfterViewInit, OnDestroy {
  @Input() previewData: IfsPreviewData | null = null;
  @Output() confirm = new EventEmitter<void>();
  @Output() cancel = new EventEmitter<void>();

  hoveredDepth: number | null = null;

  trackByIndex = (index: number): number => index;

  /** Table scroll height: 90% of viewport minus modal header + params section (~220px) */
  get tableScrollY(): string {
    return `${Math.max(160, Math.floor(window.innerHeight * 0.9) - 220)}px`;
  }

  private leftBody: HTMLElement | null = null;
  private rightBody: HTMLElement | null = null;
  private isSyncing = false;
  private leftHandler!: () => void;
  private rightHandler!: () => void;
  private observer: MutationObserver | null = null;

  constructor(private el: ElementRef) {}

  ngAfterViewInit(): void {
    this.observer = new MutationObserver(() => {
      const viewports = this.el.nativeElement.querySelectorAll('cdk-virtual-scroll-viewport');
      if (viewports.length >= 2 && !this.leftBody) {
        this.bindSync();
        this.observer?.disconnect();
      }
    });
    this.observer.observe(this.el.nativeElement, { childList: true, subtree: true });
    // Also try immediately in case viewports are already rendered
    this.bindSync();
  }

  private bindSync(): void {
    const viewports = this.el.nativeElement.querySelectorAll('cdk-virtual-scroll-viewport');
    if (viewports.length < 2) return;
    this.leftBody = viewports[0] as HTMLElement;
    this.rightBody = viewports[1] as HTMLElement;

    this.leftHandler = () => {
      if (!this.isSyncing) {
        this.isSyncing = true;
        this.rightBody!.scrollTop = this.leftBody!.scrollTop;
        this.isSyncing = false;
      }
    };
    this.rightHandler = () => {
      if (!this.isSyncing) {
        this.isSyncing = true;
        this.leftBody!.scrollTop = this.rightBody!.scrollTop;
        this.isSyncing = false;
      }
    };

    this.leftBody.addEventListener('scroll', this.leftHandler);
    this.rightBody.addEventListener('scroll', this.rightHandler);
  }

  ngOnDestroy(): void {
    this.observer?.disconnect();
    this.leftBody?.removeEventListener('scroll', this.leftHandler);
    this.rightBody?.removeEventListener('scroll', this.rightHandler);
  }
}
