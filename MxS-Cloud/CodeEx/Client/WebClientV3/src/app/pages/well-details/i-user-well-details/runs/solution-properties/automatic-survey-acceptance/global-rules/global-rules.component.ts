import { CommonModule } from '@angular/common';
import { Component, OnInit, ViewChild } from '@angular/core';
import { NzResizableModule, NzResizeEvent } from 'ng-zorro-antd/resizable';
import { NzTableModule, NzTableComponent, NzTableQueryParams } from 'ng-zorro-antd/table';
import { Subject, takeUntil } from 'rxjs';
import { MxSOperatorsEnum } from 'src/app/enums/MxSOperatorsEnum';
import { CommunicationService } from 'src/app/services/communication.service';
import * as _ from 'lodash';
import { AsaGlobalRuleService } from 'src/app/services/asa-global-rule.service';
import { NzCheckboxModule } from 'ng-zorro-antd/checkbox';


@Component({
  selector: 'app-global-rules',
  standalone: true,
  imports: [CommonModule, NzTableModule, NzResizableModule, NzCheckboxModule],
  templateUrl: './global-rules.component.html',
  styleUrl: './global-rules.component.less'
})

export class GlobalRulesComponent implements OnInit {

  @ViewChild('virtualTable', { static: false }) nzTableComponent?: NzTableComponent<any>;
  private destroy$ = new Subject<boolean>();
  public sortColumn: string | null = null;
  public sortOrder: string | null = null;
  public preConditionEnum = MxSOperatorsEnum;
  public selectedGlobalRules: any[] = [];

  constructor(
    public _communicationService: CommunicationService,
    public _asaGlobalRuleService: AsaGlobalRuleService,
  ) { }

  ngOnInit(): void {
    // Clear any previously selected rules when component initializes
    this._asaGlobalRuleService.selectedGlobalRules = [];
  }

  onResizeGlobalRule({ width }: NzResizeEvent, FriendlyName: string): void {
    this._asaGlobalRuleService.globalRuleHeaders = this._asaGlobalRuleService.globalRuleHeaders.map(header => {
      if (header.FriendlyName === FriendlyName) {
        return { ...header, ColumnWidth: `${width}` };
      } else {
        return header;
      }
    });
  }

  getVariableValue(data: any, variable: string, enumType?, subName?, IsLatLongFormat?: boolean): any {
    if (data && variable) {
      if ((data[variable] === null || data[variable] === "") && subName) {
        return subName;
      }
      if (enumType === 'preConditionEnum' && data[variable] !== undefined) {
        return this[enumType][data[variable]];
      }
      if (variable === 'PreConditionRuleId' && this._asaGlobalRuleService.precondarr.length > 0) {
        const preConditionIndex = this._asaGlobalRuleService.precondarr.findIndex(x => x.Id === data[variable]);
        if (preConditionIndex !== -1) {
          return this._asaGlobalRuleService.precondarr[preConditionIndex].RuleName;
        }
      }
      if (typeof data[variable] === 'boolean') {
        return data[variable] ? 'True' : 'False';
      }
      return data[variable];
    }
    return null;
  }

  onResizePreRule({ width }: NzResizeEvent, FriendlyName: string): void {
    this._asaGlobalRuleService.preConditionRuleHeaders = this._asaGlobalRuleService.preConditionRuleHeaders.map(header => {
      if (header.FriendlyName === FriendlyName) {
        return { ...header, ColumnWidth: `${width}` };
      } else {
        return header;
      }
    });
  }

  getPreconditionData(data: any, variable: string, enumType?): any {
    if (data && variable) {
      if (variable === 'Operator' && enumType && this.preConditionEnum[data[variable]] !== undefined) {
        return this.preConditionEnum[data[variable]];
      }
      else if (variable === 'Name') {
        return data[variable];
      }
      return data[variable];
    }
    return null;
  }
  onRuleSelectionChange(event: any, well: any): void {
    if (event) {
      const exists = this._asaGlobalRuleService.selectedGlobalRules.some(selectedWell => selectedWell.Id === well.Id);
      if (!exists) {
        this._asaGlobalRuleService.selectedGlobalRules.push(well);
      }
    } else {
      this._asaGlobalRuleService.selectedGlobalRules = this._asaGlobalRuleService.selectedGlobalRules.filter(selectedWell => selectedWell !== well);
    }
  }
  sortTableData(params: NzTableQueryParams, variable: any): void {
    if (variable == '_asaGlobalRuleService.globalRulesData') {
      variable = this._asaGlobalRuleService.globalRulesData;
    }
    else {
      variable = this._asaGlobalRuleService.preconditionRules;
    }
    const { sort } = params;
    const currentSort = sort.find((item) => item.value !== null);
    this.sortColumn = (currentSort && currentSort.key) || null;
    this.sortOrder = (currentSort && currentSort.value) || null;
    this.sort(variable);
  }

  sort(variable: any): void {
    if (this.sortColumn) {
      const data = variable.sort((a, b) => {
        const valueA = a[this.sortColumn];
        const valueB = b[this.sortColumn];
        if (valueA === null || valueA === undefined) {
          return this.sortOrder === 'ascend' ? -1 : 1;
        }
        if (valueB === null || valueB === undefined) {
          return this.sortOrder === 'ascend' ? 1 : -1;
        }
        if (typeof valueA === 'number' && typeof valueB === 'number') {
          return (valueA - valueB) * (this.sortOrder === 'ascend' ? 1 : -1);
        } else if (this.isDate(valueA) && this.isDate(valueB)) {
          const dateA = new Date(valueA).getTime();
          const dateB = new Date(valueB).getTime();
          return (dateA - dateB) * (this.sortOrder === 'ascend' ? 1 : -1);
        }

        if (this.sortOrder === 'ascend') {
          return valueA > valueB ? 1 : -1;
        } else {
          return valueB > valueA ? 1 : -1;
        }
      });
      variable = _.cloneDeep(data);
    }
  }

  isDate(value: any): boolean {
    return value instanceof Date || /^\d{4}-\d{2}-\d{2}T\d{2}:\d{2}:\d{2}(\.\d{3})?Z$/.test(value);
  }

  trackByIndex(_: number, data: any): number {
    return data.index;
  }

  ngAfterViewInit(): void {
    this.nzTableComponent?.cdkVirtualScrollViewport?.scrolledIndexChange
      .pipe(takeUntil(this.destroy$))
      .subscribe((data: number) => {
      });
  }

  ngOnDestroy(): void {
    // Clear selected rules when component is destroyed to prevent carryover
    this._asaGlobalRuleService.selectedGlobalRules = [];
    this.destroy$.next(true);
    this.destroy$.complete();
  }
}
