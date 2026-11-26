import { Directive, Input, ViewContainerRef, Type, ComponentRef, OnDestroy } from '@angular/core';

@Directive({
  selector: '[appDynamicTabs]',
  exportAs: 'appDynamicTabs',
  standalone:true
})
export class DynamicTabsDirective implements OnDestroy {
  @Input() tabs: { title: string, component: Type<any>, key: string }[] = [];
  @Input() selectedTabIndex = 0;

  componentInstances: { [key: string]: ComponentRef<any> } = {};
  detachedViews: { [key: string]: any } = {};
  private previousTabIndex = 0;

  constructor(private viewContainerRef: ViewContainerRef) {}

  ngOnChanges() {
    this.loadComponent(this.selectedTabIndex);
  }

  loadComponent(index: number) {
    const tab = this.tabs[index];
    const componentKey = tab.key;

    // Detach currently active component view (if any)
    if (this.viewContainerRef.length > 0) {
      const activeTabKey = this.tabs[this.previousTabIndex].key;

      // Notify the deactivating component before detaching
      const deactivatingComponent = this.componentInstances[activeTabKey];
      if (deactivatingComponent?.instance?.onDeactivate && typeof deactivatingComponent.instance.onDeactivate === 'function') {
        deactivatingComponent.instance.onDeactivate();
      }

      const viewToDetach = this.viewContainerRef.detach(0);
      if (viewToDetach && !viewToDetach.destroyed) {
        this.detachedViews[activeTabKey] = viewToDetach;
      }
    }
    
    // Update previous tab index for next tab switch
    this.previousTabIndex = index;

    // Re-insert or create new component if not already loaded
    if (this.componentInstances[componentKey]) {
      const existingComponent = this.componentInstances[componentKey];
      if (!existingComponent.hostView.destroyed) {
        this.viewContainerRef.insert(existingComponent.hostView);

        // Call refreshData if it's available in the component
        if (existingComponent.instance.refreshData && typeof existingComponent.instance.refreshData === 'function') {
          existingComponent.instance.refreshData();
        }
      }
    } else {
      const componentRef = this.viewContainerRef.createComponent(tab.component);
      this.componentInstances[componentKey] = componentRef;
    }
  }

  selectTab(index: number) {
    this.selectedTabIndex = index;
    this.loadComponent(index);
  }

  ngOnDestroy(): void {
    // Clean up detached views and cached component instances
    for (const key of Object.keys(this.detachedViews)) {
      const view = this.detachedViews[key];
      if (view && !view.destroyed) {
        view.destroy();
      }
    }
    for (const key of Object.keys(this.componentInstances)) {
      const ref = this.componentInstances[key];
      if (ref && !ref.hostView.destroyed) {
        ref.destroy();
      }
    }
    this.detachedViews = {};
    this.componentInstances = {};
  }
}
