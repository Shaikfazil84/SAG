import { ChangeDetectorRef, Component, OnInit, OnDestroy } from '@angular/core';
import { Subject, takeUntil } from 'rxjs';
import { CommunicationService } from 'src/app/services/communication.service';
import { InternalUserCommonService } from 'src/app/services/internal-user-common.service';
import { MxSROCOptions } from 'src/app/enums/MxSROCOptions';
import { CommonModule } from '@angular/common';
import { FormsModule, ReactiveFormsModule } from '@angular/forms';
import { NzInputModule } from 'ng-zorro-antd/input';
import { NzButtonModule } from 'ng-zorro-antd/button';
import { NzCheckboxModule } from 'ng-zorro-antd/checkbox';
import { NzSelectModule } from 'ng-zorro-antd/select';
import { MxSTimeZoneTypes } from 'src/app/enums/MxSTimeZoneTypes';
import { NzFormModule } from 'ng-zorro-antd/form';
import { EnumKeyValueListPipe } from "../../../pipes/enum-key-value.pipe";
import { AlphabeticalSortPipe } from "../../../pipes/aplabatic-sort.pipe";
import { ExportTemplateService, TransferColumnItem } from 'src/app/services/export-template.service';
import { NzIconModule } from 'ng-zorro-antd/icon';
import { NzTransferModule, TransferChange, TransferItem } from 'ng-zorro-antd/transfer';
import { NzSwitchModule } from 'ng-zorro-antd/switch';
import { TimeHelperService } from 'src/app/services/time-helper.service';
import * as _ from 'lodash';

@Component({
  selector: 'app-new-template',
  standalone: true,
  imports: [CommonModule, FormsModule, NzFormModule, NzInputModule, NzSelectModule, NzButtonModule, NzCheckboxModule, EnumKeyValueListPipe, ReactiveFormsModule, AlphabeticalSortPipe, NzIconModule, NzTransferModule, NzSwitchModule],
  templateUrl: './new-template.component.html',
  styleUrl: './new-template.component.less'
})
export class NewTemplateComponent implements OnInit, OnDestroy {
  private destroy$ = new Subject<void>();

  public timeZoneOptionList = MxSTimeZoneTypes;
  public rocOptionList = MxSROCOptions;
  public transferList: Array<any> = [];
  public disabled = false;
  private initialTransferList: Array<any> = []; // Store initial state

  public get isIfsTemplate(): boolean {
    return this._exportTemplateService.isIfsTemplate;
  }
  public set isIfsTemplate(value: boolean) {
    this._exportTemplateService.isIfsTemplate = value;
  }
  private static readonly IFS_EXPORT_VARIABLES: string[] = [
    'CorrectedSurvey.Depth',
    'InclinationFinal',
    'AzimuthFinal',
    'DNorthing',
    'DEasting',
    'DTVD',
    'DHorizontal',
    'DPosition'
  ];

  constructor(
    public _exportTemplateService: ExportTemplateService,
    private communicationService: CommunicationService,
    private _internalUserCommonService: InternalUserCommonService,
    private _cd: ChangeDetectorRef,
    private timeHelper: TimeHelperService
  ) { }

  ngOnInit(): void {
    this.initializeTransferList();
    this.subscribeToTimeZoneChanges();
   
    setTimeout(() => {
      const initialTimeZone = this._exportTemplateService.newTemplateForm.get('TimeZoneType')?.value;
      if (initialTimeZone !== null && initialTimeZone !== undefined) {
        this.updateTimeZoneColumnHeaders(initialTimeZone);
      }
    }, 100); 
  }

 
  private subscribeToTimeZoneChanges(): void {
    const control = this._exportTemplateService.newTemplateForm.get('TimeZoneType');
    
    control?.valueChanges
      .pipe(takeUntil(this.destroy$))
      .subscribe(
        (timeZoneType: MxSTimeZoneTypes) => {
          this.updateTimeZoneColumnHeaders(timeZoneType);
        }
      );
  }

  /**
   * Handle timezone change from dropdown
   */
  onTimeZoneChange(timeZoneType: MxSTimeZoneTypes): void {
    this.updateTimeZoneColumnHeaders(timeZoneType);
  }

  /**
   * Update column headers using TimeHelper (matches WPF TimeZoneHeaderConverter)
   */
  private updateTimeZoneColumnHeaders(timeZoneType: MxSTimeZoneTypes): void {
    // Get the latest rig timezone from well data
    const rigTimeZone = this._internalUserCommonService.selectedWellDataForInternalUser?.TimeZone || '';
    const safeTimeZoneType = timeZoneType ?? MxSTimeZoneTypes.RigTimeZone;
    this.transferList = this.transferList.map(item => {
      const updatedTitle = this.timeHelper.getTimeZoneHeader(
        item.title,
        safeTimeZoneType.toString(),
        rigTimeZone
      );
      
      if (item.title !== updatedTitle) {
        console.log('✏️ Updated:', item.title, '→', updatedTitle);
      }
      
      return { ...item, title: updatedTitle };
    });
    
    this._cd.detectChanges();
  }

