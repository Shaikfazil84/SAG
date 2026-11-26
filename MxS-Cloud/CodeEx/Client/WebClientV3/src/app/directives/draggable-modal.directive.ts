import {
  Directive,
  ElementRef,
  Renderer2,
  AfterViewInit,
  OnDestroy,
  NgZone
} from '@angular/core';

@Directive({
  selector: '[appDraggableModal]',
  standalone: true
})
export class DraggableModalDirective implements AfterViewInit, OnDestroy {

  private modal: HTMLElement | null = null;
  private header: HTMLElement | null = null;
  private footer: HTMLElement | null = null;

  private dragging = false;
  private startX = 0;
  private startY = 0;
  private offsetX = 0;
  private offsetY = 0;
  private isInitialized = false;

  private observer!: MutationObserver;
  private styleObserver!: MutationObserver;
  
  private mouseDownListener: ((e: MouseEvent) => void) | null = null;
  private lastMoveTime = 0;
  private throttleMs = 32; // ~30fps - better performance
  
  constructor(
    private el: ElementRef,
    private renderer: Renderer2,
    private ngZone: NgZone
  ) {}

  ngAfterViewInit(): void {
    this.observeModal();
  }

  private observeModal() {
    // Run outside Angular zone to prevent change detection overhead
    this.ngZone.runOutsideAngular(() => {
      this.observer = new MutationObserver(() => {
        this.initModal();
      });

      this.observer.observe(document.body, {
        childList: true,
        subtree: true
      });

      setTimeout(() => this.initModal(), 50);
      // Also check again after a delay to catch Angular binding updates
      setTimeout(() => this.initModal(), 150);
    });
  }

  private initModal() {

    const wrappers = document.querySelectorAll('.ant-modal-wrap');

    let wrapper: HTMLElement | null = null;
    let modal: HTMLElement | null = null;

    wrappers.forEach(w => {
      const style = (w as HTMLElement).style;
      if (style.display !== 'none') {
        const m = w.querySelector('.ant-modal') as HTMLElement;
        if (m) {
          wrapper = w as HTMLElement;
          modal = m;
        }
      }
    });

    if (!wrapper || !modal) return;
    
    this.modal = modal;
    this.header = modal.querySelector('.ant-modal-header');
    this.footer = modal.querySelector('.ant-modal-footer');

    if (!this.header && !this.footer) return; // Need at least one drag handle
    
    // If already initialized with listeners attached, skip
    if (modal.classList.contains('nz-modal-draggable') && this.mouseDownListener) return;
    
    // Check if modal is fullscreen - check styles before they're computed
    const modalElement = modal as HTMLElement;
    const widthStyle = modalElement.style.width;
    const heightStyle = modalElement.style.height;
    const topStyle = modalElement.style.top;
    
    // Skip dragging for fullscreen modals (100vw width, 100vh height, or top=0)
    if (widthStyle === '100vw' || heightStyle === '100vh' || topStyle === '0px') {
      return; // Don't apply dragging to fullscreen modals
    }
    
    // Also check computed size as fallback
    const modalRect = modal.getBoundingClientRect();
    const isFullscreen = modalRect.width >= window.innerWidth * 0.95 || 
                         modalRect.height >= window.innerHeight * 0.95;
    
    if (isFullscreen) {
      return; // Don't apply dragging to fullscreen modals
    }

    /** Allow movement within viewport bounds */
    this.renderer.setStyle(wrapper, 'overflow', 'hidden');
    this.renderer.setStyle(wrapper, 'pointer-events', 'none');

    this.renderer.setStyle(this.modal, 'pointer-events', 'auto');

    /** Position modal absolute within current viewport */
    this.renderer.setStyle(this.modal, 'position', 'absolute');
    this.renderer.setStyle(this.modal, 'left', '50%');
    this.renderer.setStyle(this.modal, 'top', '50%');
    this.renderer.setStyle(
      this.modal,
      'transform',
      'translate(-50%, -50%)'
    );

    this.renderer.addClass(this.modal, 'nz-modal-draggable');

    this.attachListeners();
    
    // Observe style changes to detect if modal becomes fullscreen later
    this.observeStyleChanges(modal);
  }

  private observeStyleChanges(modal: HTMLElement) {
    // Watch for style attribute changes (e.g., when fullscreen is toggled)
    this.ngZone.runOutsideAngular(() => {
      this.styleObserver = new MutationObserver(() => {
        const widthStyle = modal.style.width;
        const heightStyle = modal.style.height;
        const topStyle = modal.style.top;
        
        // If modal becomes fullscreen, remove centering styles
        if (widthStyle === '100vw' || heightStyle === '100vh' || topStyle === '0px') {
          this.removeCenteringStyles();
        }
      });
      
      this.styleObserver.observe(modal, {
        attributes: true,
        attributeFilter: ['style']
      });
    });
  }

  private removeCenteringStyles() {
    if (!this.modal) return;
    
    // Remove our centering styles
    this.renderer.removeStyle(this.modal, 'position');
    this.renderer.removeStyle(this.modal, 'left');
    this.renderer.removeStyle(this.modal, 'transform');
    this.renderer.removeClass(this.modal, 'nz-modal-draggable');
    
    // Explicitly set top to 0 for fullscreen
    this.renderer.setStyle(this.modal, 'top', '0px');
    this.renderer.setStyle(this.modal, 'margin', '0');
    
    // Also remove wrapper styles to prevent positioning conflicts
    const wrapper = this.modal.closest('.ant-modal-wrap') as HTMLElement;
    if (wrapper) {
      this.renderer.removeStyle(wrapper, 'overflow');
      this.renderer.removeStyle(wrapper, 'pointer-events');
    }
  }

  private attachListeners() {

    if (!this.header && !this.footer) return;

    // Remove existing listener if any to prevent duplicates
    if (this.mouseDownListener) {
      if (this.header) this.header.removeEventListener('mousedown', this.mouseDownListener);
      if (this.footer) this.footer.removeEventListener('mousedown', this.mouseDownListener);
      this.mouseDownListener = null;
    }

    // Run outside Angular zone to prevent change detection
    this.ngZone.runOutsideAngular(() => {
      // Store the listener reference for cleanup
      this.mouseDownListener = (e: MouseEvent) => {

        const target = e.target as HTMLElement;

        // Don't drag when clicking buttons
        if (
          target.closest('button') ||
          target.closest('.ant-modal-close')
        ) return;

        e.preventDefault();

        this.dragging = true;
        this.lastMoveTime = 0; // Reset throttle on new drag

        this.startX = e.clientX - this.offsetX;
        this.startY = e.clientY - this.offsetY;

        this.renderer.addClass(this.modal, 'nz-modal-dragging');

        const onMove = (event: MouseEvent) => this.onDrag(event);
        const onUp = () => {
          this.stopDrag();
          document.removeEventListener('mousemove', onMove);
          document.removeEventListener('mouseup', onUp);
        };

        document.addEventListener('mousemove', onMove, { passive: true });
        document.addEventListener('mouseup', onUp);
      };
      
      // Attach listener to both header and footer
      if (this.header) {
        this.header.addEventListener('mousedown', this.mouseDownListener);
      }
      if (this.footer) {
        this.footer.addEventListener('mousedown', this.mouseDownListener);
      }
    });
  }

  private onDrag(e: MouseEvent) {
    if (!this.dragging || !this.modal) return;

    // Throttle: only process every 32ms (~30fps)
    const now = performance.now();
    if (now - this.lastMoveTime < this.throttleMs) return;
    this.lastMoveTime = now;
    
    const newOffsetX = e.clientX - this.startX;
    const newOffsetY = e.clientY - this.startY;

    // Get modal dimensions
    const modalRect = this.modal.getBoundingClientRect();
    const viewportWidth = window.innerWidth;
    const viewportHeight = window.innerHeight;

    // Calculate boundaries (keep at least 100px visible on all sides)
    const minVisible = 100;
    const halfModalWidth = modalRect.width / 2;
    const halfModalHeight = modalRect.height / 2;
    
    // Horizontal boundaries: modal can go from left edge to right edge
    // Keep minVisible pixels visible on the right side
    const maxOffsetX = viewportWidth / 2 - minVisible + halfModalWidth;
    // Keep minVisible pixels visible on the left side
    const minOffsetX = -viewportWidth / 2 + minVisible - halfModalWidth;
    
    // Vertical boundaries: modal can go from top edge to bottom edge
    // Keep header visible at top (don't let modal go above screen)
    const minOffsetY = -viewportHeight / 2 + halfModalHeight;
    // Keep minVisible pixels visible at bottom
    const maxOffsetY = viewportHeight / 2 - minVisible + halfModalHeight;

    // Clamp offsets within boundaries
    this.offsetX = Math.max(minOffsetX, Math.min(maxOffsetX, newOffsetX));
    this.offsetY = Math.max(minOffsetY, Math.min(maxOffsetY, newOffsetY));

    this.modal.style.transform = `translate(-50%, -50%) translate3d(${this.offsetX}px, ${this.offsetY}px, 0)`;
  }

  private stopDrag() {
    this.dragging = false;
    if (this.modal) {
      this.renderer.removeClass(this.modal, 'nz-modal-dragging');
    }
  }

  ngOnDestroy(): void {
    // Clean up listeners
    if (this.mouseDownListener) {
      if (this.header) {
        this.header.removeEventListener('mousedown', this.mouseDownListener);
      }
      if (this.footer) {
        this.footer.removeEventListener('mousedown', this.mouseDownListener);
      }
      this.mouseDownListener = null;
    }
    
    if (this.observer) {
      this.observer.disconnect();
    }
    if (this.styleObserver) {
      this.styleObserver.disconnect();
    }
  }
}