  get isReadyToSave(): boolean {
    const hasSelectedColumns = this._exportTemplateService.selectedList.length > 0 ||
      this.transferList.some(item => item.direction === 'right');
    return this._exportTemplateService.newTemplateForm.valid && hasSelectedColumns;
  }

  get hasSelectedRightItem(): boolean {
    return this.transferList.some(item => item.direction === 'right' && item.checked);
  }

  initializeTransferList(): void {
    if (this._exportTemplateService.leftList.length === 0 && this._exportTemplateService.rightList.length === 0) {
      const checkInterval = setInterval(() => {
        if (this._exportTemplateService.leftList.length > 0 || this._exportTemplateService.rightList.length > 0) {
          this.buildTransferList();
          clearInterval(checkInterval);
        }
      }, 50);
      setTimeout(() => clearInterval(checkInterval), 5000);
    } else {
      this.buildTransferList();
    }
  }

  public refreshTransferList(): void {
    this.buildTransferList();
  }

  private buildTransferList(): void {
    const leftItems = this._exportTemplateService.leftList.map(col => ({
      key: col.variable,
      title: col.title,
      direction: 'left',
      variable: col.variable,
      friendlyName: col.title
    }));
    const sortedLeftItems = leftItems.sort((a, b) => 
      a.title.toLowerCase().localeCompare(b.title.toLowerCase())
    );
    const rightItems = this._exportTemplateService.rightList.map(col => ({
      key: col.variable,
      title: col.title,
      direction: 'right',
      variable: col.variable,
      friendlyName: col.title
    }));
    
    // NEW mode: sort alphabetically. EDIT mode: preserve database order
    const sortedRightItems = this._exportTemplateService.isEditMode 
      ? rightItems 
      : rightItems.sort((a, b) => a.title.toLowerCase().localeCompare(b.title.toLowerCase()));
    
    this.transferList = [...sortedLeftItems, ...sortedRightItems];

    this.initialTransferList = JSON.parse(JSON.stringify(this.transferList));

    if (this.isIfsTemplate) {
      this.transferList = this.transferList.filter(item =>
        item.direction === 'right' ||
        NewTemplateComponent.IFS_EXPORT_VARIABLES.some(v => v === item.variable)
      );
    }

    // Apply timezone headers immediately after building the list
    const currentTimeZone = this._exportTemplateService.newTemplateForm.get('TimeZoneType')?.value;
    if (currentTimeZone !== null && currentTimeZone !== undefined) {
      this.updateTimeZoneColumnHeaders(currentTimeZone);
    }

    this._cd.markForCheck();
  }

  onChange(transferredList: TransferChange): void {
  
    
    const previousSelectedTitles = this._exportTemplateService.selectedList.map(item => item.title);
    
    transferredList.list.forEach((item: TransferItem) => {
      const index = this.transferList.findIndex(x => x.title === item.title);
      if (index > -1) {
        this.transferList[index].direction = transferredList.to === 'right' ? 'right' : 'left';
      }
    });
    const leftItems = this.transferList.filter(i => i.direction === 'left');
    const rightItems = this.transferList.filter(i => i.direction === 'right');
    const sortedLeftItems = leftItems.sort((a, b) => 
      a.title.toLowerCase().localeCompare(b.title.toLowerCase())
    );
    
    let sortedRightItems: any[];
    
    if (this._exportTemplateService.isEditMode && transferredList.to === 'right') {
      
      const existing = rightItems.filter(item => previousSelectedTitles.includes(item.title));
      const newItems = rightItems.filter(item => !previousSelectedTitles.includes(item.title));
      sortedRightItems = [...existing, ...newItems];
    } else if (!this._exportTemplateService.isEditMode) {
      sortedRightItems = rightItems.sort((a, b) => 
        a.title.toLowerCase().localeCompare(b.title.toLowerCase())
      );
    } else {
      sortedRightItems = rightItems;
    }
    
    this.transferList = [...sortedLeftItems, ...sortedRightItems];

    const selectedItems = this.transferList
      .filter(item => item.direction === 'right')
      .map(item => ({
        key: item.key,
        title: item.title,
        variable: item.variable,
        friendlyName: item.friendlyName
      }));

    this._exportTemplateService.selectedList = selectedItems;
  }

  filterOption = (inputValue: string, item: any) => {
    return item.title.toLowerCase().indexOf(inputValue.toLowerCase()) > -1;
  };

  async browseDirectory(): Promise<void> {
    try {
      // Check if the File System Access API is supported
      if ('showDirectoryPicker' in window) {
        const dirHandle = await (window as any).showDirectoryPicker();
        const folderPath = dirHandle.name; // Note: Full path is not accessible in web for security
        this._exportTemplateService.newTemplateForm.patchValue({
          OutputFolder: folderPath
        });
      } else {
        alert('Directory picker is not supported in your browser. Please type the path manually or use a modern browser like Chrome/Edge.');
      }
    } catch (error) {
    }
  }

  moveUp(): void {
    // Get all items on the right side only
    const rightItems = this.transferList.filter(i => i.direction === 'right');
    const selected = rightItems.filter(i => i.checked);

    if (selected.length !== 1) return;

    const selectedItem = selected[0];
    const currentIndex = rightItems.findIndex(i => i.key === selectedItem.key);

    // Can't move up if already at the top
    if (currentIndex <= 0) return;

    // Swap with the item above in the right list
    [rightItems[currentIndex - 1], rightItems[currentIndex]] =
      [rightItems[currentIndex], rightItems[currentIndex - 1]];

    // Rebuild the transfer list maintaining left items and updating right items order
    const leftItems = this.transferList.filter(i => i.direction === 'left');
    this.transferList = [...leftItems, ...rightItems];

    // Update service selected list with new order
    this._exportTemplateService.selectedList = rightItems.map(item => ({
      key: item.key,
      title: item.title,
      variable: item.variable,
      friendlyName: item.friendlyName
    }));

    this._cd.markForCheck();
  }

  moveDown(): void {
    // Get all items on the right side only
    const rightItems = this.transferList.filter(i => i.direction === 'right');
    const selected = rightItems.filter(i => i.checked);

    if (selected.length !== 1) return;

    const selectedItem = selected[0];
    const currentIndex = rightItems.findIndex(i => i.key === selectedItem.key);

    // Can't move down if already at the bottom
    if (currentIndex >= rightItems.length - 1) return;

    // Swap with the item below in the right list
    [rightItems[currentIndex + 1], rightItems[currentIndex]] =
      [rightItems[currentIndex], rightItems[currentIndex + 1]];

    // Rebuild the transfer list maintaining left items and updating right items order
    const leftItems = this.transferList.filter(i => i.direction === 'left');
    this.transferList = [...leftItems, ...rightItems];

    // Update service selected list with new order
    this._exportTemplateService.selectedList = rightItems.map(item => ({
      key: item.key,
      title: item.title,
      variable: item.variable,
      friendlyName: item.friendlyName
    }));

    this._cd.markForCheck();
  }

  onIfsTemplateToggle(checked: boolean): void {
    this.isIfsTemplate = checked;
    if (checked) {
      this.transferList = this.transferList.filter(item =>
        item.direction === 'right' ||
        NewTemplateComponent.IFS_EXPORT_VARIABLES.some(v => v === item.variable)
      );
    } else {
      // Restore full list: rebuild from initial state, preserving current right-side selections.
      const currentRight = this.transferList.filter(i => i.direction === 'right');
      const currentRightKeys = new Set(currentRight.map(i => i.key));
      const fullList = JSON.parse(JSON.stringify(this.initialTransferList));
      // Mark items that are currently on the right
      fullList.forEach((item: any) => {
        if (currentRightKeys.has(item.key)) {
          item.direction = 'right';
        }
      });
      this.transferList = fullList;
    }
    this._cd.markForCheck();
  }

  resetSelection(): void {
    this.isIfsTemplate = false;
    this._exportTemplateService.isIfsTemplate = false;

    // Restore the original state from when the template was loaded
    this.transferList = JSON.parse(JSON.stringify(this.initialTransferList));

    // Clear all checkboxes
    this.transferList.forEach(item => {
      item.checked = false;
    });

    // Update the service's lists to match the initial state
    const rightItems = this.transferList.filter(item => item.direction === 'right');
    const leftItems = this.transferList.filter(item => item.direction === 'left');

    this._exportTemplateService.selectedList = rightItems.map(item => ({
      key: item.key,
      title: item.title,
      variable: item.variable,
      friendlyName: item.friendlyName
    }));

    this._exportTemplateService.rightList = rightItems.map(item => ({
      variable: item.variable,
      title: item.title
    }));

    this._exportTemplateService.leftList = leftItems.map(item => ({
      variable: item.variable,
      title: item.title
    }));

    this._cd.markForCheck();
  }

  ngOnDestroy(): void {
    this.destroy$.next();
    this.destroy$.complete();
  }

}
